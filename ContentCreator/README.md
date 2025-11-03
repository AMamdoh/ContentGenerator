# PersonaOps - Content Generation Microservice (.NET 8)

A production-ready content generation microservice that uses persona-controlled prompts to create structured JSON outputs with safety, observability, and evaluation capabilities.

## Features

- ✅ ASP.NET Core Web API with OpenAPI/Swagger
- ✅ Multiple personas (witty_marketer, serious_academic, friendly_support, genz)
- ✅ OpenAI integration with Azure.AI.OpenAI SDK
- ✅ PII redaction (emails, phones, API keys)
- ✅ Request logging with metrics (latency, tokens, cost)
- ✅ Structured JSON validation
- ✅ CLI tool using System.CommandLine

## Prerequisites

- .NET 8 SDK
- OpenAI API Key

## Setup

1. **Restore packages:**
```sh
dotnet restore
```

2. **Set your OpenAI API key:**
   
   **Option 1 - Environment Variable:**
```sh
export OPENAI_API_KEY="your-api-key"
```

   **Option 2 - appsettings.json:**
   Edit `appsettings.json` and set:

3. **Run the API:**
```sh
dotnet run
```

## Usage

- **API Documentation:** Browse to `http://localhost:<port>/swagger` to view and interact with the API endpoints.
- **CLI Tool:** Use the integrated CLI tool for local testing and development.
Output saved to `outputs/<uuid>.json`

## Project Structure

## Development

1. **Code format and analysis:**
```sh
dotnet tool restore
dotnet format
dotnet sonarscanner begin /k:"your-project-key" /d:sonar.login="your-token"
dotnet build
dotnet sonarscanner end /d:sonar.login="your-token"
```

2. **Unit tests:**
```sh
dotnet test
```

3. **CI/CD Pipeline:**
- Push your code changes to trigger the Azure DevOps pipeline for build and deployment.

### Troubleshooting

- For common issues and solutions, check the [troubleshooting guide](TRoubleshooting.md).
- For further assistance, contact the development team.

### Contribution

- To contribute, fork the repository, make your changes, and submit a pull request.
- Ensure your code changes include appropriate tests and documentation updates.

## Available Personas

- `witty_marketer` - Playful, clever, light humor
- `serious_academic` - Rigorous, formal, evidence-based
- `friendly_support` - Warm, empathetic, helpful
- `genz` - Relatable, authentic, casual

## Monitoring

Logs are written to `logs/runs.jsonl` with:
- Provider & model used
- Latency (ms)
- Token usage
- Cost estimate
- Request ID

## License

MIT