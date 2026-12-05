using System.Text.RegularExpressions;

namespace FinBooKeApp.Core.Shared.Types;

public partial class Color
{
    public required string Values { get; set; }

    // Includes hex, rgb, cmyk and hsl
    private static readonly List<string> _validColorExprs =
    [
        @"^#[0-9a-fA-F]{6}$",
        @"^rgb\((25[0-5]|2[0-4][0-9]|[1]?[0-9]{1,2}),(25[0-5]|2[0-4][0-9]|[1]?[0-9]{1,2}),(25[0-5]|2[0-4][0-9]|[1]?[0-9]{1,2})\)$",
        @"^cmyk\((100|\d{1,2}),(100|\d{1,2}),(100|\d{1,2}),(100|\d{1,2})\)$",
        @"^hsl\((360|3[0-5][0-9]|[1-2]?[0-9]{1,2}),(100|\d{1,2})%,(100|\d{1,2})%\)$",
    ];

    public static bool IsValid(string values)
    {
        values = RemoveSpacesRegex().Replace(values, string.Empty);
        foreach (var colorExpr in _validColorExprs)
        {
            if (Regex.IsMatch(values, colorExpr))
                return true;
        }
        return false;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex RemoveSpacesRegex();
}
