namespace FeatureShowcase.Api;

// NEW WAY (C# 14): The `field` keyword refers to the compiler-generated backing field.
// No need to declare a private field manually.
// Compare with OldPerson.cs for the traditional approach.
public sealed class Person
{
    public string Name
    {
        get;
        set => field = (value ?? string.Empty).Trim();
    } = string.Empty;
}

// OLD WAY: Before C# 14 field keyword, you had to declare a private field and manage it yourself.
public sealed class OldPerson
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set => _name = (value ?? string.Empty).Trim();
    }
}
