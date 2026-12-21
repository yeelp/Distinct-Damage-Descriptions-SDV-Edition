
using System;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.TooltipSystem;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using StardewValley;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal class AlterTextBoxSizePatcher<T> where T : Item
{
    public static void AlterTextBoxSize(ref SpriteFont font, ref int minWidth, ref int startingHeight, ref Point __result, ref T __instance)
    {
        TooltipTransformer.AlterTooltipTextBox(font, minWidth, startingHeight, ref __result, __instance);
    }

    internal class AlterItemTextBoxSizePatcher : AlterTextBoxSizePatcher<Item>
    {
        private static readonly ISet<Type> IGNORE_TYPES = new HashSet<Type>();
        new public static void AlterTextBoxSize(ref SpriteFont font, ref int minWidth, ref int startingHeight, ref Point __result, ref Item __instance)
        {
            if(!IGNORE_TYPES.Contains(__instance.GetType()))
            {
                AlterTextBoxSizePatcher<Item>.AlterTextBoxSize(ref font, ref minWidth, ref startingHeight, ref __result, ref __instance);
            }
        }

        public static void IgnoreType(Type t)
        {
            IGNORE_TYPES.Add(t);
        }
    }
}