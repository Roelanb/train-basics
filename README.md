# TrainBasics - AI-Powered Training Material Generator

TrainBasics is a .NET 9 console application that generates comprehensive training materials using AI. It leverages the OpenRouter.ai API to create structured, skill-level appropriate learning paths for any topic.

## Features

- 🤖 AI-powered content generation using OpenRouter.ai
- 📚 Generates complete training curriculum with modules and lessons
- 🎯 Skill-level appropriate content (beginner, intermediate, advanced)
- 🌍 Multi-language support
- 📝 Markdown output format for easy reading and sharing
- 🏗️ Structured learning paths with exercises and resources

## Prerequisites

- .NET 9 SDK or later
- OpenRouter.ai API key (get one at [openrouter.ai](https://openrouter.ai))

## Installation

1. Clone the repository:
```bash
git clone https://github.com/trainai/train-basics.git
cd train-basics/TrainBasics
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

## Configuration

### Set your OpenRouter API key:

**Option 1: Environment Variable (Recommended for production)**
```bash
export OPENROUTER_API_KEY='your-api-key-here'
```

**Option 2: User Secrets (Recommended for development)**
```bash
dotnet user-secrets set "OpenRouter:ApiKey" "your-api-key-here"
```

## Usage

### Basic usage:
```bash
dotnet run -- --topic "Python Programming" --level beginner
```

### Full command with all options:
```bash
dotnet run -- \
  --topic "Machine Learning" \
  --level intermediate \
  --language "English" \
  --output "./ml-training"
```

### Command-line Options

| Option | Alias | Description | Required | Default |
|--------|-------|-------------|----------|---------|
| `--topic` | `-t` | The learning topic to generate materials for | Yes | - |
| `--level` | `-l` | Skill level (beginner, intermediate, advanced) | Yes | - |
| `--language` | `-lang` | Language for the training materials | No | English |
| `--output` | `-o` | Output directory for generated materials | No | ./output |

## Examples

### Generate beginner Python training:
```bash
dotnet run -- -t "Python Programming" -l beginner
```

### Generate advanced Kubernetes training in Spanish:
```bash
dotnet run -- -t "Kubernetes" -l advanced -lang "Spanish" -o "./k8s-training"
```

### Generate intermediate React.js training:
```bash
dotnet run -- --topic "React.js" --level intermediate --output "./react-course"
```

## Output Structure

The generated training materials are organized as follows:

```
output/
├── README.md           # Main curriculum overview
├── SUMMARY.md         # Training summary and statistics
└── modules/
    ├── 01-module-name/
    │   ├── README.md  # Module overview
    │   ├── lesson-01.md
    │   ├── lesson-02.md
    │   └── ...
    ├── 02-module-name/
    │   └── ...
    └── ...
```

## Features in Detail

### Intelligent Model Selection
The application automatically selects the most appropriate AI model based on your topic:
- Complex technical topics use more powerful models
- Programming topics use models optimized for code
- General topics use efficient, cost-effective models

### Comprehensive Content Generation
Each lesson includes:
- Learning objectives
- Detailed explanations
- Practical examples
- Hands-on exercises
- Additional resources
- Key takeaways

### Progress Tracking
Generated materials include:
- Progress checklists
- Estimated completion times
- Module dependencies
- Clear learning paths

## Development

### Project Structure
```
TrainBasics/
├── Models/             # Data models
├── Services/           # Business logic
├── Configuration/      # Config handling
├── Program.cs          # Entry point
└── TrainBasics.csproj  # Project file
```

### Building from Source
```bash
dotnet build -c Release
```

### Running Tests
```bash
dotnet test
```

### Publishing
```bash
dotnet publish -c Release -o ./publish
```

## Troubleshooting

### API Key Not Found
If you see an error about missing API key:
1. Ensure you've set the OPENROUTER_API_KEY environment variable
2. Or configured it using user secrets
3. Check that the key is valid at openrouter.ai

### Rate Limiting
The application includes delays between API calls to avoid rate limiting. If you encounter rate limit errors:
- Wait a few minutes before retrying
- Consider using a higher-tier API plan

### Invalid Skill Level
Skill level must be one of: beginner, intermediate, or advanced (case-insensitive)

## License

MIT License - See LICENSE file for details

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Support

For issues and questions, please open an issue on GitHub.