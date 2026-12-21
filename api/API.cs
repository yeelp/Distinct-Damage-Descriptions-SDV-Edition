namespace DistinctDamageDescriptionsSDV.API;
/// <summary>
/// Represents a damage type.

using System;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Config.Reader;
using DistinctDamageDescriptionsSDV.Lib;

using Microsoft.Xna.Framework;
/// </summary>
public interface IDDDDamageType : IComparable<IDDDDamageType>
{
    /// <summary>
    /// The designation of the damage type: Physical or Special. Used primarily for sorting.
    /// </summary>
    public enum Designation
    {
        Physical,
        Special
    }

    /// <summary>
    /// Get this damage type's name.
    /// </summary>
    /// <returns>The damage type's name.</returns>
    string GetName();

    /// <summary>
    /// Get the display name for this damage type.
    /// </summary>
    /// <returns>The name displayed on tooltips.</returns>
    string GetDisplayName();

    /// <summary>
    /// Get the color used for this damage type in tooltips.
    /// </summary>
    /// <returns>The Color used in tooltips.</returns>
    Color GetDisplayColour();

    /// <summary>
    /// Get the designation for this type. Whether it is physical or special, which is used for sorting.
    /// </summary>
    /// <returns></returns>
    Designation GetDesignation();

    IDamageDistribution GetBaseDistribution()
    {
        return new DamageDistribution(new Dictionary<IDDDDamageType, float>{
            {this, 1.0f}
        });
    }
}

/// <summary>
/// A Distribution is a collection of weighted types.
/// </summary>
public interface IDistribution : IEnumerable<KeyValuePair<IDDDDamageType, float>>
{
    /// <summary>
    /// Get the weight for a specific type.
    /// </summary>
    /// <param name="type">The type in question.</param>
    /// <returns>The weight for that type.</returns>
    float GetWeight(IDDDDamageType type);

    /// <summary>
    /// Get a set of categories that are weighted in this distribution.
    /// </summary>
    /// <returns>A set of all the types in this distribution.</returns>
    ISet<IDDDDamageType> GetCategories();

    /// <summary>
    /// Distribute an amount of damage across the weighted types.
    /// </summary>
    /// <param name="amount">The damage to distribute.</param>
    /// <returns>A dictionary mapping this distribution's types to the amount of distributed to that type.</returns>
    IDictionary<IDDDDamageType, float> Distribute(int amount);

    string ToString();
}

/// <summary>
/// A set of resistances attached to each farmer and monster.
/// </summary>
public interface IResistances
{
    /// <summary>
    /// Get the resistance for a particular type.
    /// </summary>
    /// <param name="type">The type in question.</param>
    /// <returns>The resistance this set of resistances has to this type.</returns>
    float GetResistance(IDDDDamageType type);

    /// <summary>
    /// Set the resistance to a particular type.
    /// </summary>
    /// <param name="type">The type to set the resistance for.</param>
    /// <param name="amount">The amount to set the resistance to.</param>
    void SetResistance(IDDDDamageType type, float amount);

    /// <summary>
    /// Checks if this resistances container has immunity to a particular type.
    /// </summary>
    /// <param name="type">The type in question.</param>
    /// <returns>True if this resistances container has immunity to this type.</returns>
    bool HasImmunity(IDDDDamageType type);

    /// <summary>
    /// Set immunity to this type.
    /// </summary>
    /// <param name="type">The type in question.</param>
    void SetImmunity(IDDDDamageType type);
}

/// <summary>
/// Armor resistances are a distribution for armor.
/// </summary>
public interface IArmorResistances : IDistribution
{
    /// <summary>
    /// Distribute armor among the types in this distribution.
    /// </summary>
    /// <param name="armor">armor (or defense) to distribute.</param>
    /// <returns>A dictionary that maps the damage types to the amount of defense to that type.</returns>
    sealed IDictionary<IDDDDamageType, float> DistributeArmor(int armor)
    {
        return Distribute(armor);
    }
}

/// <summary>
/// Damage distributions are a distribution of damage.
/// </summary>
public interface IDamageDistribution : IDistribution
{
    /// <summary>
    /// Distribute damage.
    /// </summary>
    /// <param name="damage">damage to distribute.</param>
    /// <returns>A dictionary that maps damage types to the amount of damage dealt of that type.</returns>
    sealed IDictionary<IDDDDamageType, float> DistributeDamage(int damage)
    {
        return Distribute(damage);
    }
}

/// <summary>
/// Predefined distributions are distributions that are specific to particular contexts
/// </summary>
public interface IPredefinedDistribution : IComparable<IPredefinedDistribution>
{
    /// <summary>
    /// Get the name of this predefined distribution
    /// </summary>
    /// <returns>The name of this predefined distribution</returns>
    string GetName();
    
    /// <summary>
    /// Is this predefined distribution enabled?
    /// </summary>
    /// <returns>True if enabled, false if not.</returns>
    bool IsEnabled();

    /// <summary>
    /// Get the damage distribution only if the context that caused the damage matches that this predefined distribution is looking for.
    /// </summary>
    /// <param name="context">The current damage context</param>
    /// <returns>The resulting damage distribution wrapped in a Maybe, or an empty Maybe if the context did not match.</returns>
    Maybe<IDamageDistribution> GetDamageDistribution(DamageContext context);

    /// <summary>
    /// Return the priority of this predefined distribution, which determines how early it is checked. Higher numbers are checked first.
    /// </summary>
    /// <returns>The priority of this distribution.</returns>
    int Priority();

    int IComparable<IPredefinedDistribution>.CompareTo(IPredefinedDistribution? other)
    {
        if(other == null)
        {
            return -1;
        }
        return -Priority().CompareTo(other.Priority());
    }

    internal Maybe<IDDDConfigReader> GetConfigReaderInstance();
}