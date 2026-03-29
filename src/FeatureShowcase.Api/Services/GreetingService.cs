namespace FeatureShowcase.Api;

// NEW WAY (C# 12): Primary constructor — parameters are in scope throughout the type.
// No explicit field needed; the compiler captures `prefix` automatically.
// Compare with OldGreetingService.cs for the traditional approach.

//public class UserService(string connectionString)
//{
//    private readonly DatabaseClient _client = new(connectionString);
//}
public sealed class GreetingService(string prefix)
{
    public string Greet(string name) => $"{prefix}, {name}!";
}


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