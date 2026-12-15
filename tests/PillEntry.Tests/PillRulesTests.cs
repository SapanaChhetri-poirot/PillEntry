namespace Plugin.Maui.PillEntry.Tests;

public class PillRulesTests
{
    [Fact]
    public void Evaluate_ShouldTrimTheText_WhenItHasSurroundingWhitespace()
    {
        // Arrange
        var existing = new List<string>();

        // Act
        var result = PillRules.Evaluate("  urgent  ", existing, true, 0, out var pill);

        // Assert
        Assert.Equal(PillResult.Created, result);
        Assert.Equal("urgent", pill);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Evaluate_ShouldReturnEmpty_WhenTheTextIsEmptyOrWhitespace(string? text)
    {
        // Arrange
        var existing = new List<string>();

        // Act
        var result = PillRules.Evaluate(text, existing, true, 0, out _);

        // Assert
        Assert.Equal(PillResult.Empty, result);
    }

    [Fact]
    public void Evaluate_ShouldReturnDuplicate_WhenDuplicatesAreNotAllowedAndTheTextMatchesIgnoringCase()
    {
        // Arrange
        var existing = new List<string> { "Urgent" };

        // Act
        var result = PillRules.Evaluate("urgent", existing, false, 0, out _);

        // Assert
        Assert.Equal(PillResult.Duplicate, result);
    }

    [Fact]
    public void Evaluate_ShouldCreateThePill_WhenDuplicatesAreAllowed()
    {
        // Arrange
        var existing = new List<string> { "urgent" };

        // Act
        var result = PillRules.Evaluate("urgent", existing, true, 0, out _);

        // Assert
        Assert.Equal(PillResult.Created, result);
    }

    [Fact]
    public void Evaluate_ShouldReturnLimitReached_WhenTheMaximumNumberOfPillsExists()
    {
        // Arrange
        var existing = new List<string> { "a", "b" };

        // Act
        var result = PillRules.Evaluate("c", existing, true, 2, out _);

        // Assert
        Assert.Equal(PillResult.LimitReached, result);
    }

    [Fact]
    public void Split_ShouldReturnTheCompletedPartsAndTheRemainder_WhenTheTextContainsSeparators()
    {
        // Act
        var (completed, remainder) = PillRules.Split("a,b;c", ",;");

        // Assert
        Assert.Equal(new[] { "a", "b" }, completed);
        Assert.Equal("c", remainder);
    }

    [Fact]
    public void Split_ShouldReturnTheTextAsTheRemainder_WhenThereAreNoSeparators()
    {
        // Act
        var (completed, remainder) = PillRules.Split("a,b", string.Empty);

        // Assert
        Assert.Empty(completed);
        Assert.Equal("a,b", remainder);
    }
}
