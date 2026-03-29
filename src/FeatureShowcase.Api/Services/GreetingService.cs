namespace FeatureShowcase.Api;

// NEW WAY (C# 12): Primary constructor — parameters are in scope throughout the type.
// No explicit field needed; the compiler captures `prefix` automatically.
// Compare with OldGreetingService.cs for the traditional approach.
public sealed class GreetingService(string prefix)
{
    public string Greet(string name) => $"{prefix}, {name}!";
}
