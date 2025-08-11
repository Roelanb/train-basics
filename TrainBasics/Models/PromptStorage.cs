using System.Text.Json.Serialization;

namespace TrainBasics.Models;

public class PromptStorage
{
    [JsonPropertyName("generatedAt")]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("topic")]
    public string? Topic { get; set; }
    
    [JsonPropertyName("skillLevel")]
    public string? SkillLevel { get; set; }
    
    [JsonPropertyName("language")]
    public string? Language { get; set; }
    
    [JsonPropertyName("modelSelectionReasoning")]
    public ModelSelectionReasoning? ModelSelectionReasoning { get; set; }
    
    [JsonPropertyName("prompts")]
    public List<StoredPrompt> Prompts { get; set; } = new();
}

public class ModelSelectionReasoning
{
    [JsonPropertyName("reasoningModel")]
    public string? ReasoningModel { get; set; }
    
    [JsonPropertyName("availableModelsCount")]
    public int AvailableModelsCount { get; set; }
    
    [JsonPropertyName("consideredModels")]
    public List<ConsideredModel> ConsideredModels { get; set; } = new();
    
    [JsonPropertyName("selectedModel")]
    public string? SelectedModel { get; set; }
    
    [JsonPropertyName("selectionReasoning")]
    public string? SelectionReasoning { get; set; }
    
    [JsonPropertyName("reasoningPrompt")]
    public string? ReasoningPrompt { get; set; }
    
    [JsonPropertyName("reasoningResponse")]
    public string? ReasoningResponse { get; set; }
}

public class ConsideredModel
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("contextLength")]
    public int ContextLength { get; set; }
    
    [JsonPropertyName("promptPrice")]
    public decimal PromptPrice { get; set; }
    
    [JsonPropertyName("completionPrice")]
    public decimal CompletionPrice { get; set; }
    
    [JsonPropertyName("strengths")]
    public List<string> Strengths { get; set; } = new();
}

public class StoredPrompt
{
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }
    
    [JsonPropertyName("section")]
    public string? Section { get; set; }
    
    [JsonPropertyName("moduleNumber")]
    public int? ModuleNumber { get; set; }
    
    [JsonPropertyName("lessonNumber")]
    public int? LessonNumber { get; set; }
    
    [JsonPropertyName("model")]
    public string? Model { get; set; }
    
    [JsonPropertyName("systemPrompt")]
    public string? SystemPrompt { get; set; }
    
    [JsonPropertyName("userPrompt")]
    public string? UserPrompt { get; set; }
    
    [JsonPropertyName("temperature")]
    public double Temperature { get; set; }
    
    [JsonPropertyName("maxTokens")]
    public int MaxTokens { get; set; }
    
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }
    
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }
    
    [JsonPropertyName("totalTokens")]
    public int TotalTokens { get; set; }
    
    [JsonPropertyName("cost")]
    public decimal Cost { get; set; }
    
    [JsonPropertyName("responseLength")]
    public int ResponseLength { get; set; }
}