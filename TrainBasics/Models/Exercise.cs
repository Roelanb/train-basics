namespace TrainBasics.Models;

public class Exercise
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Objective { get; set; }
    public required ExerciseDifficulty Difficulty { get; set; }
    public required int EstimatedMinutes { get; set; }
    public List<string> Prerequisites { get; set; } = new();
    public List<ExerciseStep> Steps { get; set; } = new();
    public List<string> Hints { get; set; } = new();
    public string? ExpectedOutcome { get; set; }
    public string? SampleSolution { get; set; }
    public List<string> CommonMistakes { get; set; } = new();
    public List<string> Extensions { get; set; } = new();
    public List<string> RealWorldApplication { get; set; } = new();
}

public class ExerciseStep
{
    public required int StepNumber { get; set; }
    public required string Instruction { get; set; }
    public string? ExpectedResult { get; set; }
    public string? Note { get; set; }
}

public enum ExerciseDifficulty
{
    Beginner,
    Intermediate,
    Advanced,
    Challenge
}

public class EnhancedLesson : Lesson
{
    public List<Exercise> DetailedExercises { get; set; } = new();
    public string? PracticalProject { get; set; }
    public string? QuizQuestions { get; set; }
}