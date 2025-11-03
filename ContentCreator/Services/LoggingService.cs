using ContentCreator.Models;
using Serilog;

namespace ContentCreator.Services;

public class LoggingService
{
    private readonly Serilog.ILogger _logger;

    public LoggingService()
    {
        _logger = Log.ForContext<LoggingService>();
    }

    public Task LogRequestAsync(GenRequest request, GenResponse response)
    {
        _logger.Information(
            "LLM Request: {Provider} {Model} | Latency: {LatencyMs}ms | Tokens: {@Tokens} | Cost: ${CostEst} | RequestId: {RequestId}",
            request.Provider,
            request.Model,
            response.LatencyMs,
            response.Tokens,
            response.CostEst,
            response.RequestId);

        return Task.CompletedTask;
    }
}