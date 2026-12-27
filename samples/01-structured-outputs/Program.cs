// Sample 1 — Structured outputs with validation and a repair loop.
// Companion to Chapter 3 of "Add AI to Your .NET App".
// No API key needed: MockChatProvider returns canned JSON, including one
// deliberately broken response, so you can see validation catch it.
// Swap MockChatProvider for your real provider behind IChatProvider.

using System.Text.Json;

var provider = new MockChatProvider();
var extractor = new InvoiceExtractor(provider);

string messyText = "Invoice INV-1042 from Acme Supplies, total Rs 12,499.50, due 2027-01-15.";

Invoice? invoice = await extractor.ExtractAsync(messyText);
Console.WriteLine(invoice is null
    ? "Extraction failed after repair attempts — route to a human."
    : $"Extracted: {invoice.InvoiceNumber}, {invoice.Vendor}, {invoice.Total}, due {invoice.DueDate:yyyy-MM-dd}");

public sealed record Invoice(string InvoiceNumber, string Vendor, decimal Total, DateOnly DueDate);

public interface IChatProvider
{
    Task<string> CompleteJsonAsync(string prompt, CancellationToken ct = default);
}

public sealed class InvoiceExtractor(IChatProvider provider)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<Invoice?> ExtractAsync(string text, CancellationToken ct = default)
    {
        string prompt = $"Extract invoice fields as JSON from: {text}";
        for (int attempt = 0; attempt < 2; attempt++)
        {
            string raw = await provider.CompleteJsonAsync(prompt, ct);
            Invoice? invoice = TryParse(raw);
            if (invoice is not null && Validate(invoice) is null)
                return invoice;

            // Repair loop: tell the model exactly what was wrong.
            prompt = $"Your last JSON was invalid ({Validate(invoice) ?? "unparseable"}). " +
                     $"Return corrected JSON only for: {text}";
        }
        return null; // Bounded failure: caller routes to a human queue.
    }

    private static Invoice? TryParse(string raw)
    {
        try { return JsonSerializer.Deserialize<Invoice>(raw, JsonOptions); }
        catch (JsonException) { return null; }
    }

    // Schema-valid is not correct. Business rules live in ordinary C#.
    private static string? Validate(Invoice? invoice)
    {
        if (invoice is null) return "missing fields";
        if (string.IsNullOrWhiteSpace(invoice.InvoiceNumber)) return "invoice number empty";
        if (invoice.Total <= 0) return "total must be positive";
        if (invoice.DueDate < DateOnly.FromDateTime(DateTime.UtcNow)) return "due date in the past";
        return null;
    }
}

public sealed class MockChatProvider : IChatProvider
{
    private int _calls;

    public Task<string> CompleteJsonAsync(string prompt, CancellationToken ct = default)
    {
        _calls++;
        // First response is broken on purpose (negative total) to demo repair.
        string json = _calls == 1
            ? """{"invoiceNumber":"INV-1042","vendor":"Acme Supplies","total":-12499.50,"dueDate":"2027-01-15"}"""
            : """{"invoiceNumber":"INV-1042","vendor":"Acme Supplies","total":12499.50,"dueDate":"2027-01-15"}""";
        Console.WriteLine($"[mock provider call {_calls}] {json}");
        return Task.FromResult(json);
    }
}
