using System.Windows.Threading;

namespace System.Windows.Controls.Business;

public sealed class DispatcherDebounceScheduler : IDebounceScheduler, IDisposable
{
    private readonly CompositeDisposable _disposables = new();
    private DispatcherTimer Timer { get; }
    private Action Action { get; }

    public DispatcherDebounceScheduler(TimeSpan interval, Action action)
    {
        Action = action ?? throw new ArgumentNullException(nameof(action));
        Timer = new DispatcherTimer { Interval = interval };
        _disposables.Add(() => Timer.Stop());

        Timer.Events().Tick
            .Subscribe(_ => OnTick())
            .DisposeWith(_disposables);
    }

    public void Trigger()
    {
        Timer.Stop();
        Timer.Start();
    }

    private void OnTick()
    {
        Timer.Stop();
        Action();
    }

    public void Dispose() => _disposables.Dispose();
}
