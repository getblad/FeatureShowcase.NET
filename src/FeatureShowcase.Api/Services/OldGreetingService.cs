namespace FeatureShowcase.Api;

// OLD WAY: Before C# 12 primary constructors, you needed an explicit
// field and a traditional constructor.
public sealed class OldGreetingService
{
    private readonly string _prefix;

    public OldGreetingService(string prefix)
    {
        _prefix = prefix;
    }

    public string Greet(string name) => $"{_prefix}, {name}!";
}
