using System;
using System.Collections;
using System.Collections.Generic;

namespace DistinctDamageDescriptionsSDV.Config.Impl;

public class DDDBaseConfiguration<T> : IDDDConfiguration<T>
{
    private readonly IDictionary<string, T> _map = new Dictionary<string, T>();
    private readonly Func<T> _defaultVal;
    public T DefaultValue => _defaultVal();
    private readonly object objLock = new();

    public DDDBaseConfiguration(Func<T> defaultVal)
    {
        _defaultVal = defaultVal;
    }

    public bool Configured(string key)
    {
        return _map.ContainsKey(key);
    }

    public T? Get(string key)
    {
        return _map.ContainsKey(key) ? _map[key] : default;
    }

    public IEnumerator<Tuple<string, T>> GetEnumerator()
    {
        return new DDDBaseConfiguration<T>.ConfigurationEnumerator(this);
    }

    public bool Put(string key, T val)
    {
        bool present = Configured(key);
        lock(objLock)
        {
            _map[key] = val;
        }
        return present;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Reset()
    {
        _map.Clear();
    }

    private sealed class ConfigurationEnumerator : IEnumerator<Tuple<string, T>>
    {
        private readonly IEnumerator<KeyValuePair<string,T>> _enumerator;
        public ConfigurationEnumerator(DDDBaseConfiguration<T> config)
        {
            _enumerator = config._map.GetEnumerator();
        }

        public Tuple<string, T> Current => new(_enumerator.Current.Key, _enumerator.Current.Value);

        object IEnumerator.Current => Current;

        public void Dispose()
        {
            _enumerator.Dispose();
        }

        public bool MoveNext()
        {
           return _enumerator.MoveNext();
        }

        public void Reset()
        {
            _enumerator.Reset();
        }
    }
}