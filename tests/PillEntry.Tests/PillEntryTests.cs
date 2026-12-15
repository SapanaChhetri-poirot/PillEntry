using System.Collections.ObjectModel;

namespace Plugin.Maui.PillEntry.Tests;

public class PillEntryTests
{
    [Fact]
    public void Completed_ShouldAddThePillAndClearTheInput_WhenTheInputHasText()
    {
        // Arrange
        var entry = new PillEntry();
        entry.Input.Text = " urgent ";

        // Act
        entry.Input.SendCompleted();

        // Assert
        Assert.Equal(new[] { "urgent" }, entry.Pills!);
        Assert.Equal(1, entry.PillViewCount);
        Assert.Equal(string.Empty, entry.Input.Text);
        Assert.Equal(string.Empty, entry.Text);
    }

    [Fact]
    public void Completed_ShouldNotAddAPillAndShouldClearTheInput_WhenTheInputIsWhitespace()
    {
        // Arrange
        var entry = new PillEntry();
        entry.Input.Text = "   ";

        // Act
        entry.Input.SendCompleted();

        // Assert
        Assert.Empty(entry.Pills!);
        Assert.Equal(string.Empty, entry.Input.Text);
    }

    [Fact]
    public void Completed_ShouldKeepTheText_WhenTheTextIsADuplicateAndDuplicatesAreNotAllowed()
    {
        // Arrange
        var entry = new PillEntry { AllowDuplicates = false, Pills = new ObservableCollection<string> { "urgent" } };
        entry.Input.Text = "Urgent";

        // Act
        entry.Input.SendCompleted();

        // Assert
        Assert.Equal(new[] { "urgent" }, entry.Pills!);
        Assert.Equal("Urgent", entry.Input.Text);
    }

    [Fact]
    public void BackspaceOnEmpty_ShouldRemoveTheLastPill_WhenThereArePills()
    {
        // Arrange
        var entry = new PillEntry { Pills = new ObservableCollection<string> { "a", "b" } };
        PillEventArgs? removed = null;
        entry.PillRemoved += (_, e) => removed = e;

        // Act
        ((PillEntryInput)entry.Input).SendBackspaceOnEmpty();

        // Assert
        Assert.Equal(new[] { "a" }, entry.Pills!);
        Assert.Equal(1, entry.PillViewCount);
        Assert.Equal("b", removed?.Pill);
        Assert.Equal(1, removed?.Index);
    }

    [Fact]
    public void BackspaceOnEmpty_ShouldNotRemoveAPill_WhenTheEntryIsReadOnly()
    {
        // Arrange
        var entry = new PillEntry { IsReadOnly = true, Pills = new ObservableCollection<string> { "a" } };

        // Act
        ((PillEntryInput)entry.Input).SendBackspaceOnEmpty();

        // Assert
        Assert.Equal(new[] { "a" }, entry.Pills!);
    }

    [Fact]
    public void Completed_ShouldRaisePillAddedAndExecuteTheCommand_WhenAPillIsAdded()
    {
        // Arrange
        var entry = new PillEntry();
        PillEventArgs? added = null;
        object? commandParameter = null;
        entry.PillAdded += (_, e) => added = e;
        entry.PillAddedCommand = new Command(parameter => commandParameter = parameter);
        entry.Input.Text = "urgent";

        // Act
        entry.Input.SendCompleted();

        // Assert
        Assert.Equal("urgent", added?.Pill);
        Assert.Equal(0, added?.Index);
        Assert.Equal("urgent", commandParameter);
    }

    [Fact]
    public void Pills_ShouldShowThePillsImmediately_WhenTheBoundCollectionChangesInCode()
    {
        // Arrange
        var pills = new ObservableCollection<string> { "a" };
        var entry = new PillEntry { Pills = pills };

        // Act
        pills.Add("b");
        pills.Add("c");
        pills.RemoveAt(0);

        // Assert
        Assert.Equal(2, entry.PillViewCount);
    }

    [Fact]
    public void Pills_ShouldAddThePillAndShowIt_WhenTheBoundListIsNotObservable()
    {
        // Arrange
        var pills = new List<string> { "a" };
        var entry = new PillEntry { Pills = pills };
        entry.Input.Text = "b";

        // Act
        entry.Input.SendCompleted();

        // Assert
        Assert.Equal(new[] { "a", "b" }, pills);
        Assert.Equal(2, entry.PillViewCount);
    }

    [Fact]
    public void TextChanged_ShouldAddAPillForEachCompletedPart_WhenTheTextContainsASeparator()
    {
        // Arrange
        var entry = new PillEntry { Separators = "," };

        // Act
        entry.Input.Text = "a, b,c";

        // Assert
        Assert.Equal(new[] { "a", "b" }, entry.Pills!);
        Assert.Equal("c", entry.Input.Text);
        Assert.Equal("c", entry.Text);
    }

    [Fact]
    public void Completed_ShouldNotAddAPill_WhenTheMaximumNumberOfPillsIsReached()
    {
        // Arrange
        var entry = new PillEntry { MaxPills = 1, Pills = new ObservableCollection<string> { "a" } };
        entry.Input.Text = "b";

        // Act
        entry.Input.SendCompleted();

        // Assert
        Assert.Equal(new[] { "a" }, entry.Pills!);
        Assert.Equal("b", entry.Input.Text);
    }

    [Fact]
    public void Placeholder_ShouldOnlyShow_WhenThereAreNoPills()
    {
        // Arrange
        var entry = new PillEntry { Placeholder = "Add a tag" };

        // Act
        entry.Input.Text = "a";
        entry.Input.SendCompleted();

        // Assert
        Assert.Null(entry.Input.Placeholder);
    }
}
