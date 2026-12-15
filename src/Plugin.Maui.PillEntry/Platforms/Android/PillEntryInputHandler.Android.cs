using Android.Content.Res;
using Microsoft.Maui.Platform;

namespace Plugin.Maui.PillEntry;

internal partial class PillEntryInputHandler
{
    protected override MauiAppCompatEditText CreatePlatformView() => new PillEditText(Context);

    protected override void ConnectHandler(MauiAppCompatEditText platformView)
    {
        base.ConnectHandler(platformView);
        platformView.EditorAction += OnEditorAction;

        if (platformView is PillEditText editText)
            editText.BackspaceOnEmpty += OnBackspaceOnEmpty;
    }

    protected override void DisconnectHandler(MauiAppCompatEditText platformView)
    {
        platformView.EditorAction -= OnEditorAction;

        if (platformView is PillEditText editText)
            editText.BackspaceOnEmpty -= OnBackspaceOnEmpty;

        base.DisconnectHandler(platformView);
    }

    static void MapChrome(PillEntryInputHandler handler, IEntry entry)
    {
        var platformView = handler.PlatformView;
        platformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        platformView.SetPadding(0, platformView.PaddingTop, 0, platformView.PaddingBottom);
    }

    static void OnEditorAction(object? sender, Android.Widget.TextView.EditorActionEventArgs e) => e.Handled = true;
}
