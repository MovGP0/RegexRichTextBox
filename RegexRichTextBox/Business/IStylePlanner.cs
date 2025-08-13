using System.Windows.Controls.Entities;

namespace System.Windows.Controls.Business;

public interface IStylePlanner
{
    IReadOnlyList<StyleSpan> Plan(string text, IReadOnlyList<RegexToken> tokens, IReadOnlyList<BracketSpan> brackets);
}