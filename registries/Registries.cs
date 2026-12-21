using System.Collections.Generic;
using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Lib;
using DistinctDamageDescriptionsSDV.Registries.Impl;

namespace DistinctDamageDescriptionsSDV.Registries;

public sealed class DDDRegistries
{
    public static readonly IDDDDamageTypeRegistry DamageTypes = new DDDDamageTypeRegistry();

    public static readonly IDDDDistributionRegistry Distributions = new DDDDistributionRegistry();

    public static void Init()
    {
        DamageTypes.Init();
        Distributions.Init();
    }
}
public interface IDDDRegistry<T> : IEnumerable<T>
{
    void Init();

    void Register(T obj)
    {
        Register(DistinctDamageDescriptions.Config.SuppressWarnings, obj);
    }

    void Register(bool suppressOutput, T obj);

    void RegisterAll(params T[] objs)
    {
        RegisterAll(DistinctDamageDescriptions.Config.SuppressWarnings, objs);
    }

    void RegisterAll(bool suppressOutput, params T[] objs);
    
    bool IsRegistered(T obj);

    T Get(string key);

    ICollection<T> GetAll();

}

public interface IDDDDamageTypeRegistry : IDDDRegistry<IDDDDamageType>
{
    sealed string GetDisplayName(string name)
    {
        return Get(name).GetDisplayName();
    }
}

public interface IDDDDistributionRegistry : IDDDRegistry<IPredefinedDistribution>
{
    sealed Maybe<IDamageDistribution> GetDamageDistribution(DamageContext context)
    {
        List<IPredefinedDistribution> lst = new(this);
        lst.Sort();
        foreach(IPredefinedDistribution dist in lst)
        {
            Maybe<IDamageDistribution> maybe = dist.GetDamageDistribution(context);
            if(maybe.IsPresent())
            {
                Logger.GetInstance().Debug($"Selected Predefined Distribution is {dist.GetName()}");
                return maybe;
            }
        }
        Logger.GetInstance().Debug($"No Predefined Distribution applies...");
        return Maybe<IDamageDistribution>.Empty();
    }
}