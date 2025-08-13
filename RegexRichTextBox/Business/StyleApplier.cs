using System.Windows.Controls.Entities;
using System.Windows.Documents;
using System.Windows.Media;

namespace System.Windows.Controls.Business;

public sealed class StyleApplier : IStyleApplier
{
    private RichTextBox RichTextBox { get; }
    private IThemeProvider ThemeProvider { get; }

    public StyleApplier(RichTextBox richTextBox, IThemeProvider themeProvider)
    {
        RichTextBox = richTextBox ?? throw new ArgumentNullException(nameof(richTextBox));
        ThemeProvider = themeProvider ?? throw new ArgumentNullException(nameof(themeProvider));
    }

    public void ResetBaseLayer()
    {
        var full = new TextRange(RichTextBox.Document.ContentStart, RichTextBox.Document.ContentEnd);
        full.ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.Black);
        full.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
        full.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Transparent);
    }

    public void Apply(IEnumerable<StyleSpan> spans)
    {
        if (spans == null) return;

        // Ensure deterministic order: Base -> Token -> Bracket
        foreach (var span in spans.OrderBy(s => s.Layer))
        {
            ApplySpan(span);
        }
    }

    private void ApplySpan(StyleSpan span)
    {
        var range = GetRangeForSpan(span.Start, span.Length);
        if (range == null) return;

        // Foreground
        var brush = ThemeProvider.ResolveBrush(span.ForegroundKey.Key, Brushes.Black);
        range.ApplyPropertyValue(TextElement.ForegroundProperty, brush);

        // Background (optional)
        if (span.BackgroundKey.HasValue)
        {
            var bgBrush = ThemeProvider.ResolveBrush(span.BackgroundKey.Value.Key, Brushes.Transparent);
            range.ApplyPropertyValue(TextElement.BackgroundProperty, bgBrush);
        }

        // Weight
        if (span.Bold)
        {
            range.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.SemiBold);
        }
    }

    private TextRange? GetRangeForSpan(int startIndex, int length)
    {
        if (length <= 0)
        {
            return null;
        }

        TextPointer documentStart = RichTextBox.Document.ContentStart;

        TextPointer? start = GetPointerAtCharOffset(documentStart, startIndex);
        TextPointer? end = GetPointerAtCharOffset(documentStart, startIndex + length);
        if (start is null || end is null)
        {
            return null;
        }

        return new TextRange(start, end);
    }

    private static TextPointer? GetPointerAtCharOffset(TextPointer start, int charOffset)
    {
        if (charOffset < 0) return start;

        int current = 0;
        TextPointer? navigator = start;

        while (navigator != null)
        {
            if (navigator.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
            {
                string runText = navigator.GetTextInRun(LogicalDirection.Forward) ?? string.Empty;
                if (current + runText.Length >= charOffset)
                {
                    int withinRun = charOffset - current;
                    return navigator.GetPositionAtOffset(withinRun);
                }

                current += runText.Length;
                navigator = navigator.GetPositionAtOffset(runText.Length);
            }
            else
            {
                navigator = navigator.GetNextContextPosition(LogicalDirection.Forward);
            }
        }

        return start.DocumentEnd;
    }
}
