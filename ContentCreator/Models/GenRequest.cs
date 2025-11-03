using System.ComponentModel.DataAnnotations;

namespace ContentCreator.Models;

public class GenRequest
{
    [Required]
    public string InputText { get; set; } = string.Empty;

    [Required]
    public string Persona { get; set; } = "witty_marketer";

    [Required]
    public string Audience { get; set; } = "devs";

    public int Length { get; set; } = 120;

    public string Provider { get; set; } = "openai";

    public string Model { get; set; } = "gpt-4o-nano";

    public List<string> Context { get; set; } = new();
}