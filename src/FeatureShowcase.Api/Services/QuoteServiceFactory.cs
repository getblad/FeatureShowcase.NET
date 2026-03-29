namespace FeatureShowcase.Api;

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
