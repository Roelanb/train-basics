using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TrainBasics.Models;

namespace TrainBasics.Services;

public interface IModelSelectionService
{
    Task<(string SelectedModel, ModelSelectionReasoning Reasoning)> SelectBestModelAsync(string topic, string skillLevel);
    Task<List<OpenRouterModelInfo>> GetAvailableModelsAsync();
}

public class ModelSelectionService : IModelSelectionService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly JsonSerializerOptions _jsonOptions;
    private const string ModelsApiUrl = "https://openrouter.ai/api/v1/models";
    private const string ChatApiUrl = "https://openrouter.ai/api/v1/chat/completions";
    
    // Reasoning model for intelligent model selection
    private const string ReasoningModel = "openai/gpt-4-turbo";

    public ModelSelectionService(HttpClient httpClient, IConfiguration configuration)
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
            throw new InvalidOperationException("OpenRouter API key not found.");
        }

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "https://github.com/trainai/train-basics");
        _httpClient.DefaultRequestHeaders.Add("X-Title", "TrainBasics - Model Selection");
    }

    public async Task<List<OpenRouterModelInfo>> GetAvailableModelsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ModelsApiUrl);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Failed to fetch models: {response.StatusCode} - {errorContent}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var modelsResponse = JsonSerializer.Deserialize<OpenRouterModelsResponse>(content, _jsonOptions);
            
            return modelsResponse?.Data ?? new List<OpenRouterModelInfo>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching models: {ex.Message}");
            // Return empty list if we can't fetch models
            return new List<OpenRouterModelInfo>();
        }
    }

    public async Task<(string SelectedModel, ModelSelectionReasoning Reasoning)> SelectBestModelAsync(string topic, string skillLevel)
    {
        var reasoning = new ModelSelectionReasoning
        {
            ReasoningModel = ReasoningModel
        };

        try
        {
            // Get available models
            var availableModels = await GetAvailableModelsAsync();
            reasoning.AvailableModelsCount = availableModels.Count;

            if (availableModels.Count == 0)
            {
                // Fallback to default model if we can't fetch models
                Console.WriteLine("Could not fetch models list, using default model selection.");
                reasoning.SelectedModel = "anthropic/claude-3.5-sonnet";
                reasoning.SelectionReasoning = "Using default model due to API unavailability.";
                return (reasoning.SelectedModel, reasoning);
            }

            // Filter and prepare candidate models for education/training
            var candidateModels = availableModels
                .Where(m => IsEducationSuitableModel(m))
                .OrderByDescending(m => GetModelScore(m, topic))
                .Take(10)
                .ToList();

            // Store considered models
            foreach (var model in candidateModels)
            {
                reasoning.ConsideredModels.Add(new ConsideredModel
                {
                    Id = model.Id,
                    Name = model.Name,
                    ContextLength = model.ContextLength,
                    PromptPrice = model.Pricing?.GetPromptPricePerMillion() ?? 0,
                    CompletionPrice = model.Pricing?.GetCompletionPricePerMillion() ?? 0,
                    Strengths = GetModelStrengths(model)
                });
            }

            // Use reasoning model to select the best model
            var selectedModel = await SelectModelWithReasoningAsync(candidateModels, topic, skillLevel, reasoning);
            
            reasoning.SelectedModel = selectedModel;
            return (selectedModel, reasoning);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in model selection: {ex.Message}");
            // Fallback to default
            reasoning.SelectedModel = "anthropic/claude-3.5-sonnet";
            reasoning.SelectionReasoning = $"Using default model due to error: {ex.Message}";
            return (reasoning.SelectedModel, reasoning);
        }
    }

    private bool IsEducationSuitableModel(OpenRouterModelInfo model)
    {
        if (model.Id == null) return false;
        
        // Filter for high-quality models suitable for education
        var suitableModels = new[]
        {
            "anthropic/claude",
            "openai/gpt-4",
            "openai/gpt-3.5",
            "google/gemini",
            "meta-llama/llama",
            "mistralai/mistral",
            "cohere/command"
        };
        
        return suitableModels.Any(s => model.Id.Contains(s, StringComparison.OrdinalIgnoreCase)) &&
               model.ContextLength >= 4000 &&
               !model.Id.Contains("vision", StringComparison.OrdinalIgnoreCase) &&
               !model.Id.Contains("image", StringComparison.OrdinalIgnoreCase);
    }

    private double GetModelScore(OpenRouterModelInfo model, string topic)
    {
        double score = 0;
        
        // Context length score (important for comprehensive content)
        score += Math.Min(model.ContextLength / 100000.0, 1.0) * 30;
        
        // Price efficiency score (lower is better)
        var promptPrice = model.Pricing?.GetPromptPricePerMillion() ?? 100;
        var completionPrice = model.Pricing?.GetCompletionPricePerMillion() ?? 100;
        var priceScore = 1.0 / (1.0 + (double)(promptPrice + completionPrice) / 20.0);
        score += priceScore * 20;
        
        // Model quality score based on known models
        if (model.Id != null)
        {
            if (model.Id.Contains("claude-3.5-sonnet")) score += 50;
            else if (model.Id.Contains("claude-3-opus")) score += 45;
            else if (model.Id.Contains("gpt-4-turbo")) score += 45;
            else if (model.Id.Contains("gpt-4")) score += 40;
            else if (model.Id.Contains("gemini-pro-1.5")) score += 35;
            else if (model.Id.Contains("mistral-large")) score += 30;
            else if (model.Id.Contains("gpt-3.5-turbo")) score += 25;
        }
        
        // Topic-specific bonuses
        if (ContainsProgrammingKeywords(topic))
        {
            if (model.Id != null && (model.Id.Contains("claude") || model.Id.Contains("gpt-4")))
                score += 10;
        }
        
        return score;
    }

    private bool ContainsProgrammingKeywords(string topic)
    {
        var keywords = new[] { "programming", "code", "software", "development", "algorithm", "data structure" };
        return keywords.Any(k => topic.Contains(k, StringComparison.OrdinalIgnoreCase));
    }

    private List<string> GetModelStrengths(OpenRouterModelInfo model)
    {
        var strengths = new List<string>();
        
        if (model.ContextLength >= 100000)
            strengths.Add("Very large context window");
        else if (model.ContextLength >= 32000)
            strengths.Add("Large context window");
        
        if (model.Id != null)
        {
            if (model.Id.Contains("claude")) strengths.Add("Excellent for education and explanations");
            if (model.Id.Contains("gpt-4")) strengths.Add("Strong reasoning and comprehension");
            if (model.Id.Contains("gemini")) strengths.Add("Good for structured content");
            if (model.Id.Contains("mistral")) strengths.Add("Efficient and fast");
        }
        
        var price = model.Pricing?.GetPromptPricePerMillion() ?? 100;
        if (price < 1) strengths.Add("Very cost-effective");
        else if (price < 5) strengths.Add("Cost-effective");
        
        return strengths;
    }

    private async Task<string> SelectModelWithReasoningAsync(
        List<OpenRouterModelInfo> candidateModels, 
        string topic, 
        string skillLevel,
        ModelSelectionReasoning reasoning)
    {
        if (candidateModels.Count == 0)
            return "anthropic/claude-3.5-sonnet";

        // Create a concise representation of models for the reasoning prompt
        var modelsInfo = candidateModels.Select(m => new
        {
            id = m.Id,
            name = m.Name,
            context = m.ContextLength,
            promptPrice = m.Pricing?.GetPromptPricePerMillion() ?? 0,
            completionPrice = m.Pricing?.GetCompletionPricePerMillion() ?? 0,
            strengths = GetModelStrengths(m)
        }).ToList();

        var reasoningPrompt = $@"You are an AI model selection expert. Select the best model for generating educational training materials.

Topic: {topic}
Skill Level: {skillLevel}
Purpose: Generate comprehensive, well-structured training materials with multiple modules and lessons

Available models (with context length and pricing per 1M tokens):
{JsonSerializer.Serialize(modelsInfo, new JsonSerializerOptions { WriteIndented = true })}

Consider:
1. Model capability for educational content generation
2. Context length needed for comprehensive lessons
3. Cost-effectiveness for multiple API calls (we'll make 20+ calls)
4. Quality of explanations and examples
5. Ability to structure content clearly

Respond with ONLY the model ID (e.g., 'anthropic/claude-3.5-sonnet') on the first line, followed by a brief reasoning (2-3 sentences) on why this model is best for this specific educational task.";

        reasoning.ReasoningPrompt = reasoningPrompt;

        try
        {
            // Use reasoning model to select the best model
            var request = new OpenRouterRequest
            {
                Model = ReasoningModel,
                Messages = new List<Message>
                {
                    new Message
                    {
                        Role = "system",
                        Content = "You are an expert at selecting the optimal AI model for specific tasks based on requirements and constraints."
                    },
                    new Message
                    {
                        Role = "user",
                        Content = reasoningPrompt
                    }
                },
                Temperature = 0.3, // Lower temperature for more deterministic selection
                MaxTokens = 500
            };

            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(ChatApiUrl, content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var openRouterResponse = JsonSerializer.Deserialize<OpenRouterResponse>(responseContent, _jsonOptions);
                
                if (openRouterResponse?.Choices?.FirstOrDefault()?.Message?.Content is string reasoningResponse)
                {
                    reasoning.ReasoningResponse = reasoningResponse;
                    
                    // Extract model ID from first line
                    var lines = reasoningResponse.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                    if (lines.Length > 0)
                    {
                        var selectedModelId = lines[0].Trim();
                        
                        // Validate that the selected model is in our candidate list
                        if (candidateModels.Any(m => m.Id == selectedModelId))
                        {
                            reasoning.SelectionReasoning = lines.Length > 1 ? 
                                string.Join(" ", lines.Skip(1)) : 
                                "Selected based on overall suitability.";
                            return selectedModelId;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Reasoning model error: {ex.Message}");
        }

        // Fallback to highest scored model
        var fallbackModel = candidateModels.First().Id ?? "anthropic/claude-3.5-sonnet";
        reasoning.SelectionReasoning = "Selected highest-scored model from candidates.";
        return fallbackModel;
    }
}