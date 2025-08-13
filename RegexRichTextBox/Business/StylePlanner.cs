using System.Windows.Controls.Entities;
using System.Windows.Controls.Theming;

namespace System.Windows.Controls.Business;

public sealed class StylePlanner : IStylePlanner
{
    public IReadOnlyList<StyleSpan> Plan(
        string text,
        IReadOnlyList<RegexToken> tokens,
        IReadOnlyList<BracketSpan> brackets)
    {
        var styleSpans = new List<StyleSpan>(tokens.Count + brackets.Count);

        foreach (var token in tokens)
        {
            styleSpans.Add(new StyleSpan(
                Start: token.StartIndex,
                Length: token.Length,
                Layer: StyleLayer.Token,
                ForegroundKey: GetForegroundColorKey(token),
                Bold: IsBold(token)));
        }

        foreach (var bracket in brackets)
        {
            if (bracket.IsUnmatched)
            {
                styleSpans.Add(new StyleSpan(
                    Start: bracket.Start,
                    Length: bracket.Length,
                    Layer: StyleLayer.Bracket,
                    ForegroundKey: new StyleKey(RegexEditorThemeKeys.UnmatchedBracketForeground),
                    Bold: true,
                    BackgroundKey: new StyleKey(RegexEditorThemeKeys.UnmatchedBracketBackground)));
            }
            else
            {
                int levelIndex = ((bracket.Level % 6) + 6) % 6;

                styleSpans.Add(new StyleSpan(
                    Start: bracket.Start,
                    Length: bracket.Length,
                    Layer: StyleLayer.Bracket,
                    ForegroundKey: new StyleKey(Map(bracket.IsParen, levelIndex)),
                    Bold: true));
            }
        }

        return styleSpans;
    }

    private static StyleKey GetForegroundColorKey(RegexToken token)
    {
        return token.Kind switch
        {
            RegexTokenKind.Letter           => new StyleKey(RegexEditorThemeKeys.ForegroundLetter),
            RegexTokenKind.Digit            => new StyleKey(RegexEditorThemeKeys.ForegroundDigit),
            RegexTokenKind.Whitespace       => new StyleKey(RegexEditorThemeKeys.ForegroundWhitespace),
            RegexTokenKind.Escape           => new StyleKey(RegexEditorThemeKeys.ForegroundEscape),
            RegexTokenKind.Anchor           => new StyleKey(RegexEditorThemeKeys.ForegroundAnchor),
            RegexTokenKind.Alternation      => new StyleKey(RegexEditorThemeKeys.ForegroundAlternation),
            RegexTokenKind.Quantifier       => new StyleKey(RegexEditorThemeKeys.ForegroundQuantifier),
            RegexTokenKind.GroupOpen        => new StyleKey(RegexEditorThemeKeys.ForegroundGroupOpen),
            RegexTokenKind.GroupClose       => new StyleKey(RegexEditorThemeKeys.ForegroundGroupClose),
            RegexTokenKind.GroupSpecifier   => new StyleKey(RegexEditorThemeKeys.ForegroundGroupSpec),
            RegexTokenKind.CharClassOpen    => new StyleKey(RegexEditorThemeKeys.ForegroundClassOpen),
            RegexTokenKind.CharClassClose   => new StyleKey(RegexEditorThemeKeys.ForegroundClassClose),
            RegexTokenKind.CharClassNegate  => new StyleKey(RegexEditorThemeKeys.ForegroundClassNegate),
            RegexTokenKind.RangeDash        => new StyleKey(RegexEditorThemeKeys.ForegroundRangeDash),
            RegexTokenKind.Dot              => new StyleKey(RegexEditorThemeKeys.ForegroundDot),
            RegexTokenKind.Special          => new StyleKey(RegexEditorThemeKeys.ForegroundSpecial),
            RegexTokenKind.Error            => new StyleKey(RegexEditorThemeKeys.ForegroundSpecial),
            _                               => new StyleKey(RegexEditorThemeKeys.ForegroundSpecial),
        };
    }

    private static bool IsBold(RegexToken token)
    {
        return token.Kind
            is RegexTokenKind.Anchor
            or RegexTokenKind.Alternation
            or RegexTokenKind.GroupOpen
            or RegexTokenKind.GroupClose
            or RegexTokenKind.CharClassOpen
            or RegexTokenKind.CharClassClose
            or RegexTokenKind.Dot;
    }

    private static ComponentResourceKey Map(bool isParen, int level)
    {
        return (isParen, level) switch
        {
            (true, 0) => RegexEditorThemeKeys.ParenLevel0,
            (true, 1) => RegexEditorThemeKeys.ParenLevel1,
            (true, 2) => RegexEditorThemeKeys.ParenLevel2,
            (true, 3) => RegexEditorThemeKeys.ParenLevel3,
            (true, 4) => RegexEditorThemeKeys.ParenLevel4,
            (true, 5) => RegexEditorThemeKeys.ParenLevel5,
            (false, 0) => RegexEditorThemeKeys.ClassLevel0,
            (false, 1) => RegexEditorThemeKeys.ClassLevel1,
            (false, 2) => RegexEditorThemeKeys.ClassLevel2,
            (false, 3) => RegexEditorThemeKeys.ClassLevel3,
            (false, 4) => RegexEditorThemeKeys.ClassLevel4,
            (false, 5) => RegexEditorThemeKeys.ClassLevel5,
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Invalid bracket level")
        };
    }
}
