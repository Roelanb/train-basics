namespace TrainBasics.Models;

public class TrainingContent
{
    public required string Title { get; set; }
    public required string Topic { get; set; }
    public required string SkillLevel { get; set; }
    public required string Language { get; set; }
    public List<Module> Modules { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class Module
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public List<Lesson> Lessons { get; set; } = new();
    public int EstimatedHours { get; set; }
}

public class Lesson
{
    public required string Title { get; set; }
    public required string Content { get; set; }
    public List<string> Objectives { get; set; } = new();
    public List<string> Exercises { get; set; } = new();
    public List<string> Resources { get; set; } = new();
}