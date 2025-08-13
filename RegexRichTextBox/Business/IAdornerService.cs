namespace System.Windows.Controls.Business;

public interface IAdornerService: IDisposable
{
    void ShowErrorUnderline(IReadOnlyList<System.Windows.Rect> rects);
    void ClearErrorUnderline();
}
