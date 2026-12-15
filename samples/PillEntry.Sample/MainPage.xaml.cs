using System.Collections.ObjectModel;
using Plugin.Maui.PillEntry;

namespace PillEntrySample;

public partial class MainPage : ContentPage
{
    int _addedInCode;

    public MainPage()
    {
        InitializeComponent();
        Tags.CollectionChanged += (_, _) => OnPropertyChanged(nameof(TagSummary));
        BindingContext = this;
    }

    public ObservableCollection<string> Tags { get; } = ["maui", "android", "ios"];

    public ObservableCollection<string> StyledPills { get; } = ["Kathmandu", "Pokhara"];

    public string TagSummary => Tags.Count == 0 ? "No tags" : $"{Tags.Count} tags: {string.Join(", ", Tags)}";

    void OnPillAdded(object? sender, PillEventArgs e) => Log($"Added \"{e.Pill}\" at {e.Index}");

    void OnPillRemoved(object? sender, PillEventArgs e) => Log($"Removed \"{e.Pill}\" from {e.Index}");

    void OnAddInCodeClicked(object? sender, EventArgs e) => Tags.Add($"code-{++_addedInCode}");

    void OnClearClicked(object? sender, EventArgs e) => Tags.Clear();

    void Log(string message) => EventLog.Text = $"{message}\n{EventLog.Text}";
}
