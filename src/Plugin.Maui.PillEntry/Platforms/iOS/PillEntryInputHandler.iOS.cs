using Microsoft.Maui.Platform;
using UIKit;

namespace Plugin.Maui.PillEntry;

internal partial class PillEntryInputHandler
{
    protected override MauiTextField CreatePlatformView() =>
        new PillTextField { BorderStyle = UITextBorderStyle.None, ClipsToBounds = true };

    protected override void ConnectHandler(MauiTextField platformView)
    {
        base.ConnectHandler(platformView);
        platformView.ShouldReturn = OnShouldReturn;

        if (platformView is PillTextField textField)
            textField.BackspaceOnEmpty += OnBackspaceOnEmpty;
    }

    protected override void DisconnectHandler(MauiTextField platformView)
    {
        if (platformView is PillTextField textField)
            textField.BackspaceOnEmpty -= OnBackspaceOnEmpty;

        base.DisconnectHandler(platformView);
        platformView.ShouldReturn = null;
    }

    static void MapChrome(PillEntryInputHandler handler, IEntry entry) =>
        handler.PlatformView.BorderStyle = UITextBorderStyle.None;

    bool OnShouldReturn(UITextField textField)
    {
        VirtualView?.Completed();
        return false;
    }
}
