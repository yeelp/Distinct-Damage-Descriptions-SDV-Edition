using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Registries;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal sealed class ConfigReadingUtilities
{
    public static IDictionary<K, V> ParseMap<K, V>(IDDDConfigReader reader, string s, Func<string, K> kParser, Func<string, V> vParser) where K : notnull
    {
        return BuildMap(ParseStringAsTuples(reader, s, kParser, vParser));
    }

    private static IDictionary<K, V> BuildMap<K, V>(IEnumerable<Tuple<K, V>>? mappings) where K : notnull
    {
        IDictionary<K, V> dict = new Dictionary<K, V>();
        if(mappings is null)
        {
            return dict;
        }
        foreach(Tuple<K, V> t  in mappings)
        {
            dict[t.Item1] = t.Item2;
        }
        return dict;
    }

    private static IEnumerable<Tuple<K, V>> ParseStringAsTuples<K, V>(IDDDConfigReader reader, string s, Func<string, K> kParser, Func<string, V> vParser)
    {
        if(s.Equals("[]"))
        {
            return new Collection<Tuple<K, V>>();
        }
        ISet<Tuple<K, V>> result = new HashSet<Tuple<K, V>>();
        foreach(string str in ConfigReadingRegex.LIST_SPLIT_REGEX.Split(s[2..(s.Length - 2)]))
        {
            string[] arr = str.Split(',', StringSplitOptions.TrimEntries);
            result.Add(new(ValidateNonNull(kParser(arr[0]), () => new ArgumentNullException($"Parsing {arr[0]} from entry ${str} in {reader.GetName()} lead to a null key!")), ValidateNonNull(vParser(arr[1]), () => new ArgumentException($"Parsing {arr[1]} from entry {str} in {reader.GetName()} lead to a null value!"))));
        }
        return result;
    }

    private static V ValidateNonNull<V>(V v, Func<Exception> exceptionSup)
    {
        if(v is not null)
        {
            return v;
        }
        throw exceptionSup();
    }

    internal static void ThrowFormatException(string msg)
    {
        SendErrorMessageAndThrow(msg, (s) => new FormatException(s));
    }

    internal static void ThrowArgumentException(string msg)
    {
        SendErrorMessageAndThrow(msg, (s) => new ArgumentException(s));
    }

    private static void SendErrorMessageAndThrow<X>(string msg, Func<string, X> exception) where X : Exception
    {
        Logger.GetInstance().Err(msg);
        throw exception(msg);
    }

    public static IDDDDamageType ParseDamageType(string s)
    {
        return s switch
        {
            "s" => DamageTypes.SLASHING,
            "p" => DamageTypes.PIERCING,
            "b" => DamageTypes.BLUDGEONING,
            _ => DDDRegistries.DamageTypes.Get(s),
        };
    }
}