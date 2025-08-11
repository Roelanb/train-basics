using System.Text;
using System.Text.Json;
using TrainBasics.Models;

namespace TrainBasics.Services;

public interface IMarkdownWriterService
{
    Task WriteTrainingContentAsync(TrainingContent content, string outputDirectory, GenerationStatistics? statistics = null, PromptStorage? promptStorage = null);
}

public class MarkdownWriterService : IMarkdownWriterService
{
    public async Task WriteTrainingContentAsync(TrainingContent content, string outputDirectory, GenerationStatistics? statistics = null, PromptStorage? promptStorage = null)
    {
        // Ensure output directory exists
        var fullPath = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(fullPath);
        
        Console.WriteLine($"Writing training materials to: {fullPath}");
        
        // Create main README file
        await WriteMainReadmeAsync(content, fullPath);
        
        // Create directory structure for modules
        var modulesPath = Path.Combine(fullPath, "modules");
        Directory.CreateDirectory(modulesPath);
        
        // Write each module to its own directory
        for (int i = 0; i < content.Modules.Count; i++)
        {
            var module = content.Modules[i];
            var moduleNumber = (i + 1).ToString("00");
            var moduleDirName = $"{moduleNumber}-{SanitizeFileName(module.Title)}";
            var modulePath = Path.Combine(modulesPath, moduleDirName);
            Directory.CreateDirectory(modulePath);
            
            await WriteModuleContentAsync(module, modulePath, moduleNumber);
        }
        
        // Create summary file
        await WriteSummaryFileAsync(content, fullPath);
        
        // Write generation statistics if provided
        if (statistics != null)
        {
            await WriteStatisticsFileAsync(statistics, fullPath);
        }
        
        // Write prompt storage if provided
        if (promptStorage != null)
        {
            await WritePromptStorageFileAsync(promptStorage, fullPath);
        }
        
        Console.WriteLine($"Successfully generated {content.Modules.Count} modules with {content.Modules.Sum(m => m.Lessons.Count)} lessons");
    }

    private async Task WriteMainReadmeAsync(TrainingContent content, string outputPath)
    {
        var sb = new StringBuilder();
        
        sb.AppendLine($"# {content.Title}");
        sb.AppendLine();
        sb.AppendLine($"**Topic:** {content.Topic}  ");
        sb.AppendLine($"**Skill Level:** {content.SkillLevel}  ");
        sb.AppendLine($"**Language:** {content.Language}  ");
        sb.AppendLine($"**Generated:** {content.GeneratedAt:yyyy-MM-dd HH:mm:ss} UTC  ");
        sb.AppendLine();
        
        sb.AppendLine("## 📚 Training Modules");
        sb.AppendLine();
        sb.AppendLine("This comprehensive training path consists of the following modules:");
        sb.AppendLine();
        
        // Table of contents
        sb.AppendLine("| Module | Title | Estimated Time | Lessons |");
        sb.AppendLine("|--------|-------|----------------|---------|");
        
        for (int i = 0; i < content.Modules.Count; i++)
        {
            var module = content.Modules[i];
            var moduleNumber = (i + 1).ToString("00");
            var moduleDirName = $"{moduleNumber}-{SanitizeFileName(module.Title)}";
            sb.AppendLine($"| {moduleNumber} | [{module.Title}](modules/{moduleDirName}/README.md) | {module.EstimatedHours} hours | {module.Lessons.Count} |");
        }
        
        sb.AppendLine();
        sb.AppendLine("## 🎯 Learning Path Overview");
        sb.AppendLine();
        sb.AppendLine($"This training program is designed for **{content.SkillLevel}** learners who want to master **{content.Topic}**.");
        sb.AppendLine();
        
        sb.AppendLine("### Prerequisites");
        sb.AppendLine();
        sb.AppendLine(GetPrerequisites(content.SkillLevel));
        sb.AppendLine();
        
        sb.AppendLine("### What You'll Learn");
        sb.AppendLine();
        
        foreach (var module in content.Modules)
        {
            sb.AppendLine($"- **{module.Title}**: {module.Description}");
        }
        
        sb.AppendLine();
        sb.AppendLine("## 🚀 Getting Started");
        sb.AppendLine();
        sb.AppendLine("1. Start with Module 01 and progress sequentially through the modules");
        sb.AppendLine("2. Complete all exercises in each lesson before moving forward");
        sb.AppendLine("3. Use the provided resources for deeper understanding");
        sb.AppendLine("4. Practice regularly and build projects to reinforce your learning");
        sb.AppendLine();
        
        sb.AppendLine("## 📊 Progress Tracking");
        sb.AppendLine();
        sb.AppendLine("Use the checklist below to track your progress:");
        sb.AppendLine();
        
        foreach (var module in content.Modules)
        {
            sb.AppendLine($"- [ ] {module.Title}");
            foreach (var lesson in module.Lessons)
            {
                sb.AppendLine($"  - [ ] {lesson.Title}");
            }
        }
        
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("*Generated by TrainBasics - AI-Powered Training Material Generator*");
        
        var readmePath = Path.Combine(outputPath, "README.md");
        await File.WriteAllTextAsync(readmePath, sb.ToString());
    }

    private async Task WriteModuleContentAsync(Module module, string modulePath, string moduleNumber)
    {
        // Create module README
        var moduleReadme = new StringBuilder();
        
        moduleReadme.AppendLine($"# Module {moduleNumber}: {module.Title}");
        moduleReadme.AppendLine();
        moduleReadme.AppendLine($"**Description:** {module.Description}  ");
        moduleReadme.AppendLine($"**Estimated Time:** {module.EstimatedHours} hours  ");
        moduleReadme.AppendLine($"**Lessons:** {module.Lessons.Count}  ");
        moduleReadme.AppendLine();
        
        moduleReadme.AppendLine("## 📖 Lessons in This Module");
        moduleReadme.AppendLine();
        
        for (int i = 0; i < module.Lessons.Count; i++)
        {
            var lesson = module.Lessons[i];
            var lessonNumber = (i + 1).ToString("00");
            var lessonFileName = $"lesson-{lessonNumber}.md";
            
            moduleReadme.AppendLine($"### [{lessonNumber}. {lesson.Title}]({lessonFileName})");
            
            if (lesson.Objectives.Any())
            {
                moduleReadme.AppendLine();
                moduleReadme.AppendLine("**Learning Objectives:**");
                foreach (var objective in lesson.Objectives)
                {
                    moduleReadme.AppendLine($"- {objective}");
                }
            }
            moduleReadme.AppendLine();
        }
        
        moduleReadme.AppendLine("## 🎯 Module Objectives");
        moduleReadme.AppendLine();
        moduleReadme.AppendLine("By the end of this module, you will:");
        moduleReadme.AppendLine();
        
        foreach (var lesson in module.Lessons)
        {
            foreach (var objective in lesson.Objectives)
            {
                moduleReadme.AppendLine($"- {objective}");
            }
        }
        
        moduleReadme.AppendLine();
        moduleReadme.AppendLine("## 📚 How to Use This Module");
        moduleReadme.AppendLine();
        moduleReadme.AppendLine("1. Read through each lesson sequentially");
        moduleReadme.AppendLine("2. Complete all exercises before moving to the next lesson");
        moduleReadme.AppendLine("3. Review the resources for additional learning");
        moduleReadme.AppendLine("4. Take notes and practice the concepts");
        moduleReadme.AppendLine();
        
        var moduleReadmePath = Path.Combine(modulePath, "README.md");
        await File.WriteAllTextAsync(moduleReadmePath, moduleReadme.ToString());
        
        // Write individual lesson files
        for (int i = 0; i < module.Lessons.Count; i++)
        {
            var lesson = module.Lessons[i];
            var lessonNumber = (i + 1).ToString("00");
            await WriteLessonFileAsync(lesson, modulePath, lessonNumber, module.Title);
        }
    }

    private async Task WriteLessonFileAsync(Lesson lesson, string modulePath, string lessonNumber, string moduleTitle)
    {
        var sb = new StringBuilder();
        
        sb.AppendLine($"# Lesson {lessonNumber}: {lesson.Title}");
        sb.AppendLine();
        sb.AppendLine($"**Module:** {moduleTitle}  ");
        sb.AppendLine();
        
        if (lesson.Objectives.Any())
        {
            sb.AppendLine("## 🎯 Learning Objectives");
            sb.AppendLine();
            sb.AppendLine("By the end of this lesson, you will be able to:");
            sb.AppendLine();
            foreach (var objective in lesson.Objectives)
            {
                sb.AppendLine($"- {objective}");
            }
            sb.AppendLine();
        }
        
        sb.AppendLine("## 📚 Lesson Content");
        sb.AppendLine();
        sb.AppendLine(lesson.Content);
        sb.AppendLine();
        
        if (lesson.Exercises.Any())
        {
            sb.AppendLine("## 💪 Hands-On Exercises");
            sb.AppendLine();
            sb.AppendLine("> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.");
            sb.AppendLine();
            
            for (int i = 0; i < lesson.Exercises.Count; i++)
            {
                var exercise = lesson.Exercises[i];
                
                // Check if the exercise is already well-formatted
                if (exercise.Contains("**Difficulty:**") || exercise.Contains("**Objective:**"))
                {
                    // Exercise is already detailed, use as-is
                    sb.AppendLine(exercise);
                }
                else if (exercise.Length > 200)
                {
                    // This is likely an enhanced exercise, format it nicely
                    sb.AppendLine($"### 🎯 Exercise {i + 1}");
                    sb.AppendLine();
                    sb.AppendLine("<details>");
                    sb.AppendLine("<summary><strong>Click to view exercise details</strong></summary>");
                    sb.AppendLine();
                    sb.AppendLine(exercise);
                    sb.AppendLine();
                    sb.AppendLine("</details>");
                }
                else
                {
                    // Simple exercise, add some structure
                    sb.AppendLine($"### Exercise {i + 1}");
                    sb.AppendLine();
                    sb.AppendLine($"📝 **Task:** {exercise}");
                }
                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine();
            }
            
            sb.AppendLine("### 🏆 Challenge Yourself");
            sb.AppendLine();
            sb.AppendLine("After completing all exercises:");
            sb.AppendLine("- Try combining concepts from multiple exercises");
            sb.AppendLine("- Modify the exercises to explore edge cases");
            sb.AppendLine("- Create your own exercise based on the lesson content");
            sb.AppendLine();
        }
        
        if (lesson.Resources.Any())
        {
            sb.AppendLine("## 📖 Additional Resources");
            sb.AppendLine();
            sb.AppendLine("Explore these resources for deeper understanding:");
            sb.AppendLine();
            foreach (var resource in lesson.Resources)
            {
                sb.AppendLine($"- {resource}");
            }
            sb.AppendLine();
        }
        
        sb.AppendLine("## ✅ Lesson Summary");
        sb.AppendLine();
        sb.AppendLine("In this lesson, you've learned about the key concepts covered above. Make sure to:");
        sb.AppendLine();
        sb.AppendLine("- Review the main concepts");
        sb.AppendLine("- Complete all exercises");
        sb.AppendLine("- Explore the additional resources");
        sb.AppendLine("- Take notes for future reference");
        sb.AppendLine();
        
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("[← Back to Module](README.md) | [Next Lesson →](#)");
        
        var lessonFileName = $"lesson-{lessonNumber}.md";
        var lessonPath = Path.Combine(modulePath, lessonFileName);
        await File.WriteAllTextAsync(lessonPath, sb.ToString());
    }

    private async Task WriteSummaryFileAsync(TrainingContent content, string outputPath)
    {
        var sb = new StringBuilder();
        
        sb.AppendLine($"# Training Summary: {content.Title}");
        sb.AppendLine();
        sb.AppendLine("## 📊 Training Statistics");
        sb.AppendLine();
        sb.AppendLine($"- **Total Modules:** {content.Modules.Count}");
        sb.AppendLine($"- **Total Lessons:** {content.Modules.Sum(m => m.Lessons.Count)}");
        sb.AppendLine($"- **Total Estimated Time:** {content.Modules.Sum(m => m.EstimatedHours)} hours");
        sb.AppendLine($"- **Skill Level:** {content.SkillLevel}");
        sb.AppendLine($"- **Language:** {content.Language}");
        sb.AppendLine();
        
        sb.AppendLine("## 🗂️ Content Structure");
        sb.AppendLine();
        
        foreach (var module in content.Modules)
        {
            sb.AppendLine($"### {module.Title}");
            sb.AppendLine($"- **Duration:** {module.EstimatedHours} hours");
            sb.AppendLine($"- **Lessons:** {module.Lessons.Count}");
            sb.AppendLine("- **Topics Covered:**");
            foreach (var lesson in module.Lessons)
            {
                sb.AppendLine($"  - {lesson.Title}");
            }
            sb.AppendLine();
        }
        
        sb.AppendLine("## 🎓 Completion Certificate");
        sb.AppendLine();
        sb.AppendLine("Upon completing all modules and exercises, you will have gained comprehensive knowledge in:");
        sb.AppendLine($"**{content.Topic}** at the **{content.SkillLevel}** level.");
        sb.AppendLine();
        
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine($"*Generated on {content.GeneratedAt:yyyy-MM-dd HH:mm:ss} UTC*");
        
        var summaryPath = Path.Combine(outputPath, "SUMMARY.md");
        await File.WriteAllTextAsync(summaryPath, sb.ToString());
    }

    private string GetPrerequisites(string skillLevel)
    {
        return skillLevel.ToLowerInvariant() switch
        {
            "beginner" => "- Basic computer literacy\n- Enthusiasm to learn\n- No prior experience required",
            "intermediate" => "- Fundamental understanding of the topic\n- Some practical experience\n- Familiarity with basic concepts",
            "advanced" => "- Strong foundation in the subject matter\n- Significant hands-on experience\n- Understanding of complex concepts",
            _ => "- Appropriate background knowledge for the skill level"
        };
    }

    private async Task WriteStatisticsFileAsync(GenerationStatistics statistics, string outputPath)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        var json = JsonSerializer.Serialize(statistics, jsonOptions);
        var statisticsPath = Path.Combine(outputPath, "generation-statistics.json");
        await File.WriteAllTextAsync(statisticsPath, json);
        
        Console.WriteLine($"📊 Generation statistics saved to: generation-statistics.json");
        Console.WriteLine($"   Total Time: {statistics.TotalTimeTakenFormatted}");
        Console.WriteLine($"   Total Tokens: {statistics.TotalTokensUsed:N0}");
        Console.WriteLine($"   Total Cost: {statistics.TotalCostFormatted}");
    }
    
    private async Task WritePromptStorageFileAsync(PromptStorage promptStorage, string outputPath)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        var json = JsonSerializer.Serialize(promptStorage, jsonOptions);
        var promptsPath = Path.Combine(outputPath, "prompts-used.json");
        await File.WriteAllTextAsync(promptsPath, json);
        
        Console.WriteLine($"📝 Prompts saved to: prompts-used.json");
        Console.WriteLine($"   Total Prompts: {promptStorage.Prompts.Count}");
        if (promptStorage.ModelSelectionReasoning != null)
        {
            Console.WriteLine($"   Selected Model: {promptStorage.ModelSelectionReasoning.SelectedModel}");
            Console.WriteLine($"   Models Evaluated: {promptStorage.ModelSelectionReasoning.AvailableModelsCount}");
        }
    }
    
    private string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        return sanitized.Replace(" ", "-").ToLowerInvariant();
    }
}