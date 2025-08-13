namespace System.Windows.Controls.Business;

public interface ITextDocumentAdapter
{
    string GetText();
    void SetText(string text);                // in-place, no caret reset
    (int start, int end) GetSelectionOffsets();
    void SetSelectionOffsets(int start, int end);
    IEnumerable<(int start, int length, object nativeRange)> GetNativeRanges(IEnumerable<(int start, int length)> spans);
    // optional: TryMapToRects for adorner
    IReadOnlyList<System.Windows.Rect> GetRectsForSpan(int start, int length);
}