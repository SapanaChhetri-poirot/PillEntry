using Microsoft.Maui.Handlers;

namespace Plugin.Maui.PillEntry;

internal partial class PillEntryInputHandler : EntryHandler
{
    public static readonly IPropertyMapper<IEntry, PillEntryInputHandler> PillMapper = new PropertyMapper<IEntry, PillEntryInputHandler>(Mapper)
    {
#if ANDROID || IOS
        ["PillEntryChrome"] = MapChrome,
#endif
    };

    public PillEntryInputHandler() : base(PillMapper)
    {
    }

    void OnBackspaceOnEmpty(object? sender, EventArgs e) => (VirtualView as PillEntryInput)?.SendBackspaceOnEmpty();
}
