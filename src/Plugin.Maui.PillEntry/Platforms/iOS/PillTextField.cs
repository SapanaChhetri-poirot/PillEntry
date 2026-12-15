using Microsoft.Maui.Platform;

namespace Plugin.Maui.PillEntry;

internal sealed class PillTextField : MauiTextField
{
    public event EventHandler? BackspaceOnEmpty;

    public override void DeleteBackward()
    {
        var wasEmpty = string.IsNullOrEmpty(Text);
        base.DeleteBackward();

        if (wasEmpty)
            BackspaceOnEmpty?.Invoke(this, EventArgs.Empty);
    }
}
