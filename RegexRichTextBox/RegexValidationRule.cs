using System.Globalization;
using System.Text.RegularExpressions;

namespace System.Windows.Controls;

public sealed class RegexValidationRule : ValidationRule
{
    public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
    {
        string pattern = value as string ?? string.Empty;
        try
        {
            _ = new Regex(pattern);
            return ValidationResult.ValidResult;
        }
        catch (ArgumentException ex)
        {
            return new ValidationResult(false, ex.Message);
        }
    }
}
