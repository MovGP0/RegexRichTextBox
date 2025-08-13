using System.Windows.Controls.Business;

namespace System.Windows.Controls;

public partial class RegexRichTextBox : RichTextBox, IDisposable
{
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(
            nameof(Text),
            typeof(string),
            typeof(RegexRichTextBox),
            new FrameworkPropertyMetadata(string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnTextChangedExternal));

    private static void OnTextChangedExternal(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not RegexRichTextBox c || c.IsInternalUpdate || c.IsApplyingBindingText)
        {
            return;
        }

        string newText = e.NewValue as string ?? string.Empty;

        // If the document already contains this text, nothing to do.
        if (c.TextDocumentAdapter.GetText() == newText) return;

        c.IsApplyingBindingText = true;
        try
        {
            c.ReplaceTextPreserveSelection(newText);
            c.RedoHighlightAndValidate(); // immediate on external update
        }
        finally
        {
            c.IsApplyingBindingText = false;
        }
    }

    public string Text
    {
        get => TextDocumentAdapter.GetText();
        set => SetValue(TextProperty, value);
    }

    private readonly CompositeDisposable _disposables = new();

    private ITextDocumentAdapter TextDocumentAdapter { get; }
    private IRegexLexer Lexer { get; }
    private IBracketAnalyzer BracketAnalyzer { get; }
    private IStylePlanner StylePlanner { get; }
    private IStyleApplier StyleApplier { get; }
    private IRegexValidator Validator { get; }
    private IAdornerService AdornerService { get; }
    private IDebounceScheduler Debounce { get; }

    private bool IsInternalUpdate { get; set; }
    private bool IsApplyingBindingText { get; set; }

    public RegexRichTextBox()
    {
        // WPF adapters
        TextDocumentAdapter = new TextDocumentAdapter(this);
        var theme = new ThemeProvider(this);

        StyleApplier = new StyleApplier(this, theme);
        AdornerService = new AdornerService(this, theme).DisposeWith(_disposables);
        _disposables.Add(() => AdornerService.ClearErrorUnderline());

        // Core
        Lexer = new RegexLexer();
        BracketAnalyzer = new BracketAnalyzer();
        StylePlanner = new StylePlanner();
        Validator = new RegexValidator();

        // Debounce (150ms default)
        Debounce = new DispatcherDebounceScheduler(TimeSpan.FromMilliseconds(150), RedoHighlightAndValidate)
            .DisposeWith(_disposables);

        // Text change -> update DP & debounce work
        this.Events().TextChanged
            .Subscribe(_ => OnInternalTextChanged())
            .DisposeWith(_disposables);

        this.Events().Unloaded
            .Subscribe(_ => { AdornerService.ClearErrorUnderline(); })
            .DisposeWith(_disposables);

        // Initial document
        IsDocumentEnabled = false;
        AcceptsReturn = false;
        AcceptsTab = false;
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

        IsInternalUpdate = true;
        try
        {
            TextDocumentAdapter.SetText(string.Empty);
        }
        finally
        {
            IsInternalUpdate = false;
        }

        RedoHighlightAndValidate();
    }

    public void Dispose() => _disposables.Dispose();

    private void OnInternalTextChanged()
    {
        if (IsInternalUpdate) return;

        var current = TextDocumentAdapter.GetText();

        // Update binding source; this WILL fire the DP callback (guarded)
        if (!Equals(current, GetValue(TextProperty)))
        {
            IsApplyingBindingText = true;
            try
            {
                SetCurrentValue(TextProperty, current);
            }
            finally
            {
                IsApplyingBindingText = false;
            }
        }

        // Debounced highlight/validate
        Debounce.Trigger();
    }

    private void ReplaceTextPreserveSelection(string newText)
    {
        // Capture selection offsets
        var (selStart, selEnd) = TextDocumentAdapter.GetSelectionOffsets();

        // Replace text in-place
        IsInternalUpdate = true;
        try
        {
            TextDocumentAdapter.SetText(newText);
        }
        finally
        {
            IsInternalUpdate = false;
        }

        // Restore selection (clamped)
        int len = newText?.Length ?? 0;
        selStart = Math.Max(0, Math.Min(selStart, len));
        selEnd = Math.Max(0, Math.Min(selEnd, len));
        TextDocumentAdapter.SetSelectionOffsets(selStart, selEnd);
        Focus();
    }

    /// <summary>
    /// Orchestration (highlight + validate + squiggle)
    /// </summary>
    private void RedoHighlightAndValidate()
    {
        // Clear base style
        StyleApplier.ResetBaseLayer();

        // Tokenize + brackets + plan styles
        string text = TextDocumentAdapter.GetText();
        var tokens = Lexer.Tokenize(text);
        var bracketSpans = BracketAnalyzer.Analyze(tokens);
        var styleSpans = StylePlanner.Plan(text, tokens, bracketSpans);

        // Paint
        StyleApplier.Apply(styleSpans);

        // Validate and manage binding error + adorner
        var vr = Validator.Validate(text);
        var be = GetBindingExpression(TextProperty);

        if (vr.IsValid)
        {
            AdornerService.ClearErrorUnderline();
            if (be != null)
            {
                Validation.ClearInvalid(be);
            }
        }
        else
        {
            if (be != null)
            {
                Validation.MarkInvalid(be, new ValidationError(new ExceptionValidationRule(), be, vr.Message, null));
            }

            int idx = vr.ErrorIndex ?? Math.Max(0, text.Length - 1);
            int len = Math.Max(1, Math.Min(3, text.Length - idx));
            var rects = TextDocumentAdapter.GetRectsForSpan(idx, len);
            AdornerService.ShowErrorUnderline(rects);
        }
    }
}
