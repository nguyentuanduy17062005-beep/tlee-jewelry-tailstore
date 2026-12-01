using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Tailstore.API.Helpers;

/// <summary>
/// Tiện ích chuyển đổi chuỗi tiếng Việt thành slug URL-friendly.
/// </summary>
public static partial class SlugHelper
{
    public static string GenerateSlug(string input, string fallback = "item")
    {
        if (string.IsNullOrWhiteSpace(input))
            return fallback;

        var normalized = input.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var clean = NonAlphanumericRegex().Replace(sb.ToString(), "-").Trim('-');
        return string.IsNullOrWhiteSpace(clean) ? fallback : clean;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRegex();
}
