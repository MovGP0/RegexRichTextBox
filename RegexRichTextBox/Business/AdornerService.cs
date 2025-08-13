using System.Windows.Controls.Theming;
using System.Windows.Documents;
using System.Windows.Media;

namespace System.Windows.Controls.Business;

public sealed class AdornerService : IAdornerService
{
    private readonly CompositeDisposable _disposables = new();
    private FrameworkElement AdornedElement { get; }
    private IThemeProvider ThemeProvider { get; }
    private AdornerLayer? AdornerLayer { get; set; }
    private Adorner? CurrentErrorAdorner { get; set; }

    public AdornerService(FrameworkElement adornedElement, IThemeProvider themeProvider)
    {
        AdornedElement = adornedElement ?? throw new ArgumentNullException(nameof(adornedElement));
        ThemeProvider = themeProvider ?? throw new ArgumentNullException(nameof(themeProvider));

        if (adornedElement.IsLoaded)
        {
            AdornerLayer = AdornerLayer.GetAdornerLayer(adornedElement);
        }
        else
        {
            adornedElement.Events().Loaded
                .Subscribe(_ => AdornerLayer = AdornerLayer.GetAdornerLayer(adornedElement))
                .DisposeWith(_disposables);

            adornedElement.Events().Unloaded
                .Subscribe(_ =>
                {
                    ClearErrorUnderline();
                    AdornerLayer = null;
                })
                .DisposeWith(_disposables);
        }
    }

    public void ShowErrorUnderline(IReadOnlyList<Rect> rects)
    {
        if (rects.Count == 0)
        {
            ClearErrorUnderline();
            return;
        }

        AdornerLayer ??= AdornerLayer.GetAdornerLayer(AdornedElement);

        if (AdornerLayer == null) return;

        ClearErrorUnderline();

        Pen pen = ThemeProvider.ResolvePen(RegexEditorThemeKeys.ErrorUnderlinePen, new Pen(Brushes.Red, 1.5));
        CurrentErrorAdorner = new WavyUnderlineAdorner(AdornedElement, rects, pen);
        AdornerLayer.Add(CurrentErrorAdorner);
    }

    public void ClearErrorUnderline()
    {
        if (AdornerLayer != null && CurrentErrorAdorner != null)
        {
            AdornerLayer.Remove(CurrentErrorAdorner);
            CurrentErrorAdorner = null;
        }
    }

    public void Dispose() => _disposables.Dispose();
}
