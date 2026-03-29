using System.Text;

namespace FeatureShowcase.Api;

// NEW WAY (C# 14): Extension members — supports extension properties, not just methods.
// Compare with OldStringExtensions.cs for the classic `this` parameter approach.
public static class StringExtensions
{
    extension(string s)
    {
        // Extension property
        public bool IsBlank => string.IsNullOrWhiteSpace(s);

        // Extension property: demonstrate that properties can have logic
        public string Trimmed => s.Trim();

        // Extension method
        public string ReverseChars()
        {
            if (string.IsNullOrEmpty(s)) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = s.Length - 1; i >= 0; i--) sb.Append(s[i]);
            return sb.ToString();
        }
    }
}
