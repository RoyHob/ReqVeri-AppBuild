namespace ReqVeri.Domain.Brd;

/// <summary>Rules for what counts as an answer in the template.</summary>
public static class Answers
{
    private static readonly string[] AssumptionWords = ["unknown", "you decide"];

    /// <summary>True when the client wrote something. "unknown" and "you decide" count as answers (recorded as assumptions).</summary>
    public static bool IsAnswered(string? value) => !string.IsNullOrWhiteSpace(value);

    /// <summary>True when the client delegated the answer: the template records these as assumptions.</summary>
    public static bool IsAssumption(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }
        var trimmed = value.Trim().TrimEnd('.', '!');
        return AssumptionWords.Any(w => string.Equals(trimmed, w, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Splits a reference cell such as "BR1, BR3" into IDs.</summary>
    public static IReadOnlyList<string> SplitIds(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => s.ToUpperInvariant())
                .ToList();
}
