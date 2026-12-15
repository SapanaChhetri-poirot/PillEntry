# Plugin.Maui.PillEntry

A .NET MAUI entry that turns typed text into pill-shaped labels. Type some text, press Enter, and it becomes a pill. Press Backspace in an empty input to remove the last pill.

Works on Android (8.0 and later) and iOS (15 and later) with .NET 10.

## Install

```
dotnet add package Plugin.Maui.PillEntry
```

Register it in `MauiProgram.cs`:

```csharp
using Plugin.Maui.PillEntry;

builder
    .UseMauiApp<App>()
    .UsePillEntry();
```

`UsePillEntry()` keeps the keyboard open after Enter and makes Backspace remove pills. Without it the control still shows and adds pills, but the keyboard may close after each pill and Backspace won't remove them.

## Use it in XAML

```xml
<ContentPage xmlns:pill="clr-namespace:Plugin.Maui.PillEntry;assembly=Plugin.Maui.PillEntry">

    <pill:PillEntry Pills="{Binding Tags}"
                    Placeholder="Type a tag and press Enter" />

</ContentPage>
```

```csharp
public ObservableCollection<string> Tags { get; } = ["maui", "android"];
```

## Use it in C#

```csharp
var tags = new ObservableCollection<string>();

var entry = new PillEntry
{
    Pills = tags,
    Placeholder = "Type a tag and press Enter",
    Separators = ",",
};

entry.PillAdded += (_, e) => Console.WriteLine($"Added {e.Pill}");
```

Add or remove items in the bound collection and the pills update immediately. Use an `ObservableCollection<string>` for that; a plain `List<string>` works too, but changes made to it in code won't show until `Pills` is set again.

## How it behaves

- Enter turns the text typed since the last pill into a new pill and clears the input.
- Leading and trailing spaces are trimmed. Empty or blank text doesn't create a pill.
- Backspace in an empty input removes the last pill.
- Pills wrap onto new lines and the control grows in height.
- If a pill is refused (a duplicate when `AllowDuplicates` is false, or `MaxPills` is reached), the text stays in the input so the user can change it.

## Properties

### Pills and text

| Property | Type | Default | Description |
|---|---|---|---|
| `Pills` | `IList<string>` | empty `ObservableCollection<string>` | The pills, in order. Binds two-way. |
| `Text` | `string` | `""` | The text typed since the last pill. Binds two-way. |
| `Separators` | `string` | `""` | Extra characters that create a pill, for example `","`. |
| `MaxPills` | `int` | `0` | The most pills the user can add. `0` means no limit. |
| `AllowDuplicates` | `bool` | `true` | When `false`, a pill matching an existing one (ignoring case) is refused. |
| `MaxPillLength` | `int` | no limit | The most characters in one pill. |
| `IsReadOnly` | `bool` | `false` | When `true`, the user can't type, add or remove pills. |

### Input

| Property | Type | Default | Description |
|---|---|---|---|
| `Placeholder` | `string` | `null` | Shown when there are no pills and no text. |
| `PlaceholderColor` | `Color` | platform default | |
| `TextColor` | `Color` | platform default | |
| `FontSize` | `double` | `14` | |
| `FontFamily` | `string` | platform default | |
| `Keyboard` | `Keyboard` | `Keyboard.Default` | |

### Pill style

| Property | Type | Default | Description |
|---|---|---|---|
| `PillBackgroundColor` | `Color` | `#E8E8E8` | |
| `PillTextColor` | `Color` | `#1C1C1C` | |
| `PillBorderColor` | `Color` | `Transparent` | |
| `PillBorderWidth` | `double` | `0` | |
| `PillCornerRadius` | `double` | `-1` | A negative value makes the ends fully rounded. |
| `PillPadding` | `Thickness` | `10,4` | Space inside the pill around the text. |
| `PillFontSize` | `double` | `14` | |
| `PillFontFamily` | `string` | platform default | |
| `PillSpacing` | `double` | `6` | Space between pills and between rows. |

## Events and commands

| Member | When |
|---|---|
| `PillAdded` event, `PillAddedCommand` | After a pill is added, by the user or in code. The command parameter is the pill text. |
| `PillRemoved` event, `PillRemovedCommand` | After a pill is removed, by the user or in code. The command parameter is the pill text. |
| `PillsChanged` event | After any change to the pills. |

`PillAdded` and `PillRemoved` pass a `PillEventArgs` with the pill text (`Pill`) and its position (`Index`).

## Sample

`samples/PillEntry.Sample` shows every feature. Run it on an Android device or an iOS simulator.

## License

MIT
