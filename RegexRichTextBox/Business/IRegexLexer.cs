using System.Windows.Controls.Entities;

namespace System.Windows.Controls.Business;

public interface IRegexLexer
{
    IReadOnlyList<RegexToken> Tokenize(string input);
}
