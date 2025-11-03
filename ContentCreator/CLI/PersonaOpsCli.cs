using System.CommandLine;
using System.Net.Http.Json;
using System.Text.Json;
using ContentCreator.Models;

namespace ContentCreator.CLI;

public class PersonaOpsCli
{
    public static async Task<int> Main(string[] args)
    {
        var inputOption = new Option<FileInfo>(
            name: "--input",
            description: "Input markdown file path")
        { IsRequired = true };

        var personaOption = new Option<string>(
            name: "--persona",
            getDefaultValue: () => "witty_marketer",
            description: "Persona to use (witty_marketer, serious_academic, friendly_support, genz)");

        var providerOption = new Option<string>(
            name: "--provider",
            getDefaultValue: () => "openai",
            description: "LLM provider");

        var modelOption = new Option<string>(
            name: "--model",
            getDefaultValue: () => "gpt-4o-mini",
            description: "Model name");

        var apiUrlOption = new Option<string>(
            name: "--api-url",
            getDefaultValue: () => "http://localhost:5000",
            description: "API base URL");

        var rootCommand = new RootCommand("PersonaOps CLI - Content Generation Tool");
        var generateCommand = new Command("generate", "Generate content using a persona")
        {
            inputOption,
            personaOption,
            providerOption,
            modelOption,
            apiUrlOption
        };

        generateCommand.SetHandler(async (input, persona, provider, model, apiUrl) =>
        {
            await GenerateAsync(input, persona, provider, model, apiUrl);
        }, inputOption, personaOption, providerOption, modelOption, apiUrlOption);

        rootCommand.AddCommand(generateCommand);

        return await rootCommand.InvokeAsync(args);
    }

    private static async Task GenerateAsync(FileInfo input, string persona, string provider, string model, string apiUrl)
    {
        try
        {
            if (!input.Exists)
            {
                Console.WriteLine($"Error: Input file '{input.FullName}' not found.");
                return;
            }

            var inputText = await File.ReadAllTextAsync(input.FullName);

            var request = new GenRequest
            {
                InputText = inputText,
                Persona = persona,
                Audience = "devs",
                Provider = provider,
                Model = model
            };

            using var httpClient = new HttpClient { BaseAddress = new Uri(apiUrl) };
            httpClient.Timeout = TimeSpan.FromSeconds(60);

            Console.WriteLine($"Generating content with persona '{persona}'...");

            var response = await httpClient.PostAsJsonAsync("/api/generate", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GenResponse>();

            if (result == null)
            {
                Console.WriteLine("Error: No response received.");
                return;
            }

            // Save output
            Directory.CreateDirectory("outputs");
            var outputPath = Path.Combine("outputs", $"{Guid.NewGuid()}.json");
            var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(outputPath, json);

            Console.WriteLine($"\n Saved → {outputPath}");
            Console.WriteLine($"\nTitle: {result.Title}");
            Console.WriteLine($"Latency: {result.LatencyMs}ms");
            Console.WriteLine($"Tokens: {result.Tokens.Prompt} in, {result.Tokens.Completion} out");
            Console.WriteLine($"Cost: ${result.CostEst:F6}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}