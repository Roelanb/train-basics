namespace TrainBasics.Models;

public class TrainingRequest
{
    public required string Topic { get; set; }
    public required string SkillLevel { get; set; }
    public required string Language { get; set; }
    public required string OutputDirectory { get; set; }
    public int NumberOfLessons { get; set; } = 3;

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Topic) &&
               !string.IsNullOrWhiteSpace(SkillLevel) &&
               !string.IsNullOrWhiteSpace(Language) &&
               !string.IsNullOrWhiteSpace(OutputDirectory) &&
               IsValidSkillLevel(SkillLevel) &&
               NumberOfLessons > 0;
    }

    private static bool IsValidSkillLevel(string level)
    {
        var validLevels = new[] { "beginner", "intermediate", "advanced" };
        return validLevels.Contains(level.ToLowerInvariant());
    }
}