using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

using HarmonyLib;

using Netcode;

using StardewValley;
using StardewValley.Monsters;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal sealed class MonsterDamagePatcher : DamageFloorRemover
{
    private static readonly MethodInfo MATH_CALL_TWO_INTS = DDDHarmonyUtils.GetMethodInfo(typeof(Math), nameof(Math.Max), new Type[] {typeof(int), typeof(int)});
    private static readonly MethodInfo NET_INT_GET = DDDHarmonyUtils.GetMethodInfo<NetFieldBase<int, NetInt>>(typeof(NetFieldBase<int, NetInt>).GetProperty(nameof(NetFieldBase<int, NetInt>.Value))!.GetGetMethod()!.Name);
    private static readonly FieldInfo MONSTER_RESILIENCE_FIELD = DDDHarmonyUtils.GetFieldInfo<Monster>(nameof(Monster.resilience));
    private static readonly CodeMatch[] MAX_DAMAGE_CAP_CALLS =
    {
        new(OpCodes.Ldc_I4_1),
        new(OpCodes.Ldarg_1),
        new(OpCodes.Ldarg_0),
        new(OpCodes.Ldfld, MONSTER_RESILIENCE_FIELD),
        new(OpCodes.Callvirt, NET_INT_GET),
        new(OpCodes.Sub),
        new(OpCodes.Call, MATH_CALL_TWO_INTS)
    };

    private static readonly ISet<OpCode> OPERAND_CHECKS = new HashSet<OpCode>()
    {
        OpCodes.Ldfld,
        OpCodes.Callvirt,
        OpCodes.Call
    };

    protected override string TranspilerMethodName => nameof(TranspilerMonsterDamage);

    internal MonsterDamagePatcher(Type type) : base(type, TAKE_DAMAGE, typeof(int), typeof(int), typeof(int), typeof(bool), typeof(double), type == typeof(Monster) ? typeof(string) : typeof(Farmer))
    {
        if(!type.IsAssignableTo(typeof(Monster)))
        {
            throw new ArgumentException($"{type.Name} is not a Monster!");
        }
    }

    
    public static IEnumerable<CodeInstruction> TranspilerMonsterDamage(IEnumerable<CodeInstruction> instructions)
    {
        return Transpiler(instructions, MAX_DAMAGE_CAP_CALLS, OPERAND_CHECKS, 0);
    }

    internal static void PatchAll(HarmonyLib.Harmony harmony)
    {
        //all the types that override Monster#takeDamage(int, int, int, bool, double, Farmer) that doesn't call base
        //Monster included. These are the types that need to be patched. Monster needs to patch the #takeDamage(int, int, int, bool, double, string) instead
        new List<Type>()
        {
            typeof(AngryRoger),
            typeof(Bat),
            typeof(BigSlime),
            typeof(BlueSquid),
            typeof(Bug),
            typeof(Duggy),
            typeof(DwarvishSentry),
            typeof(Fly),
            typeof(Ghost),
            typeof(GreenSlime),
            typeof(Grub),
            typeof(Monster),
            typeof(Mummy),
            typeof(RockCrab),
            typeof(RockGolem),
            typeof(Serpent),
            typeof(ShadowGirl),
            typeof(ShadowGuy),
            typeof(ShadowShaman),
            typeof(SquidKid)
        }.Select((t) => new MonsterDamagePatcher(t)).Do((p) => p.Patch(harmony));
    }
}