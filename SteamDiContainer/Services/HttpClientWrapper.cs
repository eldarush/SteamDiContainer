namespace SteamDiContainer.Services;

/// <summary>
/// HTTP client wrapper for better testability
/// </summary>
public class HttpClientWrapper : IHttpClientWrapper, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;

    public HttpClientWrapper(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    }

    public async Task<string> GetStringAsync(string requestUri, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.Log($"HTTP GET: {requestUri}");
            return await _httpClient.GetStringAsync(requestUri, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError($"HTTP error: {ex.Message}");
            throw;
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
        GC.SuppressFinalize(this);
    }
}