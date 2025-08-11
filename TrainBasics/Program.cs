using System.CommandLine;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrainBasics.Models;
using TrainBasics.Services;

var rootCommand = new RootCommand("TrainBasics - AI-Powered Training Material Generator");

var topicOption = new Option<string>(
    aliases: new[] { "--topic", "-t" },
    description: "The learning topic to generate training materials for")
{
    IsRequired = true
};

var levelOption = new Option<string>(
    aliases: new[] { "--level", "-l" },
    description: "The skill level (beginner, intermediate, advanced)")
{
    IsRequired = true
};

var languageOption = new Option<string>(
    aliases: new[] { "--language", "-lang" },
    getDefaultValue: () => "English",
    description: "The language for the training materials");

var outputOption = new Option<string>(
    aliases: new[] { "--output", "-o" },
    getDefaultValue: () => "./output",
    description: "The output directory for generated materials");

var parallelOption = new Option<bool>(
    aliases: new[] { "--parallel", "-p" },
    getDefaultValue: () => true,
    description: "Use parallel generation for faster processing (default: true)");

var lessonsOption = new Option<int>(
    aliases: new[] { "--lessons", "-n" },
    getDefaultValue: () => 3,
    description: "Number of lessons to generate (default: 3)");

rootCommand.AddOption(topicOption);
rootCommand.AddOption(levelOption);
rootCommand.AddOption(languageOption);
rootCommand.AddOption(outputOption);
rootCommand.AddOption(parallelOption);
rootCommand.AddOption(lessonsOption);

rootCommand.SetHandler(async (topic, level, language, output, useParallel, numberOfLessons) =>
{
    try
    {
        Console.WriteLine("🚀 TrainBasics - AI Training Material Generator");
        Console.WriteLine("================================================");
        Console.WriteLine();

        var request = new TrainingRequest
        {
            Topic = topic,
            SkillLevel = level,
            Language = language,
            OutputDirectory = output,
            NumberOfLessons = numberOfLessons
        };

        if (!request.IsValid())
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Invalid parameters. Please check:");
            Console.WriteLine("   - Skill level must be: beginner, intermediate, or advanced");
            Console.WriteLine("   - All parameters must be provided");
            Console.ResetColor();
            Environment.Exit(1);
        }

        // Configure services
        var services = ConfigureServices(useParallel);
        var serviceProvider = services.BuildServiceProvider();

        // Get services
        var contentGenerator = serviceProvider.GetRequiredService<IContentGeneratorService>();
        var markdownWriter = serviceProvider.GetRequiredService<IMarkdownWriterService>();
        var modelSelection = serviceProvider.GetRequiredService<IModelSelectionService>();

        Console.WriteLine($"📝 Generating training materials for: {topic}");
        Console.WriteLine($"   Level: {level}");
        Console.WriteLine($"   Language: {language}");
        Console.WriteLine($"   Output: {Path.GetFullPath(output)}");
        Console.WriteLine($"   Lessons: {numberOfLessons}");
        Console.WriteLine($"   Mode: {(useParallel ? "Parallel (Fast)" : "Sequential")}");
        Console.WriteLine();

        Console.WriteLine("⏳ Generating content (this may take a few minutes)...");
        
        // Start timing the generation
        var startTime = DateTime.UtcNow;
        
        // Generate training content with statistics and prompt storage
        var (trainingContent, statistics, promptStorage) = await contentGenerator.GenerateTrainingContentAsync(request);
        
        // Calculate total generation time
        var endTime = DateTime.UtcNow;
        statistics.TotalTimeTaken = endTime - startTime;
        
        Console.WriteLine($"✅ Generated {trainingContent.Modules.Count} modules");
        Console.WriteLine();

        // Write to markdown files with statistics and prompts
        Console.WriteLine("📄 Writing markdown files...");
        await markdownWriter.WriteTrainingContentAsync(trainingContent, output, statistics, promptStorage);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine("🎉 Success! Training materials have been generated.");
        Console.WriteLine($"📂 Location: {Path.GetFullPath(output)}");
        Console.WriteLine($"📚 Total Modules: {trainingContent.Modules.Count}");
        Console.WriteLine($"📖 Total Lessons: {trainingContent.Modules.Sum(m => m.Lessons.Count)}");
        Console.WriteLine($"⏱️  Estimated Time: {trainingContent.Modules.Sum(m => m.EstimatedHours)} hours");
        Console.ResetColor();
        
        Console.WriteLine();
        Console.WriteLine("Open README.md in the output directory to get started!");
    }
    catch (InvalidOperationException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ Configuration Error: {ex.Message}");
        
        if (ex.Message.Contains("API key"))
        {
            Console.WriteLine();
            Console.WriteLine("To set your OpenRouter API key:");
            Console.WriteLine("1. Using environment variable:");
            Console.WriteLine("   export OPENROUTER_API_KEY='your-api-key'");
            Console.WriteLine();
            Console.WriteLine("2. Using user secrets (for development):");
            Console.WriteLine("   dotnet user-secrets set \"OpenRouter:ApiKey\" \"your-api-key\"");
        }
        Console.ResetColor();
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ Error: {ex.Message}");
        Console.ResetColor();
        Environment.Exit(1);
    }
},
topicOption, levelOption, languageOption, outputOption, parallelOption, lessonsOption);

// Configure dependency injection
static IServiceCollection ConfigureServices(bool useParallel = true)
{
    var services = new ServiceCollection();

    // Build configuration
    var configuration = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: true)
        .AddUserSecrets<Program>(optional: true)
        .AddEnvironmentVariables()
        .Build();

    // Map environment variable to configuration
    if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENROUTER_API_KEY")))
    {
        configuration["OpenRouter:ApiKey"] = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
    }

    services.AddSingleton<IConfiguration>(configuration);

    // Add HTTP clients
    services.AddHttpClient<IOpenRouterService, OpenRouterService>(client =>
    {
        client.Timeout = TimeSpan.FromMinutes(5);
    });
    
    services.AddHttpClient<IModelSelectionService, ModelSelectionService>(client =>
    {
        client.Timeout = TimeSpan.FromMinutes(2);
    });

    // Register services
    services.AddTransient<IModelSelectionService, ModelSelectionService>();
    
    // Choose content generator based on parallel option
    if (useParallel)
    {
        services.AddTransient<IContentGeneratorService, ParallelContentGeneratorService>();
    }
    else
    {
        services.AddTransient<IContentGeneratorService, ContentGeneratorService>();
    }
    
    services.AddTransient<IMarkdownWriterService, MarkdownWriterService>();

    return services;
}

// Run the command
return await rootCommand.InvokeAsync(args);
