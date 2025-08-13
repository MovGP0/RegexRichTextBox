using System.Windows.Media;

namespace System.Windows.Controls.Business;

public interface IThemeProvider
{
    Brush ResolveBrush(ComponentResourceKey key, Brush fallback);
    Pen ResolvePen(ComponentResourceKey key, Pen fallback);
}
