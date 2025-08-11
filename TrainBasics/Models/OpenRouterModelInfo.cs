using System.Text.Json;
using System.Text.Json.Serialization;

namespace TrainBasics.Models;

public class OpenRouterModelInfo
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("context_length")]
    [JsonConverter(typeof(FlexibleNumberConverter))]
    public int ContextLength { get; set; }
    
    [JsonPropertyName("pricing")]
    public ModelPricingInfo? Pricing { get; set; }
    
    [JsonPropertyName("top_provider")]
    public ProviderInfo? TopProvider { get; set; }
    
    [JsonPropertyName("architecture")]
    public Architecture? Architecture { get; set; }
}

public class ModelPricingInfo
{
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }
    
    [JsonPropertyName("completion")]
    public string? Completion { get; set; }
    
    [JsonPropertyName("request")]
    public string? Request { get; set; }
    
    [JsonPropertyName("image")]
    public string? Image { get; set; }
    
    public decimal GetPromptPricePerMillion()
    {
        if (decimal.TryParse(Prompt, out var price))
            return price * 1_000_000;
        return 0;
    }
    
    public decimal GetCompletionPricePerMillion()
    {
        if (decimal.TryParse(Completion, out var price))
            return price * 1_000_000;
        return 0;
    }
}

public class ProviderInfo
{
    [JsonPropertyName("context_length")]
    [JsonConverter(typeof(FlexibleNumberConverter))]
    public int ContextLength { get; set; }
    
    [JsonPropertyName("max_completion_tokens")]
    [JsonConverter(typeof(FlexibleNullableNumberConverter))]
    public int? MaxCompletionTokens { get; set; }
    
    [JsonPropertyName("is_moderated")]
    public bool IsModerated { get; set; }
}

public class Architecture
{
    [JsonPropertyName("modality")]
    public string? Modality { get; set; }
    
    [JsonPropertyName("tokenizer")]
    public string? Tokenizer { get; set; }
    
    [JsonPropertyName("instruct_type")]
    public string? InstructType { get; set; }
}

public class OpenRouterModelsResponse
{
    [JsonPropertyName("data")]
    public List<OpenRouterModelInfo> Data { get; set; } = new();
}

// Custom converter to handle flexible number formats (int, string, null)
public class FlexibleNumberConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                return reader.GetInt32();
            case JsonTokenType.String:
                var stringValue = reader.GetString();
                if (int.TryParse(stringValue, out var result))
                    return result;
                // Try to extract number from string like "128k" or "128000"
                if (!string.IsNullOrEmpty(stringValue))
                {
                    // Remove non-numeric suffixes
                    var numericPart = System.Text.RegularExpressions.Regex.Match(stringValue, @"\d+").Value;
                    if (int.TryParse(numericPart, out var parsed))
                    {
                        // Handle 'k' suffix
                        if (stringValue.EndsWith("k", StringComparison.OrdinalIgnoreCase))
                            return parsed * 1000;
                        return parsed;
                    }
                }
                return 0;
            case JsonTokenType.Null:
                return 0;
            default:
                return 0;
        }
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value);
    }
}

// Nullable version of the converter
public class FlexibleNullableNumberConverter : JsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                return reader.GetInt32();
            case JsonTokenType.String:
                var stringValue = reader.GetString();
                if (int.TryParse(stringValue, out var result))
                    return result;
                // Try to extract number from string like "128k" or "128000"
                if (!string.IsNullOrEmpty(stringValue))
                {
                    // Remove non-numeric suffixes
                    var numericPart = System.Text.RegularExpressions.Regex.Match(stringValue, @"\d+").Value;
                    if (int.TryParse(numericPart, out var parsed))
                    {
                        // Handle 'k' suffix
                        if (stringValue.EndsWith("k", StringComparison.OrdinalIgnoreCase))
                            return parsed * 1000;
                        return parsed;
                    }
                }
                return null;
            case JsonTokenType.Null:
                return null;
            default:
                return null;
        }
    }

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteNumberValue(value.Value);
        else
            writer.WriteNullValue();
    }
}