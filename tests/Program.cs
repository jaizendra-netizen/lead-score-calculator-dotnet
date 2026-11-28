using OneGTMLab.LeadScoring;
var fail = 0;
void Check(string name, bool ok) { Console.WriteLine((ok ? "ok   " : "FAIL ") + name); if (!ok) fail++; }
var rules = new[] { "title:contains:vp:30", "employees:gte:200:25", "country:eq:US:10", "opened:gte:3:20", "role:contains:intern:-40" }.Select(Rule.Parse).ToList();
var lead = LeadScorer.ParseLead("Title=VP Sales; employees=250; country=us; opened=1");
var r = LeadScorer.Score(lead, rules);
Check("sums matching rules", r.Score == 65);
Check("band B at 65", r.Band == "B");
Check("top band", LeadScorer.Score(LeadScorer.ParseLead("title=VP;employees=900;country=US;opened=5"), rules).Band == "A");
Check("negative points", LeadScorer.Score(LeadScorer.ParseLead("role=Intern"), rules).Score == -40);
Check("band C", LeadScorer.Score(LeadScorer.ParseLead("role=Intern"), rules).Band == "C");
Check("bad rule rejected", Throws(() => Rule.Parse("title:starts:x:5")));
Check("non-numeric gte is no match", LeadScorer.Score(LeadScorer.ParseLead("employees=many"), rules).Score == 0);
static bool Throws(Action a) { try { a(); return false; } catch (FormatException) { return true; } }
return fail;
