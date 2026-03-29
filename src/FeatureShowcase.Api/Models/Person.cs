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
