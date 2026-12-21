using System;
using System.Collections.Generic;
using System.Linq;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV;

internal sealed class Logger
{
    private static readonly string LOGGER_PREFIX = $"[{ModConsts.MOD_NAME.ToUpper()}]";
    private static readonly string LOGGER_DEBUG_PREFIX = $"[{LOGGER_PREFIX[1..^1]} (DEBUG)]";
    private readonly IMonitor _monitor;

    private static Logger? _instance;

    private Logger(IMonitor monitor)
    {
        _monitor = monitor;
    }

    public static Logger GetInstance()
    {
        if(_instance is null)
        {
            throw new NullReferenceException("Getting Logger before it is created!");
        }
        return _instance;
    }

    public static void CreateLogger(IMonitor monitor)
    {
        _instance = new Logger(monitor);
    }

    public void Debug(string msg)
    {
        if(DistinctDamageDescriptions.Config.DebugMode)
        {
            _monitor.Log($"{LOGGER_DEBUG_PREFIX} {msg}", LogLevel.Debug);
        }
    }

    public void Info(string msg)
    {
        _monitor.Log($"{LOGGER_PREFIX} {msg}", LogLevel.Info);
    }

    public void Warn(string msg)
    {
        _monitor.Log($"{LOGGER_PREFIX} {msg}", LogLevel.Warn);
    }

    public void Err(string msg)
    {
        _monitor.Log($"{LOGGER_PREFIX} {msg}", LogLevel.Error);
    }

    public static string EnumerableToString<T>(IEnumerable<T> enumerable)
    {
        return $"[{string.Join(", ", enumerable.Select((elem) => elem == null ? "null" : elem.ToString()))}]";
    }
}