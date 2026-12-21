using System;
using System.IO;

using Microsoft.Xna.Framework.Graphics;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV;


internal static class Sprites
{
    internal static Texture2D?[] textures = new Texture2D?[3];
    internal static Texture2D WeaknessHit
    {
        get
        {
            return GetTexture(0);
        }
        private set
        {
            textures[0] = value;
        }
    }
    internal static Texture2D ResistanceHit
    {
        get
        {
            return GetTexture(1);
        }
        private set
        {
            textures[1] = value;
        }
    }
    internal static Texture2D ImmunityHit
    {
        get
        {
            return GetTexture(2);
        }
        private set
        {
            textures[2] = value;
        }
    }

    internal static void Reload(IModHelper helper)
    {
        WeaknessHit = LoadHitTexture(helper, "weakness");
        ResistanceHit = LoadHitTexture(helper, "resist");
        ImmunityHit = LoadHitTexture(helper, "immunity");
    }

    private static Texture2D LoadHitTexture(IModHelper helper, string kind)
    {
        return helper.ModContent.Load<Texture2D>(Path.Combine(DistinctDamageDescriptions.ModDirectory, "assets", "sprites", $"{kind}_shield.png"));
    }

    private static Texture2D GetTexture(int index)
    {
        return textures[index] ?? throw new InvalidOperationException("Accessing Mod sprite before it is initialized!");
    }
}