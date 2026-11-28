using OneGTMLab.LeadScoring;
// leadscore --rules rules.txt --lead "title=VP Sales;employees=250" [--a 70] [--b 40]
string? rulesPath = null, lead = null; int a = 70, b = 40;
for (var i = 0; i < args.Length - 1; i++)
{
    if (args[i] == "--rules") rulesPath = args[i + 1];
    else if (args[i] == "--lead") lead = args[i + 1];
    else if (args[i] == "--a") a = int.Parse(args[i + 1]);
    else if (args[i] == "--b") b = int.Parse(args[i + 1]);
}
if (rulesPath is null || lead is null)
{
    Console.Error.WriteLine("usage: leadscore --rules rules.txt --lead \"title=VP Sales;employees=250\" [--a 70] [--b 40]\nrule line: field:op:value:points (op: eq, contains, gte, lte). More: https://www.onegtmlab.dev/glossary/lead-scoring");
    return 2;
}
var rules = File.ReadAllLines(rulesPath).Where(l => l.Trim().Length > 0 && !l.TrimStart().StartsWith('#')).Select(Rule.Parse).ToList();
var r = LeadScorer.Score(LeadScorer.ParseLead(lead), rules, a, b);
Console.WriteLine($"score {r.Score} band {r.Band}");
foreach (var h in r.Hits) Console.WriteLine("  " + h);
return 0;
