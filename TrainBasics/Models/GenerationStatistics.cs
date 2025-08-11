using System.Text.Json.Serialization;

namespace TrainBasics.Models;

public class GenerationStatistics
{
    [JsonPropertyName("totalTimeTaken")]
    public TimeSpan TotalTimeTaken { get; set; }
    
    [JsonPropertyName("totalTimeTakenFormatted")]
    public string TotalTimeTakenFormatted => $"{TotalTimeTaken.Minutes}m {TotalTimeTaken.Seconds}s";
    
    [JsonPropertyName("totalTokensUsed")]
    public int TotalTokensUsed { get; set; }
    
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }
    
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }
    
    [JsonPropertyName("totalCost")]
    public decimal TotalCost { get; set; }
    
    [JsonPropertyName("totalCostFormatted")]
    public string TotalCostFormatted => $"${TotalCost:F4}";
    
    [JsonPropertyName("apiCalls")]
    public List<ApiCallStatistics> ApiCalls { get; set; } = new();
    
    [JsonPropertyName("generatedAt")]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("topic")]
    public string? Topic { get; set; }
    
    [JsonPropertyName("skillLevel")]
    public string? SkillLevel { get; set; }
    
    [JsonPropertyName("language")]
    public string? Language { get; set; }
    
    [JsonPropertyName("modulesGenerated")]
    public int ModulesGenerated { get; set; }
    
    [JsonPropertyName("lessonsGenerated")]
    public int LessonsGenerated { get; set; }
    
    [JsonPropertyName("primaryModel")]
    public string? PrimaryModel { get; set; }
    
    [JsonPropertyName("modelUsageSummary")]
    public Dictionary<string, ModelUsageStats> ModelUsageSummary { get; set; } = new();
    
    [JsonPropertyName("sectionBreakdown")]
    public SectionBreakdown? SectionBreakdown { get; set; }
}

public class ApiCallStatistics
{
    [JsonPropertyName("model")]
    public required string Model { get; set; }
    
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }
    
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }
    
    [JsonPropertyName("totalTokens")]
    public int TotalTokens { get; set; }
    
    [JsonPropertyName("cost")]
    public decimal Cost { get; set; }
    
    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("section")]
    public string? Section { get; set; }
    
    [JsonPropertyName("moduleNumber")]
    public int? ModuleNumber { get; set; }
    
    [JsonPropertyName("lessonNumber")]
    public int? LessonNumber { get; set; }
}

public class ModelUsageStats
{
    [JsonPropertyName("model")]
    public required string Model { get; set; }
    
    [JsonPropertyName("callCount")]
    public int CallCount { get; set; }
    
    [JsonPropertyName("totalTokens")]
    public int TotalTokens { get; set; }
    
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }
    
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }
    
    [JsonPropertyName("totalCost")]
    public decimal TotalCost { get; set; }
    
    [JsonPropertyName("totalCostFormatted")]
    public string TotalCostFormatted => $"${TotalCost:F4}";
    
    [JsonPropertyName("averageTokensPerCall")]
    public int AverageTokensPerCall => CallCount > 0 ? TotalTokens / CallCount : 0;
}

public class SectionBreakdown
{
    [JsonPropertyName("structureGeneration")]
    public SectionStats? StructureGeneration { get; set; }
    
    [JsonPropertyName("modules")]
    public List<ModuleStats> Modules { get; set; } = new();
}

public class SectionStats
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }
    
    [JsonPropertyName("tokens")]
    public int Tokens { get; set; }
    
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }
    
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }
    
    [JsonPropertyName("cost")]
    public decimal Cost { get; set; }
    
    [JsonPropertyName("costFormatted")]
    public string CostFormatted => $"${Cost:F4}";
    
    [JsonPropertyName("duration")]
    public TimeSpan? Duration { get; set; }
}

public class ModuleStats : SectionStats
{
    [JsonPropertyName("moduleTitle")]
    public string? ModuleTitle { get; set; }
    
    [JsonPropertyName("moduleNumber")]
    public int ModuleNumber { get; set; }
    
    [JsonPropertyName("lessons")]
    public List<LessonStats> Lessons { get; set; } = new();
    
    [JsonPropertyName("totalLessonTokens")]
    public int TotalLessonTokens => Lessons.Sum(l => l.Tokens);
    
    [JsonPropertyName("totalLessonCost")]
    public decimal TotalLessonCost => Lessons.Sum(l => l.Cost);
}

public class LessonStats : SectionStats
{
    [JsonPropertyName("lessonTitle")]
    public string? LessonTitle { get; set; }
    
    [JsonPropertyName("lessonNumber")]
    public int LessonNumber { get; set; }
}

public static class ModelPricing
{
    // Pricing per 1M tokens (as of 2024)
    // These are approximate prices - check OpenRouter for current pricing
    private static readonly Dictionary<string, (decimal InputPrice, decimal OutputPrice)> Prices = new()
    {
        ["anthropic/claude-3.5-sonnet"] = (3.00m, 15.00m),
        ["anthropic/claude-3-opus"] = (15.00m, 75.00m),
        ["anthropic/claude-3-haiku"] = (0.25m, 1.25m),
        ["openai/gpt-4-turbo"] = (10.00m, 30.00m),
        ["openai/gpt-4"] = (30.00m, 60.00m),
        ["openai/gpt-3.5-turbo"] = (0.50m, 1.50m),
        ["google/gemini-pro-1.5"] = (3.50m, 10.50m),
        ["google/gemini-pro"] = (0.50m, 1.50m),
    };
    
    public static decimal CalculateCost(string model, int promptTokens, int completionTokens)
    {
        // Default pricing if model not found
        var (inputPrice, outputPrice) = (5.00m, 15.00m);
        
        // Try to find exact match
        if (Prices.ContainsKey(model))
        {
            (inputPrice, outputPrice) = Prices[model];
        }
        else
        {
            // Try to find partial match
            foreach (var key in Prices.Keys)
            {
                if (model.Contains(key) || key.Contains(model))
                {
                    (inputPrice, outputPrice) = Prices[key];
                    break;
                }
            }
        }
        
        // Calculate cost (prices are per 1M tokens)
        var promptCost = (promptTokens / 1_000_000.0m) * inputPrice;
        var completionCost = (completionTokens / 1_000_000.0m) * outputPrice;
        
        return promptCost + completionCost;
    }
}