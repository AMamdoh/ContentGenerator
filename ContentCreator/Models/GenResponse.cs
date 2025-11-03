namespace ContentCreator.Models;

public class GenResponse
{
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Style { get; set; } = string.Empty;
    public List<string> Citations { get; set; } = new();
    public List<string> ModerationFlags { get; set; } = new();
    public TokenUsage Tokens { get; set; } = new();
    public int LatencyMs { get; set; }
    public double CostEst { get; set; }
    public string RequestId { get; set; } = string.Empty;
}

public class TokenUsage
{
    public int Prompt { get; set; }
    public int Completion { get; set; }
}