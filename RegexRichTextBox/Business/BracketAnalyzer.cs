using System.Windows.Controls.Entities;

namespace System.Windows.Controls.Business;

public sealed class BracketAnalyzer : IBracketAnalyzer
{
    public IReadOnlyList<BracketSpan> Analyze(IReadOnlyList<RegexToken> tokens)
    {
        var result = new List<BracketSpan>();
        if (tokens.Count == 0) return result;

        var parenStack = new Stack<(int Start, int Level)>();
        var classStack = new Stack<(int Start, int Level)>();

        int parenLevel = 0;
        int classLevel = 0;

        foreach (var token in tokens)
        {
            switch (token.Kind)
            {
                case RegexTokenKind.GroupOpen:
                    parenStack.Push((token.StartIndex, parenLevel));
                    parenLevel++;
                    break;

                case RegexTokenKind.GroupClose:
                    if (parenStack.Count > 0)
                    {
                        var (start, level) = parenStack.Pop();
                        parenLevel = Math.Max(0, level);
                        result.Add(new BracketSpan(start, 1, level, IsUnmatched: false, IsParen: true));
                        result.Add(new BracketSpan(token.StartIndex, 1, level, IsUnmatched: false, IsParen: true));
                    }
                    else
                    {
                        result.Add(new BracketSpan(token.StartIndex, 1, Level: 0, IsUnmatched: true, IsParen: true));
                    }
                    break;

                case RegexTokenKind.CharClassOpen:
                    classStack.Push((token.StartIndex, classLevel));
                    classLevel++;
                    break;

                case RegexTokenKind.CharClassClose:
                    if (classStack.Count > 0)
                    {
                        var (start, level) = classStack.Pop();
                        classLevel = Math.Max(0, level);
                        result.Add(new BracketSpan(start, 1, level, IsUnmatched: false, IsParen: false));
                        result.Add(new BracketSpan(token.StartIndex, 1, level, IsUnmatched: false, IsParen: false));
                    }
                    else
                    {
                        result.Add(new BracketSpan(token.StartIndex, 1, Level: 0, IsUnmatched: true, IsParen: false));
                    }
                    break;

                default:
                    break;
            }
        }

        // Unmatched openers
        while (parenStack.Count > 0)
        {
            var (start, _) = parenStack.Pop();
            result.Add(new BracketSpan(start, 1, Level: 0, IsUnmatched: true, IsParen: true));
        }

        while (classStack.Count > 0)
        {
            var (start, _) = classStack.Pop();
            result.Add(new BracketSpan(start, 1, Level: 0, IsUnmatched: true, IsParen: false));
        }

        return result;
    }
}
