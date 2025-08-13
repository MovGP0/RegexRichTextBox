using System.Text.RegularExpressions;

namespace System.Windows.Controls.Business;

public sealed partial class RegexValidator : IRegexValidator
{
    public Entities.ValidationResult Validate(string pattern)
    {
        pattern ??= string.Empty;

        try
        {
            _ = new Regex(pattern);
            return new Entities.ValidationResult(true, null, null);
        }
        catch (ArgumentException ex)
        {
            int? index = TryExtractErrorIndex(ex.Message);
            return new Entities.ValidationResult(false, ex.Message, index);
        }
    }

    /// <summary>
    /// handles messages like:
    /// <c>parsing "&hellip;" - Quantifier {x,y} following nothing. near index 5</c>
    /// or <c>&hellip; at position 12</c>
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private static int? TryExtractErrorIndex(string message)
    {
        var nearIndexMatch = NearIndexRegex().Match(message);
        if (nearIndexMatch.Success && int.TryParse(nearIndexMatch.Groups["n"].Value, out int nearIndex))
        {
            return nearIndex;
        }

        var atPositionMatch = AtPositionRegex().Match(message);
        if (atPositionMatch.Success && int.TryParse(atPositionMatch.Groups["n"].Value, out int atPosition))
        {
            return atPosition;
        }

        return null;
    }

    [GeneratedRegex(@"at position\s+(?<n>\d+)", RegexOptions.IgnoreCase, "de-AT")]
    private static partial Regex AtPositionRegex();

    [GeneratedRegex(@"near index\s+(?<n>\d+)", RegexOptions.IgnoreCase, "de-AT")]
    private static partial Regex NearIndexRegex();
}
