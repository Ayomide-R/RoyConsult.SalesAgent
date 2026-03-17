using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RoyConsult.SalesAgent.Core.Interfaces;

namespace RoyConsult.SalesAgent.Scout.Services;

public class GeminiAiEnricher : IAiEnricher
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly ILogger<GeminiAiEnricher> _logger;

    public GeminiAiEnricher(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiAiEnricher> logger)
    {
        _httpClient = httpClient;
        // Ideally stored in Secret Manager or uncommitted appsettings.json
        _apiKey = configuration["Gemini:ApiKey"] ?? string.Empty;
        _logger = logger;
    }

    public async Task<string?> SuggestDomainNameAsync(string businessName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            _logger.LogWarning("Gemini API key is not configured. Returning default domain.");
            return $"{businessName.Replace(" ", "").ToLower()}.com";
        }

        try
        {
            var requestUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            
            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = $"Suggest a single, catchy, professional domain name (ending in .com, .co, or similar) for a new business named '{businessName}'. Return ONLY the domain name, nothing else." }
                        }
                    }
                }
            };

            var response = await _httpClient.PostAsJsonAsync(requestUrl, payload, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(responseContent);
            
            var suggestedDomain = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return suggestedDomain?.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate domain name via Gemini API for {BusinessName}. Returning fallback domain.", businessName);
            return $"{businessName.Replace(" ", "").ToLower()}.com";
        }
    }
}
