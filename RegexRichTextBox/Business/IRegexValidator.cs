namespace System.Windows.Controls.Business;

public interface IRegexValidator
{
    Entities.ValidationResult Validate(string pattern);
}
