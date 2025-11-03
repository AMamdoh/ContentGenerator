using ContentCreator.Models;
using ContentCreator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContentCreator.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class ContentController : ControllerBase
{
    private readonly LlmService _llmService;
    private readonly ModerationService _moderationService;
    private readonly LoggingService _loggingService;
    private readonly ILogger<ContentController> _logger;

    public ContentController(
        LlmService llmService,
        ModerationService moderationService,
        LoggingService loggingService,
        ILogger<ContentController> logger)
    {
        _llmService = llmService;
        _moderationService = moderationService;
        _loggingService = loggingService;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<GenResponse>> Generate([FromBody] GenRequest request)
    {
        try
        {
            var cleanedInput = _moderationService.PreRedactPii(request.InputText);
            request.InputText = cleanedInput;

            var response = await _llmService.CallLlmAsync(request);

            response = _moderationService.PostModerate(response);

            _logger.LogInformation(
                "LLM Request: {Provider} {Model} | Latency: {LatencyMs}ms | Tokens: {@Tokens} | Cost: ${CostEst} | RequestId: {RequestId}",
                request.Provider,
                request.Model,
                response.LatencyMs,
                response.Tokens,
                response.CostEst,
                response.RequestId);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating content");
            return StatusCode(500, new { error = $"provider_error: {ex.Message}" });
        }
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}