namespace OpenRouter.NET;

public class OpenRouterClientOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string? SiteUrl { get; set; }
    public string? SiteName { get; set; }
    public HttpClient? HttpClient { get; set; }
    public Action<string>? OnLogMessage { get; set; }
    public string BaseUrl { get; set; } = "https://openrouter.ai/api/v1";

    /// <summary>
    /// When enabled, verbose diagnostics are emitted through <see cref="OnLogMessage"/> and raw API
    /// response bodies are included in log output and in parse-error exception messages. Because the
    /// response body can contain personally identifiable information (the full conversation content),
    /// this is disabled by default and should only be turned on for local debugging.
    /// </summary>
    public bool EnableDebugLogging { get; set; } = false;

    /// <summary>
    /// When enabled, server-sent event error responses produced by the SSE streaming extensions
    /// include the exception message and full stack trace. This discloses internal details to the
    /// connected client, so it is disabled by default (a generic error message is sent instead) and
    /// should only be enabled in trusted/development environments.
    /// </summary>
    public bool ExposeSseErrorDetails { get; set; } = false;
}

