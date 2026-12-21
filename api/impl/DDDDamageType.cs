using System;
using Microsoft.Xna.Framework;
using StardewValley;

namespace DistinctDamageDescriptionsSDV.API.Impl;
internal sealed class DDDDamageType : IDDDDamageType
{
    private readonly string _name, _displayName;
    private readonly Color _color;
    private readonly IDDDDamageType.Designation _designation;

    public DDDDamageType(string name) : this(name, Game1.textColor.PackedValue, designation: IDDDDamageType.Designation.Physical) {}

    public DDDDamageType(string name, uint color, IDDDDamageType.Designation designation)
    {
        _name = name;
        _displayName = char.ToUpper(_name[0]).ToString() + name[1..];
        _designation = designation;
        _color = new(color);
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDisplayName()
    {
        return _displayName;
    }

    public Color GetDisplayColour()
    {
        return _color;
    }

    public IDDDDamageType.Designation GetDesignation()
    {
        return _designation;
    }

    public int CompareTo(IDDDDamageType? other)
    {
        if(other is null)
        {
            return -1;
        }
        int result = _designation.CompareTo(other.GetDesignation());
        if(result == 0)
        {
            return _displayName.CompareTo(other.GetDisplayName());
        }
        return result;
    }
}