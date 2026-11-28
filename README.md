# lead-score-calculator-dotnet

A small .NET library and command-line tool for points-based [lead scoring](https://www.onegtmlab.dev/glossary/lead-scoring):
write one rule per line, pass a lead, get the total and an A, B or C band, plus the rules that fired. Offline, no dependencies.
Built by [OneGTMLab](https://www.onegtmlab.dev/glossary/lead-scoring) (GTM engineering for B2B teams).

## Install

```bash
dotnet tool install -g OneGTMLab.LeadScoring     # command: leadscore
dotnet add package OneGTMLab.LeadScoring          # use LeadScorer from code
```

## Rules

`field:operator:value:points`, one per line; `#` starts a comment. Operators: `eq`, `contains` (case-insensitive), `gte`, `lte` (numbers).

```
title:contains:vp:30
employees:gte:200:25
country:eq:US:10
role:contains:intern:-40
```

```bash
leadscore --rules rules.txt --lead "title=VP Sales;employees=250;country=US"
# score 65 band B
```

Bands default to A at 70 or more and B at 40 or more (`--a`, `--b` to change). Read what a good scoring model needs in the
[lead scoring glossary entry](https://www.onegtmlab.dev/glossary/lead-scoring).

## Test

```bash
dotnet run --project tests
```
