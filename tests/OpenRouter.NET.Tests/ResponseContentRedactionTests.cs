using System.Net;
using System.Text;
using OpenRouter.NET;
using OpenRouter.NET.Models;

namespace OpenRouter.NET.Tests;

public class ResponseContentRedactionTests
{
    private const string Sentinel = "SENSITIVE_SENTINEL_9c3f";

    // 200 OK whose body is not valid JSON, so deserialization raises a JsonException. The sentinel is
    // placed at the end so the JsonException message (which reports the failing position near the
    // start) never contains it on its own.
    private const string InvalidJsonBody = "{ this is not valid json " + Sentinel;

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _content;

        public HttpRequestMessage? LastRequest { get; private set; }

        public StubHttpMessageHandler(HttpStatusCode status, string content)
        {
            _status = status;
            _content = content;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(new HttpResponseMessage(_status)
            {
                Content = new StringContent(_content, Encoding.UTF8, "application/json")
            });
        }
    }

    private static ChatCompletionRequest SimpleRequest() => new()
    {
        Model = "test/model",
        Messages = new List<Message> { Message.FromUser("hello") }
    };

    [Fact]
    public async Task CreateChatCompletionAsync_ParseError_WithoutDebug_DoesNotLeakResponseBody()
    {
        var logs = new List<string>();
        using var client = new OpenRouterClient(new OpenRouterClientOptions
        {
            ApiKey = "test-key",
            HttpClient = new HttpClient(new StubHttpMessageHandler(HttpStatusCode.OK, InvalidJsonBody)),
            OnLogMessage = logs.Add,
            EnableDebugLogging = false
        });

        var ex = await Assert.ThrowsAsync<OpenRouterException>(() => client.CreateChatCompletionAsync(SimpleRequest()));

        Assert.DoesNotContain(Sentinel, ex.Message);
        Assert.DoesNotContain(logs, m => m.Contains(Sentinel));
    }

    [Fact]
    public async Task CreateChatCompletionAsync_ParseError_WithDebug_IncludesResponseBody()
    {
        var logs = new List<string>();
        using var client = new OpenRouterClient(new OpenRouterClientOptions
        {
            ApiKey = "test-key",
            HttpClient = new HttpClient(new StubHttpMessageHandler(HttpStatusCode.OK, InvalidJsonBody)),
            OnLogMessage = logs.Add,
            EnableDebugLogging = true
        });

        var ex = await Assert.ThrowsAsync<OpenRouterException>(() => client.CreateChatCompletionAsync(SimpleRequest()));

        Assert.Contains(Sentinel, ex.Message);
        Assert.Contains(logs, m => m.Contains(Sentinel));
    }

    [Fact]
    public async Task GetGenerationAsync_EscapesGenerationIdInQuery()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, "{\"data\":{}}");
        using var client = new OpenRouterClient(new OpenRouterClientOptions
        {
            ApiKey = "test-key",
            HttpClient = new HttpClient(handler)
        });

        await client.GetGenerationAsync("abc def&x=1");

        Assert.NotNull(handler.LastRequest);
        var query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("id=abc%20def%26x%3D1", query);
        Assert.DoesNotContain("&x=1", query);
    }
}
