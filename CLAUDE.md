# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a .NET 9 console application project for generating AI-powered training materials. The application uses the OpenRouter.ai API to create comprehensive training paths and materials based on user-specified parameters.

## Core Requirements

The application accepts the following input parameters:
- **Learning Topic**: The subject matter for training materials
- **Skill Level**: The target audience skill level (beginner, intermediate, advanced)
- **Language**: The language for the training materials
- **Output Directory**: Where to save the generated markdown files

## Key Implementation Notes

### OpenRouter.ai Integration
- Use OpenRouter.ai API for content generation
- Select appropriate models based on the topic complexity
- Use Context7 MCP for accessing up-to-date OpenRouter.ai model documentation

### Output Format
- Generate content as markdown files
- Create a complete training path structure
- Include appropriate materials for the specified skill level

## Development Commands

### .NET 9 Commands
```bash
# Create new console project
dotnet new console -n TrainBasics -f net9.0

# Build the project
dotnet build

# Run the application
dotnet run -- --topic "C#" --level "beginner" --language "en" --output "./output"

# Run tests
dotnet test

# Publish for deployment
dotnet publish -c Release
```

## Architecture Considerations

### Project Structure
```
TrainBasics/
├── Program.cs              # Application entry point
├── Services/
│   ├── OpenRouterService.cs    # OpenRouter.ai API integration
│   ├── ContentGenerator.cs     # Training content generation logic
│   └── MarkdownWriter.cs       # Markdown file creation
├── Models/
│   ├── TrainingRequest.cs      # Input parameter models
│   └── TrainingContent.cs      # Generated content models
└── TrainBasics.csproj          # Project configuration
```

### Key Dependencies
- System.CommandLine for CLI parameter handling
- HttpClient for API calls to OpenRouter.ai
- Markdig or similar for markdown processing (optional)

### Configuration
Store OpenRouter.ai API credentials in:
- User secrets during development: `dotnet user-secrets`
- Environment variables for production: `OPENROUTER_API_KEY`

dotnet user-secrets --project TrainBasics/TrainBasics.csproj set "OPENROUTER_API_KEY" "xxx"