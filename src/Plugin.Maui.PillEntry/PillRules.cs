namespace Plugin.Maui.PillEntry;

internal enum PillResult
{
    Created,
    Empty,
    Duplicate,
    LimitReached,
    Blocked,
}

internal static class PillRules
{
    public static PillResult Evaluate(string? text, IList<string> existing, bool allowDuplicates, int maxPills, out string pill)
    {
        pill = text?.Trim() ?? string.Empty;

        if (pill.Length == 0)
            return PillResult.Empty;

        if (maxPills > 0 && existing.Count >= maxPills)
            return PillResult.LimitReached;

        if (!allowDuplicates)
        {
            foreach (var current in existing)
            {
                if (string.Equals(current, pill, StringComparison.OrdinalIgnoreCase))
                    return PillResult.Duplicate;
            }
        }

        return PillResult.Created;
    }

    public static (string[] Completed, string Remainder) Split(string text, string? separators)
    {
        if (string.IsNullOrEmpty(separators) || text.IndexOfAny(separators.ToCharArray()) < 0)
            return ([], text);

        var parts = text.Split(separators.ToCharArray());
        return (parts[..^1], parts[^1]);
    }
}
