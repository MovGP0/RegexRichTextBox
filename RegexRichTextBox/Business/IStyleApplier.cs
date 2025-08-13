using System.Windows.Controls.Entities;

namespace System.Windows.Controls.Business;

public interface IStyleApplier
{
    /// <summary>
    /// clears Foreground, Background, Weight
    /// </summary>
    void ResetBaseLayer();
    void Apply(IEnumerable<StyleSpan> spans);
}