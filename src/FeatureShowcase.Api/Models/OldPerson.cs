namespace FeatureShowcase.Api;

// OLD WAY: Before C# 14 `field` keyword, you needed an explicit backing field
// to add logic in the setter.
public sealed class OldPerson
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set => _name = (value ?? string.Empty).Trim();
    }
}
