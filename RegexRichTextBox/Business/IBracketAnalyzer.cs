using System.Windows.Controls.Entities;

namespace System.Windows.Controls.Business;

public interface IBracketAnalyzer
{
    IReadOnlyList<BracketSpan> Analyze(IReadOnlyList<RegexToken> tokens);
}
