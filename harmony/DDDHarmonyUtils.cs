using System;
using System.Reflection;
using HarmonyLib;

namespace DistinctDamageDescriptionsSDV.Harmony;

public static class DDDHarmonyUtils
{
    abstract class NotFoundException : Exception
    {
        internal NotFoundException(Type type, string targetType, string target) : base($"Could not find {targetType} {target} on {type}!") {}
    }
    class NoMethodFoundException : NotFoundException
    {
        internal NoMethodFoundException(Type type, string target) : base(type, "method", target) {}
    }
    class NoFieldFoundException : NotFoundException
    {
        internal NoFieldFoundException(Type type, string target) : base(type, "field", target) {}
    }

    private delegate T ExceptionFactory<T>(Type type, string target) where T : NotFoundException;

    private delegate T ReflectionRetriever<T>(Type type, string target, Type[]? parameters = null, Type[]? generics = null) where T : MemberInfo;

    public static MethodInfo GetMethodInfo<TSource>(string target, Type[]? parameters = null, Type[]? generics = null)
    {
        return GetMethodInfo(typeof(TSource), target, parameters, generics);
    }

    public static MethodInfo GetMethodInfo(Type type, string target, Type[]? parameters = null, Type[]? generics = null)
    {
        return Get(type, target, AccessTools.Method, (t, s) => new NoMethodFoundException(t, s), parameters, generics);
    }

    public static FieldInfo GetFieldInfo<TSource>(string target)
    {
        return GetFieldInfo(typeof(TSource), target);
    }

    public static FieldInfo GetFieldInfo(Type type, string target)
    {
        return Get(type, target, (t, s, _, _) => AccessTools.Field(t, s), (t, s) => new NoFieldFoundException(t, s));
    }

    private static TInfo Get<TInfo, TException>(Type type, string target, ReflectionRetriever<TInfo> retriever, ExceptionFactory<TException> exceptionFactory, Type[]? parameters = null, Type[]? generics = null) where TInfo : MemberInfo where TException : NotFoundException
    {   return retriever(type, target, parameters, generics) ?? throw exceptionFactory(type, target);
        
    }
}