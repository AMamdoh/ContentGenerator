using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Azure.AI.OpenAI;
using ContentCreator.Models;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace ContentCreator.Services;

public partial class LlmService
{
    private readonly OpenAISettings _settings;
    private readonly PromptTemplateService _promptService;
    private readonly ILogger<LlmService> _logger;
    private readonly OpenAIClient _client;

    [GeneratedRegex(@"\{[\s\S]*\}", RegexOptions.Compiled)]
    private static partial Regex JsonExtractorRegex();

    public LlmService(
        IOptions<OpenAISettings> settings,
        PromptTemplateService promptService,
        ILogger<LlmService> logger)
    {
        _settings = settings.Value;
        _promptService = promptService;
        _logger = logger;
        _client = new OpenAIClient(_settings.ApiKey);
    }

    public async Task<GenResponse> CallLlmAsync(GenRequest request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString();

        try
        {
            var prompt = _promptService.RenderPrompt(
                request.Persona,
                request.Audience,
                request.InputText,
                request.Context,
                request.Length
            );

            var chatClient = _client.GetChatClient(request.Model);
            var chatMessages = new List<ChatMessage>
            {
                new UserChatMessage(prompt)
            };

            var completionOptions = new ChatCompletionOptions
            {
                Temperature = 0.2f
            };

            var response = await chatClient.CompleteChatAsync(chatMessages, completionOptions, cancellationToken);
            
            stopwatch.Stop();

            var content = response.Value.Content[0].Text;
            var usage = response.Value.Usage;

            var jsonData = ExtractJson(content);

            var genResponse = JsonSerializer.Deserialize<GenResponse>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new GenResponse();

            genResponse.Tokens = new TokenUsage
            {
                Prompt = usage.InputTokenCount,
                Completion = usage.OutputTokenCount
            };
            genResponse.LatencyMs = (int)stopwatch.ElapsedMilliseconds;
            genResponse.CostEst = CalculateCost(request.Model, usage.InputTokenCount, usage.OutputTokenCount);
            genResponse.RequestId = requestId;

            return genResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling LLM for request {RequestId}", requestId);
            throw;
        }
    }

    private static string ExtractJson(string text)
    {
        try
        {
            return JsonDocument.Parse(text).RootElement.GetRawText();
        }
        catch
        {
            var match = JsonExtractorRegex().Match(text);
            if (!match.Success)
            {
                throw new InvalidOperationException("No valid JSON found in model output");
            }
            return match.Value;
        }
    }

    private double CalculateCost(string model, int promptTokens, int completionTokens)
    {
        if (!_settings.Pricing.TryGetValue(model, out var pricing))
        {
            pricing = new ModelPricing { InputPer1K = 0.00015, OutputPer1K = 0.0006 };
        }

        var cost = (promptTokens * pricing.InputPer1K + completionTokens * pricing.OutputPer1K) / 1000.0;
        return Math.Round(cost, 6);
    }
}