using System.Windows.Documents;

namespace System.Windows.Controls.Business;

public sealed class TextDocumentAdapter(RichTextBox richTextBox) : ITextDocumentAdapter
{
    public string GetText()
    {
        var fullRange = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
        string text = fullRange.Text ?? string.Empty;

        // RichTextBox appends a trailing newline; trim it for consistency
        if (text.EndsWith(Environment.NewLine, StringComparison.Ordinal))
        {
            text = text[..^Environment.NewLine.Length];
        }

        return text;
    }

    public void SetText(string text)
    {
        _ = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd)
        {
            Text = text
        };
    }

    public (int start, int end) GetSelectionOffsets()
    {
        int start = GetCharOffsetFromPointer(richTextBox.Selection.Start);
        int end = GetCharOffsetFromPointer(richTextBox.Selection.End);
        return (start, end);
    }

    public void SetSelectionOffsets(int start, int end)
    {
        start = Math.Max(0, start);
        end = Math.Max(0, end);

        TextPointer? startPointer = GetPointerAtCharOffset(richTextBox.Document.ContentStart, start);
        TextPointer? endPointer = GetPointerAtCharOffset(richTextBox.Document.ContentStart, end);

        if (startPointer != null && endPointer != null)
        {
            richTextBox.Selection.Select(startPointer, endPointer);
            richTextBox.CaretPosition = endPointer;
        }
    }

    public IEnumerable<(int start, int length, object nativeRange)> GetNativeRanges(IEnumerable<(int start, int length)> spans)
    {
        foreach (var (start, length) in spans)
        {
            var range = GetRangeForSpan(start, length);
            if (range != null)
            {
                yield return (start, length, range);
            }
        }
    }

    public IReadOnlyList<Rect> GetRectsForSpan(int start, int length)
    {
        return BuildLineRectsForSpan(start, length);
    }

    private TextRange? GetRangeForSpan(int startIndex, int length)
    {
        if (length <= 0)
        {
            return null;
        }

        TextPointer documentStart = richTextBox.Document.ContentStart;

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
                string runText = navigator.GetTextInRun(LogicalDirection.Forward);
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

    private static int GetCharOffsetFromPointer(TextPointer pointer)
    {
        int offset = 0;
        TextPointer navigator = pointer.DocumentStart;

        while (navigator.CompareTo(pointer) < 0)
        {
            if (navigator.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
            {
                string runText = navigator.GetTextInRun(LogicalDirection.Forward);
                TextPointer? next = navigator.GetPositionAtOffset(runText.Length);
                if (next == null) break;

                if (next.CompareTo(pointer) >= 0)
                {
                    // pointer is inside this run
                    int toNext = pointer.GetOffsetToPosition(next); // negative number or zero
                    int withinRun = runText.Length + toNext;
                    offset += withinRun;
                    return offset;
                }

                offset += runText.Length;
                navigator = next;
            }
            else
            {
                TextPointer? next = navigator.GetNextContextPosition(LogicalDirection.Forward);
                if (next == null) break;
                navigator = next;
            }
        }

        return offset;
    }

    private List<Rect> BuildLineRectsForSpan(int startIndex, int length)
    {
        var rectangles = new List<Rect>();
        var span = GetRangeForSpan(startIndex, length);
        if (span == null)
        {
            return rectangles;
        }

        TextPointer segmentStart = span.Start;

        while (segmentStart.CompareTo(span.End) < 0)
        {
            TextPointer nextLineStart = segmentStart.GetLineStartPosition(1, out var actualMoved);

            TextPointer segmentEnd = (actualMoved == 0 || nextLineStart.CompareTo(span.End) > 0)
                    ? span.End
                    : nextLineStart;

            Rect rectStart = segmentStart.GetCharacterRect(LogicalDirection.Forward);
            Rect rectEnd = segmentEnd.GetCharacterRect(LogicalDirection.Backward);

            double left = Math.Min(rectStart.X, rectEnd.X);
            double right = Math.Max(rectEnd.X, rectStart.X + 2);
            double top = rectStart.Y;
            double bottom = rectStart.Y + rectStart.Height;

            rectangles.Add(new Rect(new Point(left, top), new Point(right, bottom)));

            if (actualMoved == 0 || nextLineStart.CompareTo(span.End) >= 0)
            {
                break;
            }

            segmentStart = nextLineStart;
        }

        return rectangles;
    }
}
