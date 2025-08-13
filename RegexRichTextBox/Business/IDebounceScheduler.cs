namespace System.Windows.Controls.Business;

public interface IDebounceScheduler
{
    /// <summary>
    /// restarts the timer
    /// </summary>
    void Trigger();
}
