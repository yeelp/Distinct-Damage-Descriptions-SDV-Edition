using System;
using System.Collections.Generic;
using System.Linq;

using HarmonyLib;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal class DDDTranspiler
{
    private readonly IEnumerable<InjectionInfo> _Injections;

    private readonly string _name;

    public DDDTranspiler(string name, params InjectionInfo[] injections)
    {
        _Injections = new List<InjectionInfo>(injections);
        _name = name;
    }

    public IEnumerable<CodeInstruction> Inject(IEnumerable<CodeInstruction> instructions)
    {
        CodeMatcher matcher = new(instructions);
        int injections = 0;
        int totalInjections = _Injections.Count();
        foreach(InjectionInfo info in _Injections)
        {
            info.InjectInstructionsHere(info.InjectionPoint.InjectAt(info.GetToInjectionPoint(matcher).ThrowIfNotMatch($"Could not find entry point for {info.InjectionName} on {_name}!"), info.Shift));
            if(++injections < totalInjections)
            {
                matcher.Advance(1);
                if(matcher.IsInvalid)
                {
                    Logger.GetInstance().Err($"Invalid CodeMatcher position after injection: {info.InjectionName} on {_name}!");
                }
            }
        }
        IEnumerable<CodeInstruction> newInstructions = matcher.InstructionEnumeration();
        IDictionary<InjectionInfo, IEnumerable<CodeInstruction>> missedInstructions = _Injections.ToDictionary((i) => i, (i) => i.InjectedInstructions.Except(i.FindInjectedInstructions(newInstructions)));
        if(missedInstructions.Values.Any((e) => e.Any()))
        {
            Logger.GetInstance().Err($"Did not successfully add all injections to {_name}, missed instructions to follow.");
            missedInstructions.DoIf((e) => e.Value.Any(), (e) =>
            {
                Logger.GetInstance().Err($"For injection {e.Key.InjectionName}:");
                e.Value.Select((i) => i.ToString()).Do(Logger.GetInstance().Err);
            });
        }
        return newInstructions;
    }
}

enum InjectionPoint
{
    BEFORE,
    AFTER
}

public static class InjectionPointExtensions
{
    internal static CodeMatcher InjectAt(this InjectionPoint point, CodeMatcher matcher, int shift)
    {
        return matcher.Advance(shift + (int) point);
    }

    internal static CodeMatcher GetToInjectionPoint(this InjectionPoint point, CodeMatcher matcher, CodeMatch[] matches)
    {
        if(point == InjectionPoint.AFTER)
        {
            return matcher.MatchEndForward(matches);
        }
        return matcher.MatchStartForward(matches);
    }
}

internal readonly struct InjectionInfo
{   
    public readonly CodeMatch[] Matches { get; init; }
    public readonly CodeInstruction[] InjectedInstructions { get; init; }
    public readonly InjectionPoint InjectionPoint { get; init; }
    public readonly string InjectionName { get; init; }
    public readonly int Shift { get; init; } = 0;

    public InjectionInfo(string name, InjectionPoint at, CodeMatch[] matches, CodeInstruction[] injections, int shift = 0)
    {
        InjectionName = name;
        InjectionPoint = at;
        Matches = matches;
        InjectedInstructions = injections;
        Shift = shift;
    }

    internal readonly IEnumerable<CodeInstruction> FindInjectedInstructions(IEnumerable<CodeInstruction> instructions)
    {
        return InjectedInstructions.Where(instructions.Contains);
    }

    internal readonly CodeMatcher GetToInjectionPoint(CodeMatcher matcher)
    {
        return InjectionPoint.GetToInjectionPoint(matcher, Matches);
    }

    internal readonly CodeMatcher InjectInstructionsHere(CodeMatcher matcher)
    {
        return matcher.Insert(InjectedInstructions);
    }
}