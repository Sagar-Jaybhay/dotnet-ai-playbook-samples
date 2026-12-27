// Sample 2 — Tenant-safe RAG sketch.
// Companion to Chapter 4 of "Add AI to Your .NET App".
// No API key or database needed: in-memory documents, a toy keyword
// "embedding", and a mock answer composer. The point is the shape:
// filter by tenant BEFORE retrieval, return citations, refuse when
// nothing relevant is found. Replace ToyEmbedder with a real embedding
// model and InMemoryStore with pgvector / SQL Server / Azure AI Search.

var store = new InMemoryStore();
store.Add(new Document("doc-1", "tenant-a", "Refunds are issued within 14 days of approval."));
store.Add(new Document("doc-2", "tenant-a", "Support hours are 9am-6pm IST, Monday to Friday."));
store.Add(new Document("doc-3", "tenant-b", "Refunds are issued within 90 days. (Other tenant — must never leak.)"));

var rag = new RagService(store, new ToyEmbedder());

foreach (string question in new[] { "How long do refunds take?", "What is the capital of France?" })
{
    RagAnswer answer = rag.Ask("tenant-a", question);
    Console.WriteLine($"Q: {question}");
    Console.WriteLine($"A: {answer.Text}");
    Console.WriteLine($"Citations: {(answer.Citations.Count == 0 ? "none" : string.Join(", ", answer.Citations))}\n");
}

public sealed record Document(string Id, string TenantId, string Text);
public sealed record RagAnswer(string Text, IReadOnlyList<string> Citations);

public sealed class InMemoryStore
{
    private readonly List<Document> _documents = new();
    public void Add(Document document) => _documents.Add(document);

    // Tenant filter happens here, before any similarity ranking.
    public IReadOnlyList<Document> ForTenant(string tenantId) =>
        _documents.Where(d => d.TenantId == tenantId).ToList();
}

public sealed class ToyEmbedder
{
    // Keyword overlap stands in for cosine similarity over real embeddings.
    public double Score(string question, string text)
    {
        var q = Words(question);
        var t = Words(text);
        return q.Count == 0 ? 0 : (double)q.Intersect(t).Count() / q.Count;
    }

    private static HashSet<string> Words(string s) =>
        s.ToLowerInvariant()
         .Split(new[] { ' ', '?', '.', ',' }, StringSplitOptions.RemoveEmptyEntries)
         .Where(w => w.Length > 3)
         .ToHashSet();
}

public sealed class RagService(InMemoryStore store, ToyEmbedder embedder)
{
    private const double RelevanceThreshold = 0.2;

    public RagAnswer Ask(string tenantId, string question)
    {
        var hits = store.ForTenant(tenantId)
            .Select(d => (Doc: d, Score: embedder.Score(question, d.Text)))
            .Where(h => h.Score >= RelevanceThreshold)
            .OrderByDescending(h => h.Score)
            .Take(3)
            .ToList();

        if (hits.Count == 0)
            return new RagAnswer("I don't have that in your documents.", Array.Empty<string>());

        // A real implementation sends hits to the model with an instruction
        // to answer only from them. The mock composes directly so the
        // citation behaviour is visible without an API key.
        string text = string.Join(" ", hits.Select(h => h.Doc.Text));
        return new RagAnswer(text, hits.Select(h => h.Doc.Id).ToList());
    }
}
