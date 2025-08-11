namespace TrainBasics.Models;

public static class OpenRouterModels
{
    public const string Claude35Sonnet = "anthropic/claude-3.5-sonnet";
    public const string Claude3Opus = "anthropic/claude-3-opus";
    public const string GPT4Turbo = "openai/gpt-4-turbo";
    public const string GPT4 = "openai/gpt-4";
    public const string Gemini15Pro = "google/gemini-pro-1.5";
    
    public static string SelectModelForTopic(string topic)
    {
        var lowerTopic = topic.ToLowerInvariant();
        
        // Use more powerful models for complex technical topics
        if (ContainsComplexTopic(lowerTopic))
        {
            return Claude3Opus;
        }
        
        // Use Claude 3.5 Sonnet for programming and technical content
        if (ContainsProgrammingTopic(lowerTopic))
        {
            return Claude35Sonnet;
        }
        
        // Default to GPT-4 Turbo for general topics
        return GPT4Turbo;
    }
    
    private static bool ContainsComplexTopic(string topic)
    {
        var complexTopics = new[] 
        { 
            "quantum", "machine learning", "deep learning", "distributed systems",
            "cryptography", "compiler", "operating system", "blockchain"
        };
        return complexTopics.Any(t => topic.Contains(t));
    }
    
    private static bool ContainsProgrammingTopic(string topic)
    {
        var programmingTopics = new[] 
        { 
            "programming", "coding", "development", "software", "algorithm",
            "data structure", "design pattern", "architecture", "api", "framework",
            "javascript", "python", "java", "c#", "rust", "go", "typescript"
        };
        return programmingTopics.Any(t => topic.Contains(t));
    }
}