using System.Windows.Media;

namespace System.Windows.Controls.Business;

public sealed class ThemeProvider(FrameworkElement ownerElement) : IThemeProvider
{
    private FrameworkElement OwnerElement { get; } = ownerElement;

    public Brush ResolveBrush(ComponentResourceKey resourceKey, Brush fallback)
    {
        return (OwnerElement.TryFindResource(resourceKey) as Brush) ?? fallback;
    }

    public Pen ResolvePen(ComponentResourceKey resourceKey, Pen fallback)
    {
        return (OwnerElement.TryFindResource(resourceKey) as Pen) ?? fallback;
    }
}
