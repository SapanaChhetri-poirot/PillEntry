using Android.Content;
using Android.Views;
using Android.Views.InputMethods;
using Microsoft.Maui.Platform;

namespace Plugin.Maui.PillEntry;

internal sealed class PillEditText : MauiAppCompatEditText
{
    public PillEditText(Context context) : base(context)
    {
    }

    public event EventHandler? BackspaceOnEmpty;

    public override IInputConnection? OnCreateInputConnection(EditorInfo? outAttrs)
    {
        var connection = base.OnCreateInputConnection(outAttrs);
        return connection is null ? null : new BackspaceInputConnection(connection, this);
    }

    public override bool OnKeyDown(Keycode keyCode, KeyEvent? e)
    {
        if (keyCode == Keycode.Del && TryHandleBackspaceOnEmpty())
            return true;

        return base.OnKeyDown(keyCode, e);
    }

    internal bool TryHandleBackspaceOnEmpty()
    {
        if (Length() > 0)
            return false;

        BackspaceOnEmpty?.Invoke(this, EventArgs.Empty);
        return true;
    }

    sealed class BackspaceInputConnection(IInputConnection target, PillEditText owner) : InputConnectionWrapper(target, true)
    {
        public override bool DeleteSurroundingText(int beforeLength, int afterLength) =>
            (beforeLength == 1 && afterLength == 0 && owner.TryHandleBackspaceOnEmpty())
            || base.DeleteSurroundingText(beforeLength, afterLength);

        public override bool SendKeyEvent(KeyEvent? e) =>
            (e is { KeyCode: Keycode.Del, Action: KeyEventActions.Down } && owner.TryHandleBackspaceOnEmpty())
            || base.SendKeyEvent(e);
    }
}
