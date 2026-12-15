namespace Plugin.Maui.PillEntry;

/// <summary>
/// Registers <see cref="PillEntry"/> with a .NET MAUI app.
/// </summary>
public static class MauiAppBuilderExtensions
{
    /// <summary>
    /// Registers the handler that keeps the keyboard open when Enter creates a pill
    /// and removes the last pill when Backspace is pressed in an empty input.
    /// </summary>
    /// <param name="builder">The app builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static MauiAppBuilder UsePillEntry(this MauiAppBuilder builder)
    {
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<PillEntryInput, PillEntryInputHandler>());
        return builder;
    }
}
