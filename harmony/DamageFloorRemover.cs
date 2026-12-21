using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

using HarmonyLib;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal abstract class DamageFloorRemover
{
    private readonly string _name, _target;
    private readonly Type _type;
    private readonly Type[] _targetArgs;

    protected static readonly string TAKE_DAMAGE = "takeDamage";

    protected abstract string TranspilerMethodName { get; }

    protected DamageFloorRemover(Type type, string target, params Type[] methodArgs)
    {
        _type = type;
        _target = target;
        _targetArgs = methodArgs;
        _name = $"{type.Name}#{_target}";
    }

    internal void Patch(HarmonyLib.Harmony harmony)
    {
        Logger.GetInstance().Debug($"Patching {_name}...");
        harmony.Patch(
            original: DDDHarmonyUtils.GetMethodInfo(_type, _target, _targetArgs),
            transpiler: new HarmonyMethod(GetType(), TranspilerMethodName)
        );
    }

    internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, CodeMatch[] matches, ISet<OpCode> operandChecksFlags, int shift)
    {
        int startIndex = -1;
        int searchIndex = 0;
        List<CodeInstruction> codes = new(instructions);
        for(int i = 0; i < instructions.Count(); i++)
        {
            CodeInstruction instruction = codes[i];
            OpCode op = instruction.opcode;
            if(op == matches[searchIndex].opcode)
            {
                if(!operandChecksFlags.Contains(op) || instruction.operand == matches[searchIndex].operand) 
                {
                    startIndex = searchIndex++ == 0 ? i : startIndex;
                }
                else
                {
                    searchIndex = 0;
                }
                if(searchIndex == matches.Length)
                {
                    codes[startIndex + shift].opcode = OpCodes.Ldc_I4_0;
                    return codes.AsEnumerable();
                }
            }
            else
            {
                searchIndex = 0;
            }
        }
        throw new InvalidOperationException($"Reached end of #takeDamage without patching anything! Proposed start = {startIndex}");
    }
}