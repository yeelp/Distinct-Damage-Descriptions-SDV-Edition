using System.Text.RegularExpressions;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal sealed class ConfigReadingRegex
{
    internal static readonly Regex LIST_SPLIT_REGEX = new("\\),(?:\\s?)\\(");
    internal static readonly Regex DDD_TYPE_REGEX = new("[a-zA-Z]+");
    internal static readonly Regex DAMAGE_TYPE_SUBREGEX = new($"([spb]|({DDD_TYPE_REGEX}))");
    internal static readonly Regex DECIMAL_REGEX = new("\\d+(\\.\\d+)?");
    internal static readonly Regex POTENTIALLY_NEGATIVE_DECIMAL_REGEX = new($"-?{DECIMAL_REGEX}");
    internal static readonly Regex ONLY_POSITIVE_ENTRY_TUPLE_SUBREGEX = new($"\\({DAMAGE_TYPE_SUBREGEX},\\s?{DECIMAL_REGEX}\\)");
    internal static readonly Regex ALLOW_NEGATIVE_ENTRY_TUPLE_SUBREGEX = new($"\\({DAMAGE_TYPE_SUBREGEX},\\s?{POTENTIALLY_NEGATIVE_DECIMAL_REGEX}\\)");
    internal static readonly Regex COMMENT_REGEX = new("^(\\/\\/.*)?$");
    internal static readonly Regex DIST_REGEX = BuildListRegex(ONLY_POSITIVE_ENTRY_TUPLE_SUBREGEX);
    internal static readonly Regex DIST_REGEX_ALLOW_EMPTY = BuildListRegex(ALLOW_NEGATIVE_ENTRY_TUPLE_SUBREGEX, true);
    internal static readonly Regex EMPTY_DIST = new("\\[\\]");
    internal static readonly Regex RESIST_REGEX = BuildListRegex(ALLOW_NEGATIVE_ENTRY_TUPLE_SUBREGEX, true);
    internal static readonly Regex IMMUNITY_REGEX = BuildListRegex(DAMAGE_TYPE_SUBREGEX, true);

    internal static bool IsComment(string s)
    {
        return COMMENT_REGEX.IsMatch(s);
    }

    internal static Regex BuildListRegex(Regex listEntrySubregex) => BuildListRegex(listEntrySubregex, false);

    internal static Regex BuildListRegex(Regex listEntrySubregex, bool allowEmpty)
    {
        string start = $"\\[{(allowEmpty ? "(" : "")}";
        string end = $"{(allowEmpty ? ")?" : "")}\\]";
        return new($"{start}{listEntrySubregex}(,\\s?{listEntrySubregex})*{end}");
    }
}