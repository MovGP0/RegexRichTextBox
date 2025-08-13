using System.Windows.Documents;
using System.Windows.Media;

namespace System.Windows.Controls;

public sealed class WavyUnderlineAdorner : Adorner
{
    private readonly List<Rect> _lineRects = new();
    private readonly Pen _pen;

    public WavyUnderlineAdorner(UIElement adornedElement, IEnumerable<Rect> lineRects, Pen pen)
        : base(adornedElement)
    {
        _lineRects.AddRange(lineRects);
        _pen = pen;
        IsHitTestVisible = false;
        SnapsToDevicePixels = true;
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (_lineRects.Count == 0) return;

        foreach (var rect in _lineRects)
        {
            DrawWave(dc, rect);
        }
    }

    private void DrawWave(DrawingContext dc, Rect rect)
    {
        // draw along the bottom of the rect with a small amplitude
        double y = rect.Bottom + 1;      // slightly below baseline
        double amplitude = 2.0;
        double wavelength = 6.0;

        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            bool started = false;
            for (double x = rect.Left; x <= rect.Right; x += 1)
            {
                double phase = (x - rect.Left) / wavelength * Math.PI;
                double yy = y + Math.Sin(phase * 2) * amplitude;
                var pt = new Point(x, yy);
                if (!started)
                {
                    ctx.BeginFigure(pt, false, false);
                    started = true;
                }
                else
                {
                    ctx.LineTo(pt, true, false);
                }
            }
        }
        geo.Freeze();
        dc.DrawGeometry(null, _pen, geo);
    }
}
