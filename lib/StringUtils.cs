using System;
using System.Collections.Generic;
using System.Linq;

namespace DistinctDamageDescriptionsSDV.Lib;
public class StringUtils
{
    public static string DictionaryToString<Key, Value>(IDictionary<Key, Value> dict, Func<Key, string> keyToString, Func<Value, string> valToString)
    {
        return $"[{string.Join(", ", dict.Select((entry) => $"({keyToString(entry.Key)}, {valToString(entry.Value)})"))}]";
    }

    public static string EnumerableToString<T>(IEnumerable<T> e, Func<T, string> ToString)
    {
        return $"{{{string.Join(", ", e.Select(ToString))}}}";
    }
}