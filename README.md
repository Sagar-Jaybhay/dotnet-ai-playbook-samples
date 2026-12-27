# Add AI to Your .NET App — Free Samples

Three small, runnable .NET 8 samples for adding AI features to an **existing**
.NET application — without rewriting it, and without an API key.

Every sample uses a mock provider, so you can clone, run, and see the pattern
work offline. When you're ready for a real model, you swap the mock for your
provider behind the same interface. That swap is the whole point: **vendor
types stop at one class, the rest of your app talks to your own contract.**

## Run them

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
No API key, no account, no network calls.

```bash
git clone https://github.com/Sagar-Jaybhay/dotnet-ai-playbook-samples.git
cd dotnet-ai-playbook-samples

dotnet run --project samples/01-structured-outputs
dotnet run --project samples/02-rag-sketch
dotnet run --project samples/03-cost-budget-middleware
```

## What's inside

| Sample | Pattern | What you'll see |
|---|---|---|
| [`01-structured-outputs`](samples/01-structured-outputs) | Typed extraction + validation + bounded repair loop | The mock provider first returns an invoice with a **negative total**. Schema-valid, business-wrong. Validation catches it, the repair loop sends the error back, and the second attempt extracts `INV-1042, Acme Supplies, 12499.50`. |
| [`02-rag-sketch`](samples/02-rag-sketch) | Tenant-safe RAG sketch | The tenant filter is applied **before** retrieval, answers carry citations, and an out-of-corpus question gets an honest refusal instead of a hallucination. |
| [`03-cost-budget-middleware`](samples/03-cost-budget-middleware) | Per-tenant token budget guard | Cost is estimated *before* the call, actual usage recorded after. A small-budget tenant gets **REJECTED** instead of a surprise bill. (Prices in the sample are illustrative — check current provider pricing.) |

## The three rules behind these samples

1. **Never parse prose when you can demand a shape.** Ask the model for a
   typed record, not a paragraph you regex your way through. The schema
   carries the format; the prompt carries the judgement calls.
2. **Schema-valid is not correct.** Validation is a second, separate step in
   ordinary C# with ordinary business rules — totals must be positive, line
   items must sum to the total, dates must make sense. When validation fails:
   repair once, route to a human, or fail the feature cleanly. Never silently
   store unvalidated model output.
3. **Contain the vendor.** One interface in your domain's language, one
   implementation that knows the SDK exists. Token counts come back with
   every call, because you can't control cost you can't see.

## Go deeper

These samples are the runnable companion to a short playbook I wrote after
14 years of building .NET systems that have to stay up while the business is
using them:

- 📖 **Free sample chapter** — "Stop Parsing Prose: Structured Outputs and
  Provider Abstraction":
  https://sagarjaybhay.gumroad.com/l/free-sample-add-ai-to-your-dotnet-app
- 📘 **The full playbook** — *Add AI to Your .NET App — Without Rewriting It*:
  47 pages, 10 chapters (provider abstraction, structured outputs, RAG over
  your own data, security/PII, cost control, reliability, evaluation,
  observability, and an end-to-end worked feature), plus these samples.
  $19 launch price, 14-day money-back guarantee:
  https://sagarjaybhay.gumroad.com/l/add-ai-to-your-dotnet-app

No pressure either way — the samples above are free, MIT-licensed, and yours
to use in your own projects.

## Feedback

Found a bug, or a pattern you'd do differently? Open an issue. Genuine
critique from people running .NET in production is exactly what improves
this.

## License

MIT — see [LICENSE](LICENSE).

---

*By Sagar Jaybhay — senior .NET engineer, 14 years across microservices,
Azure/AWS, SQL Server/PostgreSQL, and team leading.*
