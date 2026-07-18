using OpenRouter.NET;

namespace OpenRouter.NET.Tests;

public class BaseUrlValidationTests
{
    [Theory]
    [InlineData("https://openrouter.ai/api/v1")]
    [InlineData("https://proxy.internal:8443/api")]
    [InlineData("http://localhost:1234/api/v1")]
    [InlineData("http://127.0.0.1:8080/api/v1")]
    [InlineData("http://[::1]:9000/api")]
    public void Constructor_WithHttpsOrLocalhostBaseUrl_DoesNotThrow(string baseUrl)
    {
        using var client = new OpenRouterClient(new OpenRouterClientOptions
        {
            ApiKey = "test-key",
            BaseUrl = baseUrl
        });

        Assert.NotNull(client);
    }

    [Theory]
    [InlineData("http://openrouter.ai/api/v1")]
    [InlineData("http://example.com")]
    [InlineData("ftp://example.com/api")]
    [InlineData("not-a-valid-url")]
    [InlineData("/relative/path")]
    public void Constructor_WithNonHttpsRemoteBaseUrl_ThrowsArgumentException(string baseUrl)
    {
        var ex = Assert.Throws<ArgumentException>(() => new OpenRouterClient(new OpenRouterClientOptions
        {
            ApiKey = "test-key",
            BaseUrl = baseUrl
        }));

        Assert.Contains("BaseUrl", ex.Message);
    }
}
