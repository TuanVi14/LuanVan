using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace QuanLyTaiChinhCaNhan.Services;

public class GeminiResult
{
    public string Text { get; set; } = string.Empty;
    public int? TokenCount { get; set; }
    public long ElapsedMilliseconds { get; set; }
    public string Model { get; set; } = string.Empty;
}

public class GeminiService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly GeminiOptions _options;
    private readonly ILogger<GeminiService> _logger;

    public GeminiService(IHttpClientFactory httpClientFactory, IOptions<GeminiOptions> options, ILogger<GeminiService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _logger = logger;
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

    public async Task<GeminiResult?> GenerateJsonAsync(string prompt, double temperature, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
        {
            return null;
        }

        var model = string.IsNullOrWhiteSpace(_options.Model) ? "gemini-1.5-flash" : _options.Model;
        var request = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature,
                responseMimeType = "application/json"
            }
        };

        try
        {
            var stopwatch = Stopwatch.StartNew();
            var client = _httpClientFactory.CreateClient("Gemini");
            var response = await client.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(_options.ApiKey)}",
                new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"),
                cancellationToken);

            response.EnsureSuccessStatusCode();
            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = document.RootElement;
            var text = root.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? string.Empty;
            int? tokens = null;
            if (root.TryGetProperty("usageMetadata", out var usage) && usage.TryGetProperty("totalTokenCount", out var tokenElement))
            {
                tokens = tokenElement.GetInt32();
            }

            stopwatch.Stop();
            return new GeminiResult
            {
                Text = ExtractJson(text),
                TokenCount = tokens,
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
                Model = model
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gemini request failed.");
            return null;
        }
    }

    public static T? TryDeserialize<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(ExtractJson(json), JsonOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public static string ExtractJson(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewLine = trimmed.IndexOf('\n');
            var lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            if (firstNewLine >= 0 && lastFence > firstNewLine)
            {
                trimmed = trimmed[(firstNewLine + 1)..lastFence].Trim();
            }
        }

        var firstObject = trimmed.IndexOf('{');
        var firstArray = trimmed.IndexOf('[');
        var start = firstObject >= 0 && firstArray >= 0 ? Math.Min(firstObject, firstArray) : Math.Max(firstObject, firstArray);
        if (start > 0)
        {
            trimmed = trimmed[start..];
        }

        return trimmed;
    }
}
