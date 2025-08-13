namespace System.Windows.Controls.Entities;

/// <summary>
/// Specifies the classification of a token in a regular expression pattern.
/// </summary>
public enum RegexTokenKind
{
    /// <summary>
    /// An alphabetic character such as <c>a</c>, <c>B</c>, or <c>z</c>.
    /// </summary>
    Letter,

    /// <summary>
    /// A numeric digit from <c>0</c> to <c>9</c>.
    /// </summary>
    Digit,

    /// <summary>
    /// A whitespace character such as a space (<c>' '</c>), tab (<c>\t</c>), or newline (<c>\n</c>).
    /// </summary>
    Whitespace,

    /// <summary>
    /// An escape sequence representing a special character or category,
    /// such as <c>\d</c>, <c>\w</c>, <c>\s</c>, <c>\b</c>, <c>\n</c>, <c>\t</c>, <c>\xFF</c>, or <c>\uFFFF</c>.
    /// </summary>
    Escape,

    /// <summary>
    /// An anchor that matches a position in the input, such as the start (<c>^</c>) or end (<c>$</c>) of a line or string.
    /// </summary>
    Anchor,

    /// <summary>
    /// An alternation operator (<c>|</c>) that matches one of several possible subpatterns.
    /// </summary>
    Alternation,

    /// <summary>
    /// A quantifier that specifies the number of times a token or group should repeat,
    /// such as <c>*</c> (zero or more), <c>+</c> (one or more), <c>?</c> (zero or one),
    /// or <c>{m,n}</c> (between <c>m</c> and <c>n</c> times).
    /// </summary>
    Quantifier,

    /// <summary>
    /// The opening parenthesis (<c>(</c>) that begins a capturing or non-capturing group.
    /// </summary>
    GroupOpen,

    /// <summary>
    /// The closing parenthesis (<c>)</c>) that ends a capturing or non-capturing group.
    /// </summary>
    GroupClose,

    /// <summary>
    /// A group specifier that appears in the <c>(?...)</c> prefix, such as <c>?:</c> (non-capturing),
    /// <c>&lt;name&gt;</c> or <c>'name'</c> (named capture), or lookahead/lookbehind assertions.
    /// </summary>
    GroupSpecifier,

    /// <summary>
    /// The opening square bracket (<c>[</c>) that begins a character class.
    /// </summary>
    CharClassOpen,

    /// <summary>
    /// The closing square bracket (<c>]</c>) that ends a character class.
    /// </summary>
    CharClassClose,

    /// <summary>
    /// The caret (<c>^</c>) when used at the start of a character class to indicate negation.
    /// </summary>
    CharClassNegate,

    /// <summary>
    /// A dash (<c>-</c>) used to specify a character range within a character class.
    /// </summary>
    RangeDash,

    /// <summary>
    /// A dot (<c>.</c>) that matches any single character except newline, unless in single-line mode.
    /// </summary>
    Dot,

    /// <summary>
    /// Any other punctuation that has special meaning in regular expressions.
    /// </summary>
    Special,

    /// <summary>
    /// A token that represents an unbalanced or syntactically invalid sequence in the pattern.
    /// </summary>
    Error
}
