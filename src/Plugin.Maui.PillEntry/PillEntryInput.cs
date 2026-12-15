namespace Plugin.Maui.PillEntry;

internal sealed class PillEntryInput : Entry
{
    public event EventHandler? BackspaceOnEmpty;

    internal void SendBackspaceOnEmpty() => BackspaceOnEmpty?.Invoke(this, EventArgs.Empty);
}
