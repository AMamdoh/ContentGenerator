namespace ContentCreator.Models;

public class OpenAISettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = "gpt-4o-nano";
    public Dictionary<string, ModelPricing> Pricing { get; set; } = new();
}

public class ModelPricing
{
    public double InputPer1K { get; set; }
    public double OutputPer1K { get; set; }
}