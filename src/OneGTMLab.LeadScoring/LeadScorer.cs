using System.Globalization;
namespace OneGTMLab.LeadScoring;

/// <summary>One scoring rule: field, operator (eq, contains, gte, lte), value, points.</summary>
public sealed record Rule(string Field, string Op, string Value, int Points)
{
    public static Rule Parse(string line)
    {
        var p = line.Split(':', 4);
        if (p.Length != 4) throw new FormatException($"rule needs field:op:value:points, got '{line}'");
        var op = p[1].Trim().ToLowerInvariant();
        if (op is not ("eq" or "contains" or "gte" or "lte")) throw new FormatException($"unknown operator '{op}'");
        if (!int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var pts)) throw new FormatException($"points must be an integer in '{line}'");
        return new Rule(p[0].Trim().ToLowerInvariant(), op, p[2].Trim(), pts);
    }

    public bool Matches(IReadOnlyDictionary<string, string> lead)
    {
        if (!lead.TryGetValue(Field, out var raw)) return false;
        switch (Op)
        {
            case "eq": return string.Equals(raw.Trim(), Value, StringComparison.OrdinalIgnoreCase);
            case "contains": return raw.Contains(Value, StringComparison.OrdinalIgnoreCase);
            default:
                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var a)) return false;
                if (!double.TryParse(Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var b)) return false;
                return Op == "gte" ? a >= b : a <= b;
        }
    }
}

public sealed record ScoreResult(int Score, string Band, IReadOnlyList<string> Hits);

public static class LeadScorer
{
    /// <summary>Sum the points of every rule that matches; band A at or above aMin, B at or above bMin, else C.</summary>
    public static ScoreResult Score(IReadOnlyDictionary<string, string> lead, IEnumerable<Rule> rules, int aMin = 70, int bMin = 40)
    {
        var norm = lead.ToDictionary(k => k.Key.Trim().ToLowerInvariant(), v => v.Value);
        var hits = new List<string>(); var total = 0;
        foreach (var r in rules)
            if (r.Matches(norm)) { total += r.Points; hits.Add($"{r.Field} {r.Op} {r.Value} ({(r.Points >= 0 ? "+" : "")}{r.Points})"); }
        return new ScoreResult(total, total >= aMin ? "A" : total >= bMin ? "B" : "C", hits);
    }

    public static Dictionary<string, string> ParseLead(string text) =>
        text.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Split('=', 2)).Where(p => p.Length == 2)
            .ToDictionary(p => p[0].Trim().ToLowerInvariant(), p => p[1].Trim());
}
