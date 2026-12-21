using System;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.Compat;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Config.Reader;
using DistinctDamageDescriptionsSDV.DamageCalculation;
using DistinctDamageDescriptionsSDV.Harmony;
using DistinctDamageDescriptionsSDV.Registries;

using HarmonyLib;

using Microsoft.Xna.Framework;

using StardewModdingAPI;

using StardewValley;
using StardewValley.Locations;
using StardewValley.Monsters;
using StardewValley.Objects;
using StardewValley.Projectiles;
using StardewValley.Tools;

namespace DistinctDamageDescriptionsSDV
{
    public class DistinctDamageDescriptions : Mod
    {
        private static readonly ISet<Type> PATCHED_DRAW_TOOLTIP_TYPES = new HashSet<Type>(), PATCHED_ALTER_TEXTBOX_TYPES = new HashSet<Type>();
        public static ModConfig Config { get; internal set; } = new ModConfig();
        private static Mod? InstanceSrc { get; set; } = null;
        private static string? DirectorySrc { get; set; } = null;
        public static Mod Instance
        {
            get
            {
                if(InstanceSrc is null)
                {
                    throw new InvalidOperationException("Attempting to access Mod instance before it has been initialized!");
                }
                return InstanceSrc;
            } 
            private set
            {
                InstanceSrc = value;
            } 
        }
        public static string ModDirectory
        {
            get
            {
                if(DirectorySrc is null)
                {
                    throw new InvalidOperationException("Attempting to access Mod Directory before the path was initialized!");
                }
                return DirectorySrc;
            }
            set
            {
                DirectorySrc = value;
            }
        }

        public override void Entry(IModHelper helper)
        {
            Instance = this;
            ModDirectory = helper.DirectoryPath;
            Logger.CreateLogger(Monitor);
            Config = helper.ReadConfig<ModConfig>() ?? new ModConfig();
            Sprites.Reload(helper);
            Sounds.Reload();
            DDDEffects.Register(helper);
            CompatManager.CheckCompat(helper);
            HarmonyLib.Harmony.DEBUG = Config.DebugHarmony;
            HarmonyLib.Harmony harmony = new(ModManifest.UniqueID);
            DDDRegistries.Init();
            DDDConfigurations.Init();
            CompatManager.Init(helper);
            DDDConfigLoader.ReadConfig();
            PatchTooltipMethods<Item, Tool>(harmony);
            PatchTooltipMethods<MeleeWeapon>(harmony);
            PatchTooltipMethods<Boots>(harmony);
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<Item>(nameof(Item.getExtraSpaceNeededForTooltipSpecialIcons)),
                postfix: new HarmonyMethod(typeof(AlterTextBoxSizePatcher<Item>.AlterItemTextBoxSizePatcher), nameof(AlterTextBoxSizePatcher<Item>.AlterItemTextBoxSizePatcher.AlterTextBoxSize))
            );
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<Farmer>(nameof(Farmer.takeDamage)),
                prefix: new HarmonyMethod(typeof(FarmerPatcher), nameof(FarmerPatcher.BeforeTakeDamage)),
                postfix: new HarmonyMethod(typeof(FarmerPatcher), nameof(FarmerPatcher.AfterTakeDamage)),
                transpiler: new HarmonyMethod(typeof(FarmerPatcher), nameof(FarmerPatcher.TakeDamageTranspiler))
            );
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<GameLocation>("performDamagePlayers"),
                transpiler: new HarmonyMethod(typeof(GameLocationPatcher), nameof(GameLocationPatcher.PerformDamagePlayersTranspiler))
            );
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<MineShaft>(nameof(MineShaft.enterMineShaft)),
                prefix: new HarmonyMethod(typeof(MineShaftPatcher), nameof(MineShaftPatcher.BeforeEnterMineShaft)),
                postfix: new HarmonyMethod(typeof(MineShaftPatcher), nameof(MineShaftPatcher.AfterEnterMineShaft)),
                transpiler: new HarmonyMethod(typeof(MineShaftPatcher), nameof(MineShaftPatcher.EnterMineShaftTranspiler))
            );
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<DinoMonster.BreathProjectile>(nameof(DinoMonster.BreathProjectile.Update)),
                transpiler: new HarmonyMethod(typeof(PepperRexBreathProjectilePatcher), nameof(PepperRexBreathProjectilePatcher.UpdateTranspiler))
            );
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<Projectile>("behaviorOnCollision"),
                transpiler: new HarmonyMethod(typeof(ProjectilePatcher), nameof(ProjectilePatcher.OnProjectileCollisionTranspiler))
            );
            harmony.Patch(
                original: DDDHarmonyUtils.GetMethodInfo<GameLocation>(nameof(GameLocation.damageMonster), new Type[] {typeof(Rectangle), typeof(int), typeof(int), typeof(bool), typeof(float), typeof(int), typeof(float), typeof(float), typeof(bool), typeof(Farmer), typeof(bool)}),
                transpiler: new HarmonyMethod(typeof(GameLocationPatcher), nameof(GameLocationPatcher.DamageMonsterTranspiler))
            );
            MonsterDamagePatcher.PatchAll(harmony);
            CompatManager.Patch(harmony);
        }

        private static void PatchTooltipMethods<T>(HarmonyLib.Harmony harmony) where T : Item {
            PatchTooltipMethods<T, T>(harmony);
        }

        private static void PatchTooltipMethods<DrawTooltipType, AlterTextBoxType>(HarmonyLib.Harmony harmony) where DrawTooltipType : Item where AlterTextBoxType : Item
        {
            Type drawType = typeof(DrawTooltipType), alterTextBoxType = typeof(AlterTextBoxType);
            if(!PATCHED_DRAW_TOOLTIP_TYPES.Contains(drawType))
            {
                harmony.Patch(
                    original: DDDHarmonyUtils.GetMethodInfo(drawType, nameof(ITooltipPatchable<DrawTooltipType>.drawTooltip)),
                    prefix: new HarmonyMethod(typeof(TooltipInfoPatcher<DrawTooltipType>), nameof(TooltipInfoPatcher<DrawTooltipType>.AddTooltipInfo))
                );
                PATCHED_DRAW_TOOLTIP_TYPES.Add(drawType);
            }
            if(!PATCHED_ALTER_TEXTBOX_TYPES.Contains(alterTextBoxType))
            {
                harmony.Patch(
                    original: DDDHarmonyUtils.GetMethodInfo(alterTextBoxType, nameof(ITooltipPatchable<AlterTextBoxType>.getExtraSpaceNeededForTooltipSpecialIcons)),
                    postfix: new HarmonyMethod(typeof(AlterTextBoxSizePatcher<AlterTextBoxType>), nameof(AlterTextBoxSizePatcher<AlterTextBoxType>.AlterTextBoxSize))
                );
                PATCHED_ALTER_TEXTBOX_TYPES.Add(alterTextBoxType);
                AlterTextBoxSizePatcher<Item>.AlterItemTextBoxSizePatcher.IgnoreType(alterTextBoxType);
            }
        }
    }
}