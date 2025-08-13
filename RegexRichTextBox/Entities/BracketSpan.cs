namespace System.Windows.Controls.Entities;

public sealed record BracketSpan(int Start, int Length, int Level, bool IsUnmatched, bool IsParen);
