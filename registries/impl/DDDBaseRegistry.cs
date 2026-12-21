using System;
using System.Collections;
using System.Collections.Generic;

namespace DistinctDamageDescriptionsSDV.Registries.Impl;

internal abstract class DDDBaseRegistry<T> : IDDDRegistry<T> 
{
    private readonly IDictionary<string, T> _map = new Dictionary<string, T>();

    private readonly Func<T, string> _keyFunc;

    private readonly string _name;

    protected DDDBaseRegistry(Func<T, string> f, string name)
    {
        _keyFunc = f;
        _name = name;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _map.Values.GetEnumerator();
    }

    public abstract void Init();

    public bool IsRegistered(T obj)
    {
        return _map.Values.Contains(obj);
    }

    public virtual void Register(bool suppressOutput, T obj)
    {
        if(IsRegistered(obj))
        {
            throw new ArgumentException($"{obj} was already registered!");
        }
        string key = _keyFunc(obj);
        _map[key] = obj;
        if(!suppressOutput)
        {
            Logger.GetInstance().Info($"Registering {_name}: {GetRegistrationInfo(key, obj)}");
        }
    }

    protected abstract string GetRegistrationInfo(string regName, T regObject);

    public void RegisterAll(bool suppressOutput, params T[] objs)
    {
        foreach(T t in objs)
        {
            Register(suppressOutput, t);
        }
    }

    public T Get(string key)
    {
        return _map[key];
    }

    public ICollection<T> GetAll()
    {
        return _map.Values;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}