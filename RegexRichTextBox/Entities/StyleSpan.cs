namespace System.Windows.Controls.Entities;

public readonly record struct StyleSpan(
    int Start,
    int Length,
    StyleLayer Layer,
    StyleKey ForegroundKey,
    bool Bold = false,
    StyleKey? BackgroundKey = null);