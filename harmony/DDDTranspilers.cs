using System;
using System.Reflection;
using System.Reflection.Emit;

using DistinctDamageDescriptionsSDV.DamageCalculation;

using HarmonyLib;

using Microsoft.Xna.Framework;
using Netcode;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal static class DDDTranspilers
{
    private static readonly Type DAMAGE_PLAYERS_EVENT_ARG_TYPE = AccessTools.Inner(typeof(GameLocation), "DamagePlayersEventArg");
    private static readonly MethodInfo GET_NUMBER_OF_WORN_RINGS = DDDHarmonyUtils.GetMethodInfo<Farmer>(nameof(Farmer.getNumberOfWornRingsWithID));
    private static readonly MethodInfo FARMER_TAKE_DAMAGE_ORIGINAL = DDDHarmonyUtils.GetMethodInfo<Farmer>(nameof(Farmer.takeDamage));
    private static readonly MethodInfo PROJECTILE_COLLISION_WITH_MONSTER = DDDHarmonyUtils.GetMethodInfo<Projectile>(nameof(Projectile.behaviorOnCollisionWithMonster));
    private static readonly MethodInfo PROJECTILE_COLLISION_WITH_PLAYER = DDDHarmonyUtils.GetMethodInfo<Projectile>(nameof(Projectile.behaviorOnCollisionWithPlayer));
    private static readonly MethodInfo MONSTER_TAKE_DAMAGE = DDDHarmonyUtils.GetMethodInfo<Monster>(nameof(Monster.takeDamage), new Type[] {typeof(int), typeof(int), typeof(int), typeof(bool), typeof(double), typeof(Farmer)});
    private static readonly FieldInfo FARMER_HEALTH_FIELD = DDDHarmonyUtils.GetFieldInfo<Farmer>(nameof(Farmer.health));
    private static readonly FieldInfo DAMAGE_EVENT_IS_BOMB_FIELD = DDDHarmonyUtils.GetFieldInfo(DAMAGE_PLAYERS_EVENT_ARG_TYPE, "IsBomb");
    private static readonly FieldInfo VECTOR_X_FIELD = DDDHarmonyUtils.GetFieldInfo<Vector2>(nameof(Vector2.X));
    private static readonly FieldInfo VECTOR_Y_FIELD = DDDHarmonyUtils.GetFieldInfo<Vector2>(nameof(Vector2.Y));
    internal static class DDDTranspilerInstructions
    {
        internal static readonly CodeInstruction RECORD_DEFENSE = new(OpCodes.Call, SymbolExtensions.GetMethodInfo<int>((d) => CombatCalculations.SetDefense(d)));
        internal static readonly CodeInstruction COMPUTE_NEW_DEFENSE = new(OpCodes.Call, SymbolExtensions.GetMethodInfo(() => CombatCalculations.ComputeNewDefense()));
        internal static readonly CodeInstruction COMPUTE_NEW_DAMAGE = new(OpCodes.Call, SymbolExtensions.GetMethodInfo<int, int>((d) => CombatCalculations.CalculateNewDamage(d)));
        internal static readonly CodeInstruction HANDLE_FALL_DAMAGE = new(OpCodes.Call, SymbolExtensions.GetMethodInfo<int, int>((d) => MineShaftPatcher.HandleFallDamage(d)));
        internal static readonly CodeInstruction SET_BOMB_CONTEXT = new(OpCodes.Call, SymbolExtensions.GetMethodInfo<bool>((b) => GameLocationPatcher.SetBombFlag(b)));
        internal static readonly CodeInstruction SET_THORNS = new(OpCodes.Call, DDDHarmonyUtils.GetMethodInfo(typeof(FarmerPatcher), nameof(FarmerPatcher.SetThorns)));
        internal static readonly CodeInstruction SET_FIRE = new(OpCodes.Call, DDDHarmonyUtils.GetMethodInfo(typeof(PepperRexBreathProjectilePatcher), nameof(PepperRexBreathProjectilePatcher.SetFire)));
        internal static readonly CodeInstruction ADD_MONSTER_CALC = new(OpCodes.Call, DDDHarmonyUtils.GetMethodInfo(typeof(GameLocationPatcher), nameof(GameLocationPatcher.AddMonsterCalculation)));
        internal static readonly CodeInstruction ADD_PROJECTILE_CALC = new(OpCodes.Call, DDDHarmonyUtils.GetMethodInfo(typeof(ProjectilePatcher), nameof(ProjectilePatcher.AddProjectileCalculation)));
        internal static readonly CodeInstruction POP_CALC = new(OpCodes.Call, SymbolExtensions.GetMethodInfo(() => CombatCalculations.PopCalculation()));
    }

    internal static readonly DDDTranspiler FARMER_TAKE_DAMAGE = new("Farmer#takeDamage",
    new InjectionInfo() {InjectionName = "Set Thorns", InjectionPoint = InjectionPoint.AFTER, Matches = new CodeMatch[]
    {
        new((instruction) =>
        {
            if(instruction.opcode == OpCodes.Ldstr)
            {
                string? operand = instruction.operand as string;
                return operand?.Equals("839") ?? false;
            }
            return false;
        }),
        new(OpCodes.Call, GET_NUMBER_OF_WORN_RINGS),
        new(OpCodes.Stloc_S)
    }, InjectedInstructions = new CodeInstruction[] 
    {
        DDDTranspilerInstructions.SET_THORNS
    }}, 
    new InjectionInfo("SetDefense", InjectionPoint.AFTER, new CodeMatch[]
    {
        new(OpCodes.Call, FarmerPatcher.RUMBLE_TWO_FLOATS),
        new(OpCodes.Ldc_I4_1),
        new(OpCodes.Ldarg_1),
        new((instruction) =>
        {
            int? index = null;
            if(instruction.operand is LocalBuilder l && instruction.IsLdloc())
            {
                index = l.LocalIndex;
            }
            return (index ?? 0) == 4;
        }),
        new(OpCodes.Sub)
    }, new CodeInstruction[]
    {
        DDDTranspilerInstructions.RECORD_DEFENSE,
        DDDTranspilerInstructions.COMPUTE_NEW_DEFENSE
    }, -1),
    new InjectionInfo() {InjectionName = "ComputeDamage", InjectionPoint = InjectionPoint.AFTER, Matches = new CodeMatch[]
    {
        new(OpCodes.Ldarg_0),
        new(OpCodes.Ldfld, FARMER_HEALTH_FIELD),
        new(OpCodes.Ldarg_1)
    }, InjectedInstructions = new CodeInstruction[]
    {
        DDDTranspilerInstructions.COMPUTE_NEW_DAMAGE
    }});

    internal static readonly DDDTranspiler ENTER_MINE_SHAFT = new("MineShaft#enterMineShaft",
    new InjectionInfo("DoFallCalcs", InjectionPoint.AFTER, new CodeMatch[]
    {
        new(OpCodes.Ldfld, FARMER_HEALTH_FIELD),
        new(OpCodes.Ldloc_0),
        new(OpCodes.Ldc_I4_3),
        new(OpCodes.Mul),
        new(OpCodes.Sub)
    }, new CodeInstruction[]
    {
        DDDTranspilerInstructions.HANDLE_FALL_DAMAGE
    }, -1));

    internal static readonly DDDTranspiler PERFORM_DAMAGE_PLAYERS = new("GameLocation#performDamagePlayers",
    new InjectionInfo() {InjectionName = "Set Bomb", InjectionPoint = InjectionPoint.BEFORE, Matches = new CodeMatch[]
    {
        new(OpCodes.Callvirt, FARMER_TAKE_DAMAGE_ORIGINAL)
    }, InjectedInstructions = new CodeInstruction[]
    {
        new(OpCodes.Ldarg_1),
        new(OpCodes.Ldfld, DAMAGE_EVENT_IS_BOMB_FIELD),
        DDDTranspilerInstructions.SET_BOMB_CONTEXT,
    }});

    internal static readonly DDDTranspiler REX_FIRE_UPDATE = new("DinoMonster.BreathProjectile#Update",
    new InjectionInfo() {InjectionName = "Set Fire", InjectionPoint = InjectionPoint.BEFORE, Matches = new CodeMatch[]
    {
        new(OpCodes.Callvirt, FARMER_TAKE_DAMAGE_ORIGINAL)
    }, InjectedInstructions = new CodeInstruction[]
    {
        DDDTranspilerInstructions.SET_FIRE
    }});

    internal static readonly DDDTranspiler PROJECTILE_ON_COLLISION = new("Projectile#behaviourOnCollision",
    new InjectionInfo() {InjectionName = "Set Context Player Defender", InjectionPoint = InjectionPoint.BEFORE, Matches = new CodeMatch[]
    {
        new(OpCodes.Callvirt, PROJECTILE_COLLISION_WITH_PLAYER)
    }, InjectedInstructions = new CodeInstruction[]
    {
        new(OpCodes.Ldarg_0),
        new(OpCodes.Ldloc_1),
        DDDTranspilerInstructions.ADD_PROJECTILE_CALC
    }},
    new InjectionInfo() {InjectionName = "Set Context Monster Defender", InjectionPoint = InjectionPoint.BEFORE, Matches = new CodeMatch[]
    {
        new(OpCodes.Callvirt, PROJECTILE_COLLISION_WITH_MONSTER)
    }, InjectedInstructions = new CodeInstruction[]
    {
        new(OpCodes.Ldarg_0),
        new(OpCodes.Ldloc_2),
        DDDTranspilerInstructions.ADD_PROJECTILE_CALC   
    }});

    internal static readonly DDDTranspiler LOCATION_DAMAGE_MONSTER = new("GameLocation#damageMonster",
    new InjectionInfo() {InjectionName = "ComputeMonsterDamage", InjectionPoint = InjectionPoint.BEFORE, Matches = new CodeMatch[]
    {
        new(OpCodes.Ldloc_S),
        new(OpCodes.Ldloc_S),
        new(OpCodes.Ldfld, VECTOR_X_FIELD),
        new(OpCodes.Conv_I4),
        new(OpCodes.Ldloc_S, name: "trajectory"),
        new(OpCodes.Ldfld, VECTOR_Y_FIELD),
        new(OpCodes.Conv_I4),
        new(OpCodes.Ldarg_S, name: "isBomb"),
        new(OpCodes.Ldarg_S, name: "addedPrecision"),
        new(OpCodes.Conv_R8),
        new(OpCodes.Ldc_R8, 10.0),
        new(OpCodes.Div),
        new(OpCodes.Ldarg_S, name: "who"),
    }, InjectedInstructions = new CodeInstruction[]
    {
        new(OpCodes.Ldarg_S, 10),
        new(OpCodes.Ldloc_2),
        new(OpCodes.Ldarg_S, 4),
        DDDTranspilerInstructions.ADD_MONSTER_CALC,
        new(OpCodes.Ldloc_S, 9),
        DDDTranspilerInstructions.COMPUTE_NEW_DAMAGE,
        new(OpCodes.Stloc_S, 9)
    }},
    new InjectionInfo() {InjectionName = "Pop Monster Calculation", InjectionPoint = InjectionPoint.AFTER, Matches = new CodeMatch[]
    {
        new(OpCodes.Callvirt, MONSTER_TAKE_DAMAGE)
    }, InjectedInstructions = new CodeInstruction[]
    {
        DDDTranspilerInstructions.POP_CALC
    }});
}