using System;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Config.Damage;
using DistinctDamageDescriptionsSDV.Config.Impl;
using DistinctDamageDescriptionsSDV.Config.Reader;
using DistinctDamageDescriptionsSDV.Config.Resists;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley.Monsters;

namespace DistinctDamageDescriptionsSDV.Config;

public sealed class DDDConfigurations 
{
    public static readonly IDDDConfiguration<IDamageDistribution> Items = new DDDBaseConfiguration<IDamageDistribution>(() => DamageTypes.BLUDGEONING.GetBaseDistribution());

    public static readonly IDDDConfiguration<IArmorResistances> Armors = new DDDBaseConfiguration<IArmorResistances>(() => new ArmorResistances(new Dictionary<IDDDDamageType, float>()));

    public static readonly IDDDConfiguration<IDamageDistribution> MonsterDamage = new DDDBaseConfiguration<IDamageDistribution>(() => DamageTypes.BLUDGEONING.GetBaseDistribution());

    public static readonly IDDDConfiguration<IResistances> MonsterResistances = new DDDBaseConfiguration<IResistances>(() => new Resistances(new Dictionary<IDDDDamageType, float>()));

    public static readonly IDDDProjectileConfiguration<Monster> MonsterProjectiles = new DDDProjectileConfiguration<Monster>(() => DamageTypes.PIERCING.GetBaseDistribution(), (m) => RetrieveMonsterName(m));

    public static readonly IDDDProjectileConfiguration<string> SlingshotProjectiles = new DDDProjectileConfiguration<string>(() => DamageTypes.BLUDGEONING.GetBaseDistribution(), (s) => s);

    public static readonly IDDDProjectileConfiguration<string> TrinketProjectiles = new DDDTrinketProjectileConfiguration();
    
    public static void Init()
    {
        static DamageCategory dmgCat() => DistinctDamageDescriptions.Config.Damage;
        static ResistCategory resistCat() => DistinctDamageDescriptions.Config.Resistances;
        DDDConfigLoader.GetInstance().EnqueueAll(new DamageDistributionConfigReader("Item Damage", () => dmgCat().ItemDamage, Items), 
        new ArmorResistancesConfigReader(),
        new DamageDistributionConfigReader("Monster Damage", () => dmgCat().MonsterDamage, MonsterDamage),
        new ResistancesConfigReader(),
        new DamageDistributionConfigReader("Monster Projectile Damage", () => dmgCat().MonsterProjectileDamage, MonsterProjectiles),
        new DamageDistributionConfigReader("Slingshot Projectile Damage", () => dmgCat().SlingshotDamage, SlingshotProjectiles),
        new TrinketProjectileDamageConfigReader(),
        new SingleResistanceConfigReader("Cursed Doll Resistances", ModConsts.CURSED_DOLL_KEY, () => resistCat().CursedDollResistances, () => DefaultValues.CURSED_DOLL_RESISTANCES),
        new SingleResistanceConfigReader("Skeleton Mage Resistances", ModConsts.SKELETON_MAGE_KEY, () => resistCat().SkeletonMageResistances, () => DefaultValues.SKELETON_MAGE_RESISTANCES),
        new SingleDamageDistributionConfigReader("Skeleton Mage Projectile Damage Distribution", () => dmgCat().SkeletonMageProjectileDamage, () => DefaultValues.SKELETON_MAGE_PROJECTILE_DAMAGE, (dist) => MonsterProjectiles.Put(ModConsts.SKELETON_MAGE_KEY, dist)));
    }

    public static void Reset()
    {
        Items.Reset();
        Armors.Reset();
        MonsterResistances.Reset();
        MonsterProjectiles.Reset();
        SlingshotProjectiles.Reset();
        TrinketProjectiles.Reset();
    }

    private static string RetrieveMonsterName(Monster m)
    {
        if(m is Skeleton s && s.isMage.Value)
        {
            return ModConsts.SKELETON_MAGE_KEY;
        }
        return m.getName();
    }
}

/// <summary>
/// Stores configurations for multiple different keys.
/// </summary>
/// <typeparam name="T">The type of values stored by this configuration.</typeparam>
public interface IDDDConfiguration<T> : IEnumerable<Tuple<string, T>>
{
    /// <summary>
    /// Get a value from this configuration
    /// </summary>
    /// <param name="key">The key to get the value for.</param>
    /// <returns>The configuration value associated with <paramref name="key"/>, or null if there is no such value.</returns>
    T? Get(string key);

    /// <summary>
    /// Get the default configuration value.
    /// </summary>
    T DefaultValue { get; }

    /// <summary>
    /// Stores a value in this configuration.
    /// </summary>
    /// <param name="key">The key to use</param>
    /// <param name="val">The value to associate with <paramref name="key"/>.</param>
    /// <returns>True if an existing configuration was altered by this call.</returns>
    bool Put(string key, T val);

    /// <summary>
    /// Check if the specified key is configured or not.
    /// </summary>
    /// <param name="key">key to check.</param>
    /// <returns>True if the key is configured.</returns>
    bool Configured(string key);

    /// <summary>
    /// Get a value from this configuration, returning the default value if the key isn't configured.
    /// </summary>
    /// <param name="key">key to get the value for</param>
    /// <returns>The value associated with the key, or the default value if the key isn't configured.</returns>
    /// <see cref="DefaultValue"/>
    /// <see cref="Configured"/>
    T GetOrFallbackToDefault(string key)
    {
        if(Configured(key))
        {
            return Get(key)!; //configured implies value exists.
        }
        return DefaultValue;
    }

    /// <summary>
    /// Get a value from the configuration, wrapping the result in a Maybe monad.
    /// </summary>
    /// <param name="key">key to get.</param>
    /// <returns>The result, wrapped in a Maybe.</returns>
    /// <remarks> Is equivalent to the following: <code> Maybe&lt;T&gt;.Nullable(Get(key))</code></remarks>
    Maybe<T> GetSafe(string key)
    {
        return Maybe<T>.Nullable(Get(key));
    }

    /// <summary>
    /// Empty the config of all values.
    /// </summary>
    void Reset();
}

/// <summary>
/// Stores configuration information for projectiles
/// </summary>
/// <typeparam name="Key">The identifying key for the projectiles.</typeparam>
public interface IDDDProjectileConfiguration<Key> : IDDDConfiguration<IDamageDistribution>
{
    protected string ConvertKey(Key k);

    sealed IDamageDistribution? GetFromKey(Key k)
    {
        return Get(ConvertKey(k));
    }

    sealed Maybe<IDamageDistribution> GetFromKeySafe(Key k)
    {
        return Maybe<IDamageDistribution>.Nullable(GetFromKey(k));
    }
}