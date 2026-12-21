using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

using StardewValley;
using StardewValley.Audio;

namespace DistinctDamageDescriptionsSDV;

internal static class Sounds
{
    private static readonly Random PITCH_RNG = new();
    public readonly struct Sound
    {
        private readonly string _name;
        private readonly string _path;
        private readonly CueDefinition _def;

        internal Sound(string name)
        {
            _name = name;
            _path = Path.Combine(DistinctDamageDescriptions.ModDirectory, "assets", "sounds", $"{name}.wav");
            using FileStream stream = new(_path, FileMode.Open);
            SoundEffect effect = SoundEffect.FromStream(stream) ?? throw new FileLoadException($"Failed to load sound {_name} at {_path}.");
            _def = new()
            {
                name = _name,
                instanceLimit = 1,
                limitBehavior = CueDefinition.LimitBehavior.ReplaceOldest
            };
            _def.SetSound(effect, Game1.audioEngine.GetCategoryIndex("Sound"));
            Game1.soundBank.AddCue(_def);
        }

        public void PlaySound(GameLocation location, Vector2 pos, int pitch)
        {
            Logger.GetInstance().Debug($"Playing sound: {_name} at {pos} with pitch {pitch}");
            location.playSound(_name, pos, pitch);
        }

        public void PlaySound(GameLocation location, Vector2 pos)
        {
            PlaySound(location, pos, GetRandomPitch());
        }

        private static int GetRandomPitch()
        {
            return (int) (SoundsHelper.DefaultPitch * (0.8f + PITCH_RNG.NextDouble() * 3.0f));
        }
    }
    
    internal static Sound WeaknessHit;
    internal static Sound ResistanceHit; 
    internal static Sound HighResistHit;
    internal static Sound ImmunityHit;

    public static void Reload()
    {
        WeaknessHit = new("effective_squish");
        ResistanceHit = new("resist_ding");
        HighResistHit = new("high_resist_bong");
        ImmunityHit = new("immunity_tock");
    }
}
