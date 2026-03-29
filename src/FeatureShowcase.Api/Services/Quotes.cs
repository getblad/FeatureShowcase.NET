namespace FeatureShowcase.Api;

// The interface and implementations are shared by both old and new approaches.
// NEW WAY: registered via AddKeyedSingleton and resolved with [FromKeyedServices] (.NET 8).
// OLD WAY: resolved via QuoteServiceFactory (dictionary lookup). See QuoteServiceFactory.cs.
public interface IQuoteService
{
    string GetQuote();
}

public sealed class FunQuoteService : IQuoteService
{
    public string GetQuote() => "Ship it 🚀";
}

public sealed class SeriousQuoteService : IQuoteService
{
    public string GetQuote() => "Make it work, make it right, make it fast.";
}


// OLD WAY: Before .NET 8 keyed services, you'd use a factory or dictionary
// to resolve the right implementation by name.
public sealed class QuoteServiceFactory
{
    private readonly Dictionary<string, IQuoteService> _services = new()
    {
        ["fun"] = new FunQuoteService(),
        ["serious"] = new SeriousQuoteService()
    };

    public IQuoteService? GetService(string kind)
    {
        _services.TryGetValue(kind, out var svc);
        return svc;
    }
}