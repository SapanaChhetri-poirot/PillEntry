namespace Plugin.Maui.PillEntry;

/// <summary>
/// Data for the <see cref="PillEntry.PillAdded"/> and <see cref="PillEntry.PillRemoved"/> events.
/// </summary>
/// <param name="pill">The text of the pill.</param>
/// <param name="index">The position of the pill in <see cref="PillEntry.Pills"/>.</param>
public sealed class PillEventArgs(string pill, int index) : EventArgs
{
    /// <summary>The text of the pill.</summary>
    public string Pill { get; } = pill;

    /// <summary>The position of the pill in <see cref="PillEntry.Pills"/> when it was added or removed.</summary>
    public int Index { get; } = index;
}
