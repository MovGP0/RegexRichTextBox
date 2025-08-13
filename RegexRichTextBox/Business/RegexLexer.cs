using System.Windows.Controls.Entities;

namespace System.Windows.Controls.Business;

public sealed class RegexLexer: IRegexLexer
{
    public IReadOnlyList<RegexToken> Tokenize(string input)
    {
        var tokens = new List<RegexToken>(input?.Length ?? 0);
        if (string.IsNullOrEmpty(input))
            return tokens;

        bool inCharClass = false;
        int i = 0;

        while (i < input.Length)
        {
            char c = input[i];

            // Escapes
            if (c == '\\')
            {
                int start = i++;
                if (i < input.Length)
                {
                    // Consume escape sequence heuristically
                    char next = input[i++];
                    // Hex and Unicode escapes: \xFF, \x{...}, \uFFFF
                    if (next == 'x')
                    {
                        if (i < input.Length && input[i] == '{')
                        {
                            // \x{...}
                            int braceStart = i;
                            i++; // skip {
                            while (i < input.Length && input[i] != '}') i++;
                            if (i < input.Length) i++; // consume }
                            tokens.Add(new RegexToken(RegexTokenKind.Escape, start, i - start));
                        }
                        else
                        {
                            // \xHH
                            int take = Math.Min(2, input.Length - i);
                            i += take;
                            tokens.Add(new RegexToken(RegexTokenKind.Escape, start, i - start));
                        }
                    }
                    else if (next == 'u')
                    {
                        // \uHHHH
                        int take = Math.Min(4, input.Length - i);
                        i += take;
                        tokens.Add(new RegexToken(RegexTokenKind.Escape, start, i - start));
                    }
                    else
                    {
                        tokens.Add(new RegexToken(RegexTokenKind.Escape, start, i - start));
                    }
                }
                else
                {
                    // trailing backslash -> error-ish but highlight as escape
                    tokens.Add(new RegexToken(RegexTokenKind.Escape, start, 1));
                }
                continue;
            }

            // Character class handling
            if (c == '[' && !inCharClass)
            {
                int start = i++;
                inCharClass = true;
                tokens.Add(new RegexToken(RegexTokenKind.CharClassOpen, start, 1));
                continue;
            }
            if (c == ']' && inCharClass)
            {
                int start = i++;
                inCharClass = false;
                tokens.Add(new RegexToken(RegexTokenKind.CharClassClose, start, 1));
                continue;
            }
            if (inCharClass)
            {
                if (c == '^' && (tokens.Count > 0 && tokens[^1].Kind == RegexTokenKind.CharClassOpen))
                {
                    tokens.Add(new RegexToken(RegexTokenKind.CharClassNegate, i, 1));
                    i++;
                    continue;
                }
                if (c == '-')
                {
                    tokens.Add(new RegexToken(RegexTokenKind.RangeDash, i, 1));
                    i++;
                    continue;
                }
                // Everything else inside []: letters, digits, dot etc. Treat simply.
                ClassifySimple(tokens, c, i);
                i++;
                continue;
            }

            // Outside of []
            switch (c)
            {
                case '^':
                case '$':
                    tokens.Add(new RegexToken(RegexTokenKind.Anchor, i, 1));
                    i++;
                    break;

                case '.':
                    tokens.Add(new RegexToken(RegexTokenKind.Dot, i, 1));
                    i++;
                    break;

                case '|':
                    tokens.Add(new RegexToken(RegexTokenKind.Alternation, i, 1));
                    i++;
                    break;

                case '(':
                {
                    int start = i++;
                    tokens.Add(new RegexToken(RegexTokenKind.GroupOpen, start, 1));
                    if (i < input.Length && input[i] == '?')
                    {
                        int specStart = i++;
                        // Consume group specifier like (?: ... ), (?<name> ...), (?'name' ...), (?= ...), (?! ...), (?<= ...), (?<! ...), (?i: ...), etc.
                        while (i < input.Length && input[i] != ':' && input[i] != ')' && input[i] != '<' && input[i] != '\'')
                        {
                            // flags like i m s n x, or lookahead markers = !
                            i++;
                        }
                        // Handle (?<name> or (?'name'
                        if (i < input.Length && (input[i] == '<' || input[i] == '\''))
                        {
                            char quote = input[i];
                            i++;
                            while (i < input.Length && input[i] != (quote == '<' ? '>' : '\''))
                                i++;
                            if (i < input.Length) i++; // consume closing
                        }
                        if (i < input.Length && input[i] == ':') i++; // consume colon for (?: or (?flags:
                        tokens.Add(new RegexToken(RegexTokenKind.GroupSpecifier, specStart, i - specStart));
                    }
                    break;
                }

                case ')':
                    tokens.Add(new RegexToken(RegexTokenKind.GroupClose, i, 1));
                    i++;
                    break;

                case '*':
                case '+':
                case '?':
                    tokens.Add(new RegexToken(RegexTokenKind.Quantifier, i, 1));
                    i++;
                    break;

                case '{':
                {
                    int start = i++;
                    // naive consume {m,n}? with optional ? after
                    while (i < input.Length && input[i] != '}') i++;
                    if (i < input.Length) i++; // consume }
                    if (i < input.Length && input[i] == '?') i++; // reluctant
                    tokens.Add(new RegexToken(RegexTokenKind.Quantifier, start, i - start));
                    break;
                }

                default:
                    ClassifySimple(tokens, c, i);
                    i++;
                    break;
            }
        }

        return tokens;

        static void ClassifySimple(List<RegexToken> list, char c, int index)
        {
            if (char.IsLetter(c))
            {
                list.Add(new RegexToken(RegexTokenKind.Letter, index, 1));
            }
            else if (char.IsDigit(c))
            {
                list.Add(new RegexToken(RegexTokenKind.Digit, index, 1));
            }
            else if (char.IsWhiteSpace(c))
            {
                list.Add(new RegexToken(RegexTokenKind.Whitespace, index, 1));
            }
            else
            {
                list.Add(new RegexToken(RegexTokenKind.Special, index, 1));
            }
        }
    }
}
