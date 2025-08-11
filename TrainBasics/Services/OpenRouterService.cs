using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TrainBasics.Models;

namespace TrainBasics.Services;

public interface IOpenRouterService
{
    Task<(string Content, ApiCallStatistics Statistics, StoredPrompt PromptDetails)> GenerateContentAsync(string prompt, string model, string? purpose = null, string? section = null, int? moduleNumber = null, int? lessonNumber = null);
}

public class OpenRouterService : IOpenRouterService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly JsonSerializerOptions _jsonOptions;
    private const string OpenRouterApiUrl = "https://openrouter.ai/api/v1/chat/completions";

    public OpenRouterService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
        
        ConfigureHttpClient();
    }

    private void ConfigureHttpClient()
    {
        var apiKey = _configuration["OpenRouter:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "OpenRouter API key not found. Please set the OPENROUTER_API_KEY environment variable or use user secrets.");
        }

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "https://github.com/trainai/train-basics");
        _httpClient.DefaultRequestHeaders.Add("X-Title", "TrainBasics - AI Training Material Generator");
    }

    public async Task<(string Content, ApiCallStatistics Statistics, StoredPrompt PromptDetails)> GenerateContentAsync(string prompt, string model, string? purpose = null, string? section = null, int? moduleNumber = null, int? lessonNumber = null)
    {
        var systemPrompt = "You are an expert educator and curriculum designer. Create comprehensive, well-structured training materials.";
        var request = new OpenRouterRequest
        {
            Model = model,
            Messages = new List<Message>
            {
                new Message
                {
                    Role = "system",
                    Content = systemPrompt
                },
                new Message
                {
                    Role = "user",
                    Content = prompt
                }
            },
            Temperature = 0.7,
            MaxTokens = 4000
        };

        var json = JsonSerializer.Serialize(request, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync(OpenRouterApiUrl, content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"OpenRouter API error: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var openRouterResponse = JsonSerializer.Deserialize<OpenRouterResponse>(responseContent, _jsonOptions);

            if (openRouterResponse?.Choices?.FirstOrDefault()?.Message?.Content is string generatedContent)
            {
                // Create statistics for this API call
                var statistics = new ApiCallStatistics
                {
                    Model = model,
                    PromptTokens = openRouterResponse.Usage?.PromptTokens ?? 0,
                    CompletionTokens = openRouterResponse.Usage?.CompletionTokens ?? 0,
                    TotalTokens = openRouterResponse.Usage?.TotalTokens ?? 0,
                    Purpose = purpose,
                    Timestamp = DateTime.UtcNow
                };
                
                // Calculate cost based on model and token usage
                statistics.Cost = ModelPricing.CalculateCost(
                    model, 
                    statistics.PromptTokens, 
                    statistics.CompletionTokens
                );
                
                // Create prompt details for storage
                var promptDetails = new StoredPrompt
                {
                    Timestamp = DateTime.UtcNow,
                    Purpose = purpose,
                    Section = section,
                    ModuleNumber = moduleNumber,
                    LessonNumber = lessonNumber,
                    Model = model,
                    SystemPrompt = systemPrompt,
                    UserPrompt = prompt,
                    Temperature = 0.7,
                    MaxTokens = 4000,
                    PromptTokens = statistics.PromptTokens,
                    CompletionTokens = statistics.CompletionTokens,
                    TotalTokens = statistics.TotalTokens,
                    Cost = statistics.Cost,
                    ResponseLength = generatedContent.Length
                };
                
                return (generatedContent, statistics, promptDetails);
            }

            throw new InvalidOperationException("No content received from OpenRouter API");
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to connect to OpenRouter API: {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new InvalidOperationException("OpenRouter API request timed out", ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Failed to parse OpenRouter API response: {ex.Message}", ex);
        }
    }
}