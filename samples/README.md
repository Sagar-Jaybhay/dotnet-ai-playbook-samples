# Sample projects — Add AI to Your .NET App

Three minimal .NET 8 console samples. No API key needed: each uses a
mock provider so you can run it offline and see the pattern work.
Swap the mock for your real provider behind the same interface.

| Folder | Chapter | Shows |
|---|---|---|
| 01-structured-outputs | 3 | Typed extraction, business-rule validation, bounded repair loop |
| 02-rag-sketch | 4 | Tenant filter before retrieval, citations, refuse-when-empty |
| 03-cost-budget-middleware | 6 | Per-tenant token budget guard (middleware pattern, console form) |

Run any sample with: `dotnet run --project <folder>`

Prices in sample 3 are illustrative — check current provider pricing.
