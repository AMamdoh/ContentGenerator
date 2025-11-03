using System.Text.RegularExpressions;
using ContentCreator.Models;

namespace ContentCreator.Services;

public partial class ModerationService
{
    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"\b\+?\d[\d\s().-]{7,}\b", RegexOptions.Compiled)]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"sk-[A-Za-z0-9]{20,}", RegexOptions.Compiled)]
    private static partial Regex ApiKeyRegex();

    public string PreRedactPii(string text)
    {
        var redacted = EmailRegex().Replace(text, "***");
        redacted = PhoneRegex().Replace(redacted, "***");
        redacted = ApiKeyRegex().Replace(redacted, "***");
        return redacted;
    }

    public GenResponse PostModerate(GenResponse response)
    {
        bool isToxic = false;
        
        if (isToxic)
        {
            response.ModerationFlags.Add("toxic_content");
            response.Citations.Add("abstain: moderation");
            response.Body = string.Empty;
        }

        return response;
    }
}