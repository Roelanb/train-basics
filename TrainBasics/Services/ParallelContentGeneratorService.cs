using System.Collections.Concurrent;
using System.Text.Json;
using TrainBasics.Models;

namespace TrainBasics.Services;

public class ParallelContentGeneratorService : IContentGeneratorService
{
    private readonly IOpenRouterService _openRouterService;
    private readonly IModelSelectionService _modelSelectionService;
    private readonly GenerationStatistics _statistics;
    private readonly PromptStorage _promptStorage;
    private readonly SemaphoreSlim _rateLimitSemaphore;
    private readonly ConcurrentBag<ApiCallStatistics> _apiCallsBag;
    private readonly ConcurrentBag<StoredPrompt> _promptsBag;
    private readonly object _statsLock = new object();

    public ParallelContentGeneratorService(IOpenRouterService openRouterService, IModelSelectionService modelSelectionService)
    {
        _openRouterService = openRouterService;
        _modelSelectionService = modelSelectionService;
        _statistics = new GenerationStatistics();
        _promptStorage = new PromptStorage();
        _apiCallsBag = new ConcurrentBag<ApiCallStatistics>();
        _promptsBag = new ConcurrentBag<StoredPrompt>();
        
        // Limit concurrent API calls to avoid rate limiting (3 concurrent calls max)
        _rateLimitSemaphore = new SemaphoreSlim(3, 3);
    }

    public async Task<(TrainingContent Content, GenerationStatistics Statistics, PromptStorage PromptStorage)> GenerateTrainingContentAsync(TrainingRequest request)
    {
        // Initialize statistics and prompt storage with request information
        _statistics.Topic = request.Topic;
        _statistics.SkillLevel = request.SkillLevel;
        _statistics.Language = request.Language;
        _statistics.SectionBreakdown = new SectionBreakdown();
        
        _promptStorage.Topic = request.Topic;
        _promptStorage.SkillLevel = request.SkillLevel;
        _promptStorage.Language = request.Language;
        
        // Use intelligent model selection with reasoning
        Console.WriteLine("Selecting optimal model for your topic...");
        var (selectedModel, modelReasoning) = await _modelSelectionService.SelectBestModelAsync(request.Topic, request.SkillLevel);
        var model = selectedModel;
        _statistics.PrimaryModel = model;
        _promptStorage.ModelSelectionReasoning = modelReasoning;

        Console.WriteLine($"Generating training content using model: {model}");
        Console.WriteLine($"Topic: {request.Topic}, Level: {request.SkillLevel}, Language: {request.Language}");
        
        // Create a comprehensive prompt for the training content
        var prompt = CreateTrainingPrompt(request);
        
        // Generate the content structure (this needs to be sequential)
        var structureStartTime = DateTime.UtcNow;
        var (structureResponse, structureStats, structurePrompt) = await _openRouterService.GenerateContentAsync(
            prompt, model, "Structure Generation", "Structure");
        structureStats.Section = "Structure";
        _apiCallsBag.Add(structureStats);
        _promptsBag.Add(structurePrompt);
        
        // Track structure generation statistics
        _statistics.SectionBreakdown.StructureGeneration = new SectionStats
        {
            Model = model,
            Tokens = structureStats.TotalTokens,
            PromptTokens = structureStats.PromptTokens,
            CompletionTokens = structureStats.CompletionTokens,
            Cost = structureStats.Cost,
            Duration = DateTime.UtcNow - structureStartTime
        };
        
        // Parse the response into structured content
        var trainingContent = ParseTrainingContent(structureResponse, request);
        
        // Generate detailed content for each module IN PARALLEL
        await GenerateDetailedModuleContentParallel(trainingContent, request, model);
        
        // Consolidate statistics from concurrent collections
        _statistics.ApiCalls.AddRange(_apiCallsBag);
        _promptStorage.Prompts.AddRange(_promptsBag);
        
        // Update final statistics
        _statistics.ModulesGenerated = trainingContent.Modules.Count;
        _statistics.LessonsGenerated = trainingContent.Modules.Sum(m => m.Lessons.Count);
        _statistics.TotalTokensUsed = _statistics.ApiCalls.Sum(c => c.TotalTokens);
        _statistics.PromptTokens = _statistics.ApiCalls.Sum(c => c.PromptTokens);
        _statistics.CompletionTokens = _statistics.ApiCalls.Sum(c => c.CompletionTokens);
        _statistics.TotalCost = _statistics.ApiCalls.Sum(c => c.Cost);
        
        // Generate model usage summary
        GenerateModelUsageSummary();
        
        return (trainingContent, _statistics, _promptStorage);
    }

    private async Task GenerateDetailedModuleContentParallel(TrainingContent content, TrainingRequest request, string model)
    {
        var totalLessons = content.Modules.Sum(m => m.Lessons.Count);
        var processedLessons = 0;
        
        Console.WriteLine($"Generating content for {totalLessons} lessons in parallel (up to 3 concurrent)...");
        
        // Process all modules in parallel
        var moduleTasks = content.Modules.Select(async (module, moduleIndex) =>
        {
            var moduleNumber = moduleIndex + 1;
            var moduleStats = new ModuleStats
            {
                ModuleTitle = module.Title,
                ModuleNumber = moduleNumber,
                Model = model
            };
            var moduleStartTime = DateTime.UtcNow;
            
            // Process all lessons in the module in parallel
            var lessonTasks = module.Lessons.Select(async (lesson, lessonIndex) =>
            {
                var lessonNumber = lessonIndex + 1;
                
                // Wait for rate limit semaphore
                await _rateLimitSemaphore.WaitAsync();
                
                try
                {
                    var currentProgress = Interlocked.Increment(ref processedLessons);
                    Console.WriteLine($"  [{currentProgress}/{totalLessons}] Generating: Module {moduleNumber}, Lesson {lessonNumber} - {lesson.Title}");
                    
                    var lessonPrompt = CreateLessonPrompt(module, lesson, moduleNumber, lessonNumber, request);
                    
                    var lessonStartTime = DateTime.UtcNow;
                    var (lessonContent, lessonStats, lessonPromptDetails) = await _openRouterService.GenerateContentAsync(
                        lessonPrompt, 
                        model, 
                        $"Module {moduleNumber}, Lesson {lessonNumber}: {lesson.Title}",
                        "Lesson",
                        moduleNumber,
                        lessonNumber
                    );
                    
                    lessonStats.Section = "Lesson";
                    lessonStats.ModuleNumber = moduleNumber;
                    lessonStats.LessonNumber = lessonNumber;
                    _apiCallsBag.Add(lessonStats);
                    _promptsBag.Add(lessonPromptDetails);
                    lesson.Content = lessonContent;
                    
                    // Track lesson statistics
                    var lessonStat = new LessonStats
                    {
                        LessonTitle = lesson.Title,
                        LessonNumber = lessonNumber,
                        Model = model,
                        Tokens = lessonStats.TotalTokens,
                        PromptTokens = lessonStats.PromptTokens,
                        CompletionTokens = lessonStats.CompletionTokens,
                        Cost = lessonStats.Cost,
                        Duration = DateTime.UtcNow - lessonStartTime
                    };
                    
                    lock (moduleStats.Lessons)
                    {
                        moduleStats.Lessons.Add(lessonStat);
                    }
                    
                    // Extract exercises and resources from the content
                    ExtractExercisesAndResources(lesson, lessonContent);
                    
                    // Generate enhanced exercises if needed (also in parallel)
                    await GenerateEnhancedExercisesAsync(lesson, module, request, model, moduleNumber, lessonNumber);
                    
                    Console.WriteLine($"  ✓ Completed: Module {moduleNumber}, Lesson {lessonNumber}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ✗ Error in Module {moduleNumber}, Lesson {lessonNumber}: {ex.Message}");
                    lesson.Content = $"Content generation failed for this lesson. Error: {ex.Message}";
                }
                finally
                {
                    _rateLimitSemaphore.Release();
                }
            });
            
            // Wait for all lessons in this module to complete
            await Task.WhenAll(lessonTasks);
            
            // Update module statistics
            moduleStats.Duration = DateTime.UtcNow - moduleStartTime;
            moduleStats.Tokens = moduleStats.TotalLessonTokens;
            moduleStats.Cost = moduleStats.TotalLessonCost;
            
            lock (_statsLock)
            {
                _statistics.SectionBreakdown?.Modules.Add(moduleStats);
            }
        });
        
        // Wait for all modules to complete
        await Task.WhenAll(moduleTasks);
        
        Console.WriteLine($"✅ All {totalLessons} lessons generated successfully!");
    }

    private string CreateLessonPrompt(Module module, Lesson lesson, int moduleNumber, int lessonNumber, TrainingRequest request)
    {
        return $@"Create detailed training content for the following lesson:
Module: {module.Title}
Lesson: {lesson.Title}
Topic: {request.Topic}
Skill Level: {request.SkillLevel}
Language: {request.Language}

Learning Objectives:
{string.Join("\n", lesson.Objectives.Select(o => $"- {o}"))}

Please provide:
1. Comprehensive explanation of the concepts (at least 500 words)
2. Step-by-step examples with code or practical demonstrations
3. **DETAILED EXERCISES SECTION**: Create 3-5 elaborate, meaningful exercises that:
   - Directly relate to the lesson content
   - Include clear objectives and expected outcomes
   - Provide step-by-step instructions
   - Offer hints for struggling learners
   - Include sample solutions or approaches
   - Range from basic to challenging difficulty
   - Connect to real-world applications
   - Each exercise should be at least 150-200 words with full context
4. Additional resources for further learning
5. Key takeaways and summary

For the exercises section, use this format for EACH exercise:

### Exercise [Number]: [Descriptive Title]
**Difficulty:** [Beginner/Intermediate/Advanced/Challenge]
**Estimated Time:** [X minutes]
**Objective:** [What the learner will achieve]

**Description:**
[Detailed description of what needs to be done and why it's important]

**Instructions:**
1. [Step 1 with specific details]
2. [Step 2 with specific details]
3. [Continue with all necessary steps]

**Expected Outcome:**
[What the result should look like or accomplish]

**Hints:**
- [Hint 1 to help if stuck]
- [Hint 2 with additional guidance]

**Sample Solution/Approach:**
[Provide a complete or partial solution with explanation]

**Real-World Application:**
[Explain how this exercise relates to actual scenarios]

**Extension Challenge:** (Optional)
[Additional challenge for advanced learners]

Make the content engaging, practical, and appropriate for {request.SkillLevel} learners.
Write all content in {request.Language}.";
    }

    // The rest of the methods remain the same as the original ContentGeneratorService
    private string CreateTrainingPrompt(TrainingRequest request)
    {
        return $@"Create a comprehensive training curriculum for the following:
Topic: {request.Topic}
Skill Level: {request.SkillLevel}
Language: {request.Language}

Please provide a structured learning path in JSON format with the following structure:
{{
  ""title"": ""Complete training title"",
  ""modules"": [
    {{
      ""title"": ""Module title"",
      ""description"": ""Module description"",
      ""estimatedHours"": number,
      ""lessons"": [
        {{
          ""title"": ""Lesson title"",
          ""objectives"": [""objective1"", ""objective2""],
          ""keyTopics"": [""topic1"", ""topic2""]
        }}
      ]
    }}
  ]
}}

Requirements:
1. Create 4-6 modules appropriate for {request.SkillLevel} level
2. Each module should have exactly {request.NumberOfLessons} lessons
3. Content should be in {request.Language} language
4. Include practical exercises and real-world applications
5. Progress from foundational concepts to advanced topics
6. Include estimated learning time for each module

Focus on creating a complete, practical, and engaging curriculum that will help learners master {request.Topic}.";
    }

    private TrainingContent ParseTrainingContent(string response, TrainingRequest request)
    {
        var trainingContent = new TrainingContent
        {
            Title = $"{request.Topic} Training Path - {request.SkillLevel} Level",
            Topic = request.Topic,
            SkillLevel = request.SkillLevel,
            Language = request.Language
        };

        try
        {
            // Try to parse JSON structure from the response
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}') + 1;
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = response.Substring(jsonStart, jsonEnd - jsonStart);
                using var document = JsonDocument.Parse(jsonContent);
                var root = document.RootElement;

                if (root.TryGetProperty("title", out var titleElement))
                {
                    trainingContent.Title = titleElement.GetString() ?? trainingContent.Title;
                }

                if (root.TryGetProperty("modules", out var modulesElement) && modulesElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var moduleElement in modulesElement.EnumerateArray())
                    {
                        var module = new Module
                        {
                            Title = moduleElement.GetProperty("title").GetString() ?? "Module",
                            Description = moduleElement.GetProperty("description").GetString() ?? "",
                            EstimatedHours = moduleElement.TryGetProperty("estimatedHours", out var hours) ? hours.GetInt32() : 4
                        };

                        if (moduleElement.TryGetProperty("lessons", out var lessonsElement) && lessonsElement.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var lessonElement in lessonsElement.EnumerateArray())
                            {
                                var lesson = new Lesson
                                {
                                    Title = lessonElement.GetProperty("title").GetString() ?? "Lesson",
                                    Content = "" // Will be filled in detail generation
                                };

                                if (lessonElement.TryGetProperty("objectives", out var objectivesElement) && objectivesElement.ValueKind == JsonValueKind.Array)
                                {
                                    foreach (var objective in objectivesElement.EnumerateArray())
                                    {
                                        lesson.Objectives.Add(objective.GetString() ?? "");
                                    }
                                }

                                module.Lessons.Add(lesson);
                            }
                        }

                        trainingContent.Modules.Add(module);
                    }
                }
            }
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Failed to parse JSON structure: {ex.Message}");
            // Fall back to creating a basic structure
            CreateFallbackStructure(trainingContent, request);
        }

        // Ensure we have at least some content
        if (!trainingContent.Modules.Any())
        {
            CreateFallbackStructure(trainingContent, request);
        }

        return trainingContent;
    }

    private void CreateFallbackStructure(TrainingContent content, TrainingRequest request)
    {
        // Create a basic structure if parsing fails
        var moduleCount = request.SkillLevel.ToLowerInvariant() == "beginner" ? 4 : 5;
        
        for (int i = 1; i <= moduleCount; i++)
        {
            var module = new Module
            {
                Title = $"Module {i}: {request.Topic} Fundamentals Part {i}",
                Description = $"Core concepts and practices for {request.Topic}",
                EstimatedHours = 8
            };

            for (int j = 1; j <= request.NumberOfLessons; j++)
            {
                module.Lessons.Add(new Lesson
                {
                    Title = $"Lesson {i}.{j}",
                    Content = ""
                });
            }

            content.Modules.Add(module);
        }
    }

    private void ExtractExercisesAndResources(Lesson lesson, string content)
    {
        // Simple extraction of exercises and resources from content
        var lines = content.Split('\n');
        bool inExercises = false;
        bool inResources = false;

        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            
            if (trimmedLine.Contains("Exercise", StringComparison.OrdinalIgnoreCase) || 
                trimmedLine.Contains("Practice", StringComparison.OrdinalIgnoreCase))
            {
                inExercises = true;
                inResources = false;
            }
            else if (trimmedLine.Contains("Resource", StringComparison.OrdinalIgnoreCase) || 
                     trimmedLine.Contains("Reference", StringComparison.OrdinalIgnoreCase) ||
                     trimmedLine.Contains("Further", StringComparison.OrdinalIgnoreCase))
            {
                inResources = true;
                inExercises = false;
            }
            
            if (inExercises && trimmedLine.StartsWith("-") || trimmedLine.StartsWith("•") || trimmedLine.StartsWith("*"))
            {
                lesson.Exercises.Add(trimmedLine.TrimStart('-', '•', '*').Trim());
            }
            else if (inResources && trimmedLine.StartsWith("-") || trimmedLine.StartsWith("•") || trimmedLine.StartsWith("*"))
            {
                lesson.Resources.Add(trimmedLine.TrimStart('-', '•', '*').Trim());
            }
        }
    }

    private async Task GenerateEnhancedExercisesAsync(Lesson lesson, Module module, TrainingRequest request, string model, int moduleNumber, int lessonNumber)
    {
        // Check if exercises were already well-extracted
        if (lesson.Exercises.Count >= 3 && lesson.Exercises.Any(e => e.Length > 100))
        {
            // Exercises seem adequate
            return;
        }
        
        var exercisePrompt = $@"Based on this lesson content, create 3-4 ELABORATE and MEANINGFUL exercises.

Module: {module.Title}
Lesson: {lesson.Title}
Topic: {request.Topic}
Skill Level: {request.SkillLevel}

Lesson Summary:
{GetLessonSummary(lesson.Content, 500)}

Learning Objectives:
{string.Join("\n", lesson.Objectives.Select(o => $"- {o}"))}

Create 3-4 detailed, hands-on exercises that:
1. Directly apply concepts from this specific lesson
2. Build on each other progressively
3. Include real-world context and applications
4. Provide clear, actionable steps
5. Offer meaningful learning outcomes

For EACH exercise, provide:
- A descriptive title that clearly indicates what will be practiced
- The specific skill or concept being reinforced
- Detailed step-by-step instructions (at least 5-7 steps)
- What the learner should observe or produce
- Common pitfalls to avoid
- How this applies to real-world {request.Topic} scenarios
- A complete or partial solution with explanations

Make exercises practical, engaging, and directly relevant to {request.Topic}.
Ensure each exercise is substantial (200+ words) and provides real value.
Write in {request.Language}.";
        
        await _rateLimitSemaphore.WaitAsync();
        
        try
        {
            var (exerciseContent, exerciseStats, exercisePromptDetails) = await _openRouterService.GenerateContentAsync(
                exercisePrompt,
                model,
                $"Enhanced Exercises for Module {moduleNumber}, Lesson {lessonNumber}",
                "Exercises",
                moduleNumber,
                lessonNumber
            );
            
            // Add statistics
            exerciseStats.Section = "Exercises";
            _apiCallsBag.Add(exerciseStats);
            _promptsBag.Add(exercisePromptDetails);
            
            // Parse and add enhanced exercises
            var enhancedExercises = ParseEnhancedExercises(exerciseContent);
            if (enhancedExercises.Count > 0)
            {
                lesson.Exercises.Clear(); // Replace simple exercises with enhanced ones
                lesson.Exercises.AddRange(enhancedExercises);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"    Could not enhance exercises: {ex.Message}");
        }
        finally
        {
            _rateLimitSemaphore.Release();
        }
    }

    private string GetLessonSummary(string content, int maxLength)
    {
        if (string.IsNullOrEmpty(content))
            return "";
            
        // Take first portion of content as summary
        var summary = content.Length > maxLength 
            ? content.Substring(0, maxLength) + "..."
            : content;
            
        return summary;
    }

    private List<string> ParseEnhancedExercises(string content)
    {
        var exercises = new List<string>();
        
        // Split by exercise markers
        var exerciseMarkers = new[] { "### Exercise", "## Exercise", "**Exercise", "Exercise " };
        var parts = content.Split(exerciseMarkers, StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var part in parts.Skip(1)) // Skip first part before any exercise marker
        {
            var exercise = part.Trim();
            if (exercise.Length > 100) // Only include substantial exercises
            {
                // Clean up the exercise text
                exercise = "Exercise " + exercise;
                exercises.Add(exercise);
            }
        }
        
        // If no exercises found with markers, try to extract from content
        if (exercises.Count == 0)
        {
            var lines = content.Split('\n');
            var currentExercise = new System.Text.StringBuilder();
            bool inExercise = false;
            
            foreach (var line in lines)
            {
                if (line.Contains("Exercise", StringComparison.OrdinalIgnoreCase) && 
                    (line.Contains("1") || line.Contains("2") || line.Contains("3")))
                {
                    if (currentExercise.Length > 100)
                    {
                        exercises.Add(currentExercise.ToString());
                    }
                    currentExercise.Clear();
                    currentExercise.AppendLine(line);
                    inExercise = true;
                }
                else if (inExercise)
                {
                    currentExercise.AppendLine(line);
                    
                    // Check if we've reached the next section
                    if (line.StartsWith("##") || line.StartsWith("**Resource") || 
                        line.StartsWith("**Additional") || line.StartsWith("**Key"))
                    {
                        if (currentExercise.Length > 100)
                        {
                            exercises.Add(currentExercise.ToString());
                        }
                        inExercise = false;
                        currentExercise.Clear();
                    }
                }
            }
            
            // Add last exercise if exists
            if (currentExercise.Length > 100)
            {
                exercises.Add(currentExercise.ToString());
            }
        }
        
        return exercises;
    }

    private void GenerateModelUsageSummary()
    {
        var modelGroups = _statistics.ApiCalls.GroupBy(c => c.Model);
        
        foreach (var modelGroup in modelGroups)
        {
            var usage = new ModelUsageStats
            {
                Model = modelGroup.Key,
                CallCount = modelGroup.Count(),
                TotalTokens = modelGroup.Sum(c => c.TotalTokens),
                PromptTokens = modelGroup.Sum(c => c.PromptTokens),
                CompletionTokens = modelGroup.Sum(c => c.CompletionTokens),
                TotalCost = modelGroup.Sum(c => c.Cost)
            };
            
            _statistics.ModelUsageSummary[modelGroup.Key] = usage;
        }
    }
}