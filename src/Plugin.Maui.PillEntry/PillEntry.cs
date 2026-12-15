using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows.Input;
using Microsoft.Maui.Controls.Shapes;

namespace Plugin.Maui.PillEntry;

/// <summary>
/// A text entry that turns the text typed since the last pill into a pill-shaped label when the user presses Enter.
/// Pressing Backspace in an empty input removes the last pill.
/// </summary>
public class PillEntry : ContentView
{
    /// <summary>Bindable property for <see cref="Pills"/>.</summary>
    public static readonly BindableProperty PillsProperty = BindableProperty.Create(
        nameof(Pills), typeof(IList<string>), typeof(PillEntry), null, BindingMode.TwoWay,
        propertyChanged: OnPillsPropertyChanged, defaultValueCreator: _ => new ObservableCollection<string>());

    /// <summary>Bindable property for <see cref="Text"/>.</summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(PillEntry), string.Empty, BindingMode.TwoWay, propertyChanged: OnTextPropertyChanged);

    /// <summary>Bindable property for <see cref="Placeholder"/>.</summary>
    public static readonly BindableProperty PlaceholderProperty = CreateInputProperty(nameof(Placeholder), typeof(string), null);

    /// <summary>Bindable property for <see cref="PlaceholderColor"/>.</summary>
    public static readonly BindableProperty PlaceholderColorProperty = CreateInputProperty(nameof(PlaceholderColor), typeof(Color), null);

    /// <summary>Bindable property for <see cref="TextColor"/>.</summary>
    public static readonly BindableProperty TextColorProperty = CreateInputProperty(nameof(TextColor), typeof(Color), null);

    /// <summary>Bindable property for <see cref="FontSize"/>.</summary>
    public static readonly BindableProperty FontSizeProperty = CreateInputProperty(nameof(FontSize), typeof(double), 14d);

    /// <summary>Bindable property for <see cref="FontFamily"/>.</summary>
    public static readonly BindableProperty FontFamilyProperty = CreateInputProperty(nameof(FontFamily), typeof(string), null);

    /// <summary>Bindable property for <see cref="Keyboard"/>.</summary>
    public static readonly BindableProperty KeyboardProperty = CreateInputProperty(nameof(Keyboard), typeof(Keyboard), Keyboard.Default);

    /// <summary>Bindable property for <see cref="MaxPillLength"/>.</summary>
    public static readonly BindableProperty MaxPillLengthProperty = CreateInputProperty(nameof(MaxPillLength), typeof(int), int.MaxValue);

    /// <summary>Bindable property for <see cref="IsReadOnly"/>.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = CreateInputProperty(nameof(IsReadOnly), typeof(bool), false);

    /// <summary>Bindable property for <see cref="MaxPills"/>.</summary>
    public static readonly BindableProperty MaxPillsProperty =
        BindableProperty.Create(nameof(MaxPills), typeof(int), typeof(PillEntry), 0);

    /// <summary>Bindable property for <see cref="AllowDuplicates"/>.</summary>
    public static readonly BindableProperty AllowDuplicatesProperty =
        BindableProperty.Create(nameof(AllowDuplicates), typeof(bool), typeof(PillEntry), true);

    /// <summary>Bindable property for <see cref="Separators"/>.</summary>
    public static readonly BindableProperty SeparatorsProperty =
        BindableProperty.Create(nameof(Separators), typeof(string), typeof(PillEntry), string.Empty);

    /// <summary>Bindable property for <see cref="PillBackgroundColor"/>.</summary>
    public static readonly BindableProperty PillBackgroundColorProperty = CreatePillStyleProperty(nameof(PillBackgroundColor), typeof(Color), Color.FromArgb("#E8E8E8"));

    /// <summary>Bindable property for <see cref="PillTextColor"/>.</summary>
    public static readonly BindableProperty PillTextColorProperty = CreatePillStyleProperty(nameof(PillTextColor), typeof(Color), Color.FromArgb("#1C1C1C"));

    /// <summary>Bindable property for <see cref="PillBorderColor"/>.</summary>
    public static readonly BindableProperty PillBorderColorProperty = CreatePillStyleProperty(nameof(PillBorderColor), typeof(Color), Colors.Transparent);

    /// <summary>Bindable property for <see cref="PillBorderWidth"/>.</summary>
    public static readonly BindableProperty PillBorderWidthProperty = CreatePillStyleProperty(nameof(PillBorderWidth), typeof(double), 0d);

    /// <summary>Bindable property for <see cref="PillCornerRadius"/>.</summary>
    public static readonly BindableProperty PillCornerRadiusProperty = CreatePillStyleProperty(nameof(PillCornerRadius), typeof(double), -1d);

    /// <summary>Bindable property for <see cref="PillPadding"/>.</summary>
    public static readonly BindableProperty PillPaddingProperty = CreatePillStyleProperty(nameof(PillPadding), typeof(Thickness), new Thickness(10, 4));

    /// <summary>Bindable property for <see cref="PillFontSize"/>.</summary>
    public static readonly BindableProperty PillFontSizeProperty = CreatePillStyleProperty(nameof(PillFontSize), typeof(double), 14d);

    /// <summary>Bindable property for <see cref="PillFontFamily"/>.</summary>
    public static readonly BindableProperty PillFontFamilyProperty = CreatePillStyleProperty(nameof(PillFontFamily), typeof(string), null);

    /// <summary>Bindable property for <see cref="PillSpacing"/>.</summary>
    public static readonly BindableProperty PillSpacingProperty = BindableProperty.Create(
        nameof(PillSpacing), typeof(double), typeof(PillEntry), 6d,
        propertyChanged: (bindable, _, newValue) => ((PillEntry)bindable)._layout.Spacing = (double)newValue);

    /// <summary>Bindable property for <see cref="PillAddedCommand"/>.</summary>
    public static readonly BindableProperty PillAddedCommandProperty =
        BindableProperty.Create(nameof(PillAddedCommand), typeof(ICommand), typeof(PillEntry));

    /// <summary>Bindable property for <see cref="PillRemovedCommand"/>.</summary>
    public static readonly BindableProperty PillRemovedCommandProperty =
        BindableProperty.Create(nameof(PillRemovedCommand), typeof(ICommand), typeof(PillEntry));

    readonly PillWrapLayout _layout;
    readonly PillEntryInput _input;
    bool _isUpdatingInput;

    /// <summary>Creates a new <see cref="PillEntry"/>.</summary>
    public PillEntry()
    {
        _input = new PillEntryInput { ReturnType = ReturnType.Done };
        _input.Completed += OnInputCompleted;
        _input.TextChanged += OnInputTextChanged;
        _input.BackspaceOnEmpty += OnInputBackspaceOnEmpty;

        _layout = new PillWrapLayout { Spacing = PillSpacing };
        _layout.Children.Add(_input);

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => _input.Focus();
        _layout.GestureRecognizers.Add(tap);

        Content = _layout;

        if (Pills is INotifyCollectionChanged observable)
            observable.CollectionChanged += OnPillsCollectionChanged;

        ApplyInputProperties();
        RebuildPillViews();
    }

    /// <summary>Raised after a pill is added, by the user or through <see cref="Pills"/>.</summary>
    public event EventHandler<PillEventArgs>? PillAdded;

    /// <summary>Raised after a pill is removed, by the user or through <see cref="Pills"/>.</summary>
    public event EventHandler<PillEventArgs>? PillRemoved;

    /// <summary>Raised after any change to the pills, including a new <see cref="Pills"/> collection.</summary>
    public event EventHandler? PillsChanged;

    /// <summary>
    /// The pills, in order. Binds two-way. Use an <see cref="ObservableCollection{T}"/> so that pills added or
    /// removed in code appear immediately.
    /// </summary>
    public IList<string>? Pills
    {
        get => (IList<string>?)GetValue(PillsProperty);
        set => SetValue(PillsProperty, value);
    }

    /// <summary>The text typed since the last pill, which is not a pill yet. Binds two-way.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Text shown when there are no pills and no typed text.</summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>The colour of the placeholder text.</summary>
    public Color? PlaceholderColor
    {
        get => (Color?)GetValue(PlaceholderColorProperty);
        set => SetValue(PlaceholderColorProperty, value);
    }

    /// <summary>The colour of the typed text.</summary>
    public Color? TextColor
    {
        get => (Color?)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    /// <summary>The font size of the typed text. The default is 14.</summary>
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>The font family of the typed text.</summary>
    public string? FontFamily
    {
        get => (string?)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>The soft keyboard to show.</summary>
    public Keyboard Keyboard
    {
        get => (Keyboard)GetValue(KeyboardProperty);
        set => SetValue(KeyboardProperty, value);
    }

    /// <summary>The maximum number of characters in one pill.</summary>
    public int MaxPillLength
    {
        get => (int)GetValue(MaxPillLengthProperty);
        set => SetValue(MaxPillLengthProperty, value);
    }

    /// <summary>When true, the user can't type, add or remove pills. Pills can still be changed in code.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>The maximum number of pills the user can add. 0, the default, means no limit.</summary>
    public int MaxPills
    {
        get => (int)GetValue(MaxPillsProperty);
        set => SetValue(MaxPillsProperty, value);
    }

    /// <summary>
    /// When false, the user can't add a pill that matches an existing one, ignoring case; the text stays in the input.
    /// The default is true.
    /// </summary>
    public bool AllowDuplicates
    {
        get => (bool)GetValue(AllowDuplicatesProperty);
        set => SetValue(AllowDuplicatesProperty, value);
    }

    /// <summary>Characters that also create a pill when typed or pasted, for example ",". Empty by default.</summary>
    public string Separators
    {
        get => (string)GetValue(SeparatorsProperty);
        set => SetValue(SeparatorsProperty, value);
    }

    /// <summary>The background colour of each pill.</summary>
    public Color PillBackgroundColor
    {
        get => (Color)GetValue(PillBackgroundColorProperty);
        set => SetValue(PillBackgroundColorProperty, value);
    }

    /// <summary>The text colour of each pill.</summary>
    public Color PillTextColor
    {
        get => (Color)GetValue(PillTextColorProperty);
        set => SetValue(PillTextColorProperty, value);
    }

    /// <summary>The border colour of each pill. Transparent by default.</summary>
    public Color PillBorderColor
    {
        get => (Color)GetValue(PillBorderColorProperty);
        set => SetValue(PillBorderColorProperty, value);
    }

    /// <summary>The border width of each pill. 0 by default.</summary>
    public double PillBorderWidth
    {
        get => (double)GetValue(PillBorderWidthProperty);
        set => SetValue(PillBorderWidthProperty, value);
    }

    /// <summary>The corner radius of each pill. A negative value, the default, makes the ends fully rounded.</summary>
    public double PillCornerRadius
    {
        get => (double)GetValue(PillCornerRadiusProperty);
        set => SetValue(PillCornerRadiusProperty, value);
    }

    /// <summary>The space inside each pill around its text.</summary>
    public Thickness PillPadding
    {
        get => (Thickness)GetValue(PillPaddingProperty);
        set => SetValue(PillPaddingProperty, value);
    }

    /// <summary>The font size of the pill text. The default is 14.</summary>
    public double PillFontSize
    {
        get => (double)GetValue(PillFontSizeProperty);
        set => SetValue(PillFontSizeProperty, value);
    }

    /// <summary>The font family of the pill text.</summary>
    public string? PillFontFamily
    {
        get => (string?)GetValue(PillFontFamilyProperty);
        set => SetValue(PillFontFamilyProperty, value);
    }

    /// <summary>The space between pills, horizontally and between rows. The default is 6.</summary>
    public double PillSpacing
    {
        get => (double)GetValue(PillSpacingProperty);
        set => SetValue(PillSpacingProperty, value);
    }

    /// <summary>Executed after a pill is added, with the pill text as the parameter.</summary>
    public ICommand? PillAddedCommand
    {
        get => (ICommand?)GetValue(PillAddedCommandProperty);
        set => SetValue(PillAddedCommandProperty, value);
    }

    /// <summary>Executed after a pill is removed, with the pill text as the parameter.</summary>
    public ICommand? PillRemovedCommand
    {
        get => (ICommand?)GetValue(PillRemovedCommandProperty);
        set => SetValue(PillRemovedCommandProperty, value);
    }

    internal Entry Input => _input;

    internal int PillViewCount => _layout.Count - 1;

    internal PillResult AddPill(string? text)
    {
        if (IsReadOnly)
            return PillResult.Blocked;

        var pills = Pills;
        if (pills is null)
        {
            pills = new ObservableCollection<string>();
            Pills = pills;
        }

        if (pills.IsReadOnly)
            return PillResult.Blocked;

        var result = PillRules.Evaluate(text, pills, AllowDuplicates, MaxPills, out var pill);
        if (result != PillResult.Created)
            return result;

        pills.Add(pill);

        if (pills is not INotifyCollectionChanged)
        {
            InsertPillView(pills.Count - 1, pill);
            CompleteManualChange();
        }

        return result;
    }

    internal bool RemoveLastPill()
    {
        var pills = Pills;
        if (IsReadOnly || pills is null || pills.Count == 0 || pills.IsReadOnly)
            return false;

        var index = pills.Count - 1;
        var pill = pills[index];
        pills.RemoveAt(index);

        if (pills is not INotifyCollectionChanged)
        {
            RemovePillView(index, pill);
            CompleteManualChange();
        }

        return true;
    }

    static BindableProperty CreateInputProperty(string name, Type type, object? defaultValue) =>
        BindableProperty.Create(name, type, typeof(PillEntry), defaultValue,
            propertyChanged: (bindable, _, _) => ((PillEntry)bindable).ApplyInputProperties());

    static BindableProperty CreatePillStyleProperty(string name, Type type, object? defaultValue) =>
        BindableProperty.Create(name, type, typeof(PillEntry), defaultValue,
            propertyChanged: (bindable, _, _) => ((PillEntry)bindable).ApplyPillStyles());

    static void OnPillsPropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var entry = (PillEntry)bindable;

        if (oldValue is INotifyCollectionChanged oldCollection)
            oldCollection.CollectionChanged -= entry.OnPillsCollectionChanged;

        if (newValue is INotifyCollectionChanged newCollection)
            newCollection.CollectionChanged += entry.OnPillsCollectionChanged;

        entry.RebuildPillViews();
        entry.CompleteManualChange();
    }

    static void OnTextPropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var entry = (PillEntry)bindable;
        var text = newValue as string ?? string.Empty;

        if (entry._input.Text != text)
            entry.SetInputText(text);
    }

    void OnInputCompleted(object? sender, EventArgs e)
    {
        var result = AddPill(_input.Text);

        if (result is PillResult.Created or PillResult.Empty)
            SetInputText(string.Empty);
    }

    void OnInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isUpdatingInput)
            return;

        var text = e.NewTextValue ?? string.Empty;
        var (completed, remainder) = PillRules.Split(text, Separators);

        if (completed.Length > 0)
        {
            foreach (var part in completed)
                AddPill(part);

            SetInputText(remainder);
            return;
        }

        Text = text;
    }

    void OnInputBackspaceOnEmpty(object? sender, EventArgs e)
    {
        if (IsEnabled)
            RemoveLastPill();
    }

    void OnPillsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add when e.NewItems is not null && e.NewStartingIndex >= 0:
                for (var i = 0; i < e.NewItems.Count; i++)
                    InsertPillView(e.NewStartingIndex + i, e.NewItems[i] as string ?? string.Empty);
                break;

            case NotifyCollectionChangedAction.Remove when e.OldItems is not null && e.OldStartingIndex >= 0:
                for (var i = 0; i < e.OldItems.Count; i++)
                    RemovePillView(e.OldStartingIndex, e.OldItems[i] as string ?? string.Empty);
                break;

            default:
                RebuildPillViews();
                break;
        }

        CompleteManualChange();
    }

    void SetInputText(string text)
    {
        _isUpdatingInput = true;
        try
        {
            _input.Text = text;
        }
        finally
        {
            _isUpdatingInput = false;
        }

        Text = text;
    }

    void CompleteManualChange()
    {
        UpdatePlaceholder();
        PillsChanged?.Invoke(this, EventArgs.Empty);
    }

    void InsertPillView(int index, string pill)
    {
        _layout.Children.Insert(index, CreatePillView(pill));

        PillAdded?.Invoke(this, new PillEventArgs(pill, index));
        if (PillAddedCommand?.CanExecute(pill) == true)
            PillAddedCommand.Execute(pill);
    }

    void RemovePillView(int index, string pill)
    {
        if (index < PillViewCount && _layout.Children[index] is Border border)
        {
            border.SizeChanged -= OnPillSizeChanged;
            _layout.Children.RemoveAt(index);
        }

        PillRemoved?.Invoke(this, new PillEventArgs(pill, index));
        if (PillRemovedCommand?.CanExecute(pill) == true)
            PillRemovedCommand.Execute(pill);
    }

    void RebuildPillViews()
    {
        while (PillViewCount > 0)
        {
            if (_layout.Children[0] is Border border)
                border.SizeChanged -= OnPillSizeChanged;

            _layout.Children.RemoveAt(0);
        }

        var pills = Pills;
        if (pills is null)
            return;

        for (var i = 0; i < pills.Count; i++)
            _layout.Children.Insert(i, CreatePillView(pills[i]));
    }

    Border CreatePillView(string pill)
    {
        var border = new Border
        {
            Content = new Label
            {
                Text = pill,
                MaxLines = 1,
                LineBreakMode = LineBreakMode.TailTruncation,
                VerticalTextAlignment = TextAlignment.Center,
            },
        };

        border.SizeChanged += OnPillSizeChanged;
        ApplyPillStyle(border);
        return border;
    }

    void ApplyPillStyles()
    {
        for (var i = 0; i < PillViewCount; i++)
        {
            if (_layout.Children[i] is Border border)
                ApplyPillStyle(border);
        }
    }

    void ApplyPillStyle(Border border)
    {
        border.BackgroundColor = PillBackgroundColor;
        border.Stroke = new SolidColorBrush(PillBorderColor);
        border.StrokeThickness = PillBorderWidth;
        border.Padding = PillPadding;
        border.StrokeShape = new RoundRectangle { CornerRadius = CornerRadiusFor(border) };

        if (border.Content is Label label)
        {
            label.TextColor = PillTextColor;
            label.FontSize = PillFontSize;
            label.FontFamily = PillFontFamily;
        }
    }

    void OnPillSizeChanged(object? sender, EventArgs e)
    {
        if (PillCornerRadius >= 0 || sender is not Border border || border.Height <= 0)
            return;

        var radius = CornerRadiusFor(border);
        if (border.StrokeShape is not RoundRectangle shape || shape.CornerRadius.TopLeft != radius)
            border.StrokeShape = new RoundRectangle { CornerRadius = radius };
    }

    double CornerRadiusFor(Border border)
    {
        if (PillCornerRadius >= 0)
            return PillCornerRadius;

        return border.Height > 0 ? border.Height / 2 : 999;
    }

    void ApplyInputProperties()
    {
        _input.TextColor = TextColor;
        _input.PlaceholderColor = PlaceholderColor;
        _input.FontSize = FontSize;
        _input.FontFamily = FontFamily;
        _input.Keyboard = Keyboard;
        _input.MaxLength = MaxPillLength;
        _input.IsReadOnly = IsReadOnly;
        UpdatePlaceholder();
    }

    void UpdatePlaceholder() =>
        _input.Placeholder = PillViewCount == 0 ? Placeholder : null;
}
