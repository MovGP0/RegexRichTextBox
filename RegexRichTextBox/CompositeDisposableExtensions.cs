namespace System.Windows.Controls;

internal static class CompositeDisposableExtensions
{
    /// <summary>
    /// Adds an <see cref="Action"/> as a disposable to the <see cref="CompositeDisposable"/>.
    /// When the CompositeDisposable is disposed, the action will be invoked.
    /// </summary>
    public static void Add(this CompositeDisposable compositeDisposable, Action disposeAction)
    {
        if (compositeDisposable == null) throw new ArgumentNullException(nameof(compositeDisposable));
        if (disposeAction == null) throw new ArgumentNullException(nameof(disposeAction));

        compositeDisposable.Add(Disposable.Create(disposeAction));
    }
}
