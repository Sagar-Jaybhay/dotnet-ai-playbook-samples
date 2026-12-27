// Sample 3 — Per-tenant token budget guard.
// Companion to Chapter 6 of "Add AI to Your .NET App".
// Console version of the middleware pattern: estimate cost before the
// call, reject when the tenant's monthly budget would be exceeded,
// record actual usage after. In ASP.NET Core this same logic sits in
// middleware / an endpoint filter. No API key needed (mock usage).

var budgets = new BudgetGuard(monthlyBudgetUsd: 50m,
    inputPricePer1K: 0.005m, outputPricePer1K: 0.015m); // illustrative prices

for (int i = 1; i <= 4; i++)
{
    var estimate = new TokenEstimate(InputTokens: 2000, ExpectedOutputTokens: 500);
    BudgetDecision decision = budgets.TryReserve("tenant-a", estimate);
    Console.WriteLine($"Request {i}: {(decision.Allowed ? "allowed" : "REJECTED")} " +
                      $"(est ${decision.EstimatedCostUsd:F4}, spent so far ${decision.SpentUsd:F4})");
    if (decision.Allowed)
        budgets.RecordActual("tenant-a", inputTokens: 2000, outputTokens: 480);
}

// A tenant with a tiny budget shows the rejection path quickly.
var small = new BudgetGuard(monthlyBudgetUsd: 0.01m, inputPricePer1K: 0.005m, outputPricePer1K: 0.015m);
BudgetDecision blocked = small.TryReserve("tenant-b", new TokenEstimate(2000, 500));
Console.WriteLine($"Small-budget tenant: {(blocked.Allowed ? "allowed" : "REJECTED — budget guard works")}");

public sealed record TokenEstimate(int InputTokens, int ExpectedOutputTokens);
public sealed record BudgetDecision(bool Allowed, decimal EstimatedCostUsd, decimal SpentUsd);

public sealed class BudgetGuard(decimal monthlyBudgetUsd, decimal inputPricePer1K, decimal outputPricePer1K)
{
    private readonly Dictionary<string, decimal> _spentByTenant = new();
    private readonly object _lock = new();

    private decimal Cost(int inputTokens, int outputTokens) =>
        inputTokens / 1000m * inputPricePer1K + outputTokens / 1000m * outputPricePer1K;

    public BudgetDecision TryReserve(string tenantId, TokenEstimate estimate)
    {
        lock (_lock)
        {
            decimal spent = _spentByTenant.GetValueOrDefault(tenantId);
            decimal cost = Cost(estimate.InputTokens, estimate.ExpectedOutputTokens);
            bool allowed = spent + cost <= monthlyBudgetUsd;
            return new BudgetDecision(allowed, cost, spent);
        }
    }

    public void RecordActual(string tenantId, int inputTokens, int outputTokens)
    {
        lock (_lock)
        {
            _spentByTenant[tenantId] =
                _spentByTenant.GetValueOrDefault(tenantId) + Cost(inputTokens, outputTokens);
        }
    }
}
