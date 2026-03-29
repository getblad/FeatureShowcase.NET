using System.Text;

namespace FeatureShowcase.Api;

// OLD WAY: Before C# 14 extension members, you could only write extension methods
// (not properties) using the classic `this` parameter syntax.
public static class OldStringExtensions
{
    // No extension properties possible — must use methods instead.
    public static bool IsBlankOld(this string s) => string.IsNullOrWhiteSpace(s);

    public static string TrimmedOld(this string s) => s.Trim();

    public static string ReverseCharsOld(this string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        var sb = new StringBuilder(s.Length);
        for (int i = s.Length - 1; i >= 0; i--) sb.Append(s[i]);
        return sb.ToString();
    }
}
