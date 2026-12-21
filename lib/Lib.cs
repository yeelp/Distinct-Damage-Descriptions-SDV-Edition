using System;
using System.Data;
using System.Linq;

using StardewValley;
using StardewValley.Monsters;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.Lib;
public class Maybe<T> 
{
    private readonly T? val;

    private Maybe(T? val)
    {
        this.val = val;
    }

    private Maybe()
    {

    }

    public static Maybe<T> Nullable(T? val)
    {
        return new Maybe<T>(val);
    }

    public static Maybe<T> Is(T val)
    {
        if(val is null)
        {
            throw new NoNullAllowedException("Can't use null in Maybe.Is");    
        }
        return new Maybe<T>(val);
    }

    public static Maybe<T> Empty()
    {
        return new Maybe<T>();
    }

    public Maybe<V> Map<V>(Func<T, V> func)
    {
        if(val is not null)
        {
            return new Maybe<V>(func(val));
        }
        return Maybe<V>.Empty();
    }

    public Maybe<V> FlatMap<V>(Func<T, Maybe<V>> func)
    {
        if(val is not null)
        {
            return func(val);
        }
        return Maybe<V>.Empty();
    }

    public void IfPresent(Action<T> action)
    {
        if(val is not null)
        {
            action(val);
        }
    }

    public void IfAbsent(Action action)
    {
        if(val is null)
        {
            action();
        }
    }

    public bool IsPresent()
    {
        return val is not null;
    }

    public T Get()
    {
        if(val is null)
        {
            throw new NullReferenceException("Maybe is Null");
        }
        return val;
    }

    public T OrElse(T fallback)
    {
        if(val is null)
        {
            return fallback;
        }
        return val;
    }

    public T OrElseGet(Func<T> factory)
    {
        if(val is null)
        {
            return factory();
        }
        return val;
    }
}

public readonly struct DamageContext
{
    public sealed class Participant
    {

        public Participant(Farmer farmer, bool isAttacker)
        {
            IsAttacker = isAttacker;
            _Farmer = farmer;
        }

        public Participant(Monster monster, bool isAttacker)
        {
            IsAttacker = isAttacker;
            _Monster = monster;
        }

        public readonly bool IsAttacker;

        private readonly Farmer? _Farmer;

        private readonly Monster? _Monster;

        public Maybe<Farmer> GetAsFarmer()
        {
            return Maybe<Farmer>.Nullable(_Farmer);
        }

        public Maybe<Monster> GetAsMonster()
        {
            return Maybe<Monster>.Nullable(_Monster);
        }

        public bool IsFarmer()
        {
            return _Farmer is not null;
        }

        public static Participant CreateParticipant(Character c, bool attacker)
        {
            if(c is Monster monster)
            {
                return new(monster, attacker);
            }
            if(c is Farmer farmer)
            {
                return new(farmer, attacker);
            }
            throw new ArgumentException($"{(attacker ? "Attacker" : "Defender")} Character ({c.Name}) provided is not Monster or Farmer!");
        }

        public override string ToString()
        {
            return $"{_Farmer?.Name ?? _Monster?.Name ?? "NONE"}";
        }
    }

    public sealed class ProjectileContext
    {
        private readonly Projectile _Projectile;

        private readonly Participant _Shooter;

        private readonly bool _WasSlingshot;

        public ProjectileContext(Projectile p)
        {
            _Projectile = p;
            GameLocation location = Game1.currentLocation.projectiles.Contains(p) ? Game1.currentLocation : Game1.locations.First((l) => l.projectiles.Contains(p));
            _Shooter = Participant.CreateParticipant(p.theOneWhoFiredMe.Get(location), true);
            _WasSlingshot = _Shooter.IsFarmer();
        }

        public bool WasSlingshot()
        {
            return _WasSlingshot;
        }

        public Projectile GetProjectile()
        {
            return _Projectile;
        }

        public Participant GetShooter()
        {
            return _Shooter;
        }

        public override string ToString()
        {
            return $"Projectile {_Projectile.projectileID.Value} shot by {_Shooter}";
        }
    }

    DamageContext(Participant? attacker, Participant defender, ProjectileContext? projectile)
    {
        _Attacker = attacker;
        _Defender = defender;
        _ProjectileContext = projectile;
    }

    public DamageContext(Participant? attacker, Participant defender) : this(attacker, defender, null) {}

    public DamageContext(Participant defender) : this(null, defender, null) {}

    public DamageContext(ProjectileContext projectile, Participant defender) : this(projectile.GetShooter(), defender, projectile) {}

    private readonly Participant? _Attacker;

    private readonly Participant _Defender;

    private readonly ProjectileContext? _ProjectileContext;

    public Maybe<Participant> GetAttacker()
    {
        return Maybe<Participant>.Nullable(_Attacker);
    }

    public Participant GetDefender()
    {
        return _Defender;
    }

    public Maybe<ProjectileContext> GetProjectile()
    {
        return Maybe<ProjectileContext>.Nullable(_ProjectileContext);
    }
}

public enum EquipmentSlot
{
    SHIRT,
    PANTS,
    BOOTS
}

public static class EquipmentSlotExtensions
{
    public static string Name(this EquipmentSlot slot)
    {
        return slot switch
        {
            EquipmentSlot.SHIRT => "Shirt",
            EquipmentSlot.PANTS => "Pants",
            EquipmentSlot.BOOTS => "Boots",
            _ => throw new ArgumentException("Invalid Equipment Slot!")
        };
    }
}