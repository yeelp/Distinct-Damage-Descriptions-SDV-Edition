using System;
using System.Collections.Generic;
using System.Linq;

using DistinctDamageDescriptionsSDV.Lib;

using HarmonyLib;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using StardewModdingAPI;

using StardewValley;
using StardewValley.Extensions;

namespace DistinctDamageDescriptionsSDV.DamageCalculation;

public static class DDDEffects
{
    private sealed class ParticleInfo
    {
        private static readonly int LIFETIME_MAX = 45;
        private static readonly float DY = -1;
        private static readonly Random POS_RNG = new();
        private readonly Texture2D _texture;
        private Vector2 _pos;
        private int _lifetime = LIFETIME_MAX;

        internal ParticleInfo(Texture2D texture, Vector2 pos)
        {
            _texture = texture;
            pos.X += POS_RNG.Next(Game1.tileSize / 2) * (POS_RNG.NextBool() ? 1 : -1);
            pos.Y += POS_RNG.Next(Game1.tileSize / 2) * (POS_RNG.NextBool() ? 1 : -1);
            _pos = pos;
        }

        internal Texture2D GetTexture() => _texture;

        internal Vector2 GetPosition() => _pos;

        internal void Tick()
        {
            _lifetime--;
            _pos.Y += DY;
        }

        internal bool IsExpired()
        {
            return _lifetime <= 0;
        }

        public override string ToString()
        {
            return $"Particle({_texture.Name}, {_pos})";
        }
    }
    static readonly IList<ParticleInfo> SpriteList = new List<ParticleInfo>();
    internal static void PerformEffects(CombatCalculations.Calculation calc, int initialDamage, float finalDamage)
    {
        calc.Context.GetAttacker().IfPresent((attacker) => attacker.GetAsFarmer().IfPresent((farmer) =>
        {
            //TODO: Effects probably shouldn't play in instances where damage is reduced to 0 by other factors
            //(e.g miss Lava Lurker, Rock Crab hiding, etc.)
            if(!calc.Results.Any() || initialDamage == 0)
            {
                return;
            }
            float ratio = finalDamage / initialDamage;
            DamageContext.Participant defender = calc.Context.GetDefender();
            Vector2 fxPos = GetFromContext(defender, farmer, (c) => c.GetBoundingBox()).Center.ToVector2();
            fxPos.X -= Game1.viewport.X;
            fxPos.Y -= Game1.viewport.Y;
            Vector2 soundPos = GetFromContext(defender, farmer, (c) => c.Tile);
            //Enum.IsDefined check prevents wildcard pattern from being anything but weakness enum
            IEnumerable<CombatCalculations.Calculation.Result> filteredResults = calc.Results.Where(Enum.IsDefined);
            Logger.GetInstance().Debug($"Results: {Logger.EnumerableToString(filteredResults)}");
            filteredResults.Select((r) => new ParticleInfo(r switch
            {
                CombatCalculations.Calculation.Result.IMMUNITY => Sprites.ImmunityHit,
                CombatCalculations.Calculation.Result.RESISTANCE => Sprites.ResistanceHit,
                _ => Sprites.WeaknessHit
            }, fxPos)).Do((pi) => SpriteList.Add(pi));
            Logger.GetInstance().Debug($"Current Sprites: {Logger.EnumerableToString(SpriteList)}");
            (filteredResults.Min() switch
            {
                CombatCalculations.Calculation.Result.IMMUNITY => Sounds.ImmunityHit,
                CombatCalculations.Calculation.Result.RESISTANCE => ratio == 0 ? Sounds.HighResistHit : Sounds.ResistanceHit,
                _ => Sounds.WeaknessHit
            }).PlaySound(Game1.currentLocation, soundPos);
        }));
    }

    internal static void Register(IModHelper helper)
    {
        helper.Events.Display.RenderedWorld += (obj, args) =>
        {
            SpriteBatch batch = args.SpriteBatch;
            SpriteList.Do((info) => 
            {
                batch.Draw(info.GetTexture(), info.GetPosition(), null, Color.White, 0.0f, Vector2.Zero, Game1.pixelZoom/2, SpriteEffects.None, 1.1E-08F);
                info.Tick();
            });
            SpriteList.RemoveWhere((pi) => pi.IsExpired());
        };
    }

    private static T GetFromContext<T>(DamageContext.Participant defender, Farmer attacker, Func<Character, T> f)
    {
        return defender.GetAsMonster().Map(f).OrElseGet(() => f(attacker));
    }
}