using System.Reflection;

using LabApi.Events;
using LabApi.Features.Console;
using LabApi.Loader;
using LabExtended.Core;
using LabExtended.Extensions;
using LabExtended.Utilities;
using NorthwoodLib.Pools;

namespace LabExtended.Patches.Fixes.LabAPI;

/// <summary>
/// Patches <see cref="LabEvent.Invoke"/> to invoke <see cref="Action"/> as well as <see cref="LabEventHandler"/>.
/// </summary>
public static class LabApiInvokeGenericActionPatch
{
    private static readonly MethodInfo replacementMethod = typeof(LabApiInvokeGenericActionPatch).FindMethod("Prefix");
    
    private static bool Prefix<T>(LabEvent<T> __instance, T args) where T : EventArgs
    {
        var list = ListPool<Delegate>.Shared.Rent();
        
        __instance.GetSortedHandlers(list);
        
        foreach (var target in list)
        {
            try
            {
                if (target is LabEventHandler<T> labEventHandler)
                {
                    labEventHandler(args);
                }
                else if (target is Action<T> action)
                {
                    action(args);
                }
                else
                {
                    target.DynamicInvoke(args);
                    
                    ApiLog.Warn("LabExtended", $"[&1{typeof(T).Name}&r] Unsupported delegate type &3{target.GetType()}&r (method &6{target.Method}&r in &6{target.Method.DeclaringType?.FullName ?? "null"}&r");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(LabEvent.FormatErrorMessage(target, ex));
            }
        }
        
        ListPool<Delegate>.Shared.Return(list);
        return false;
    }
    
    internal static void Initialize()
    {
        var types = new HashSet<Type>();
        var assemblies = new List<Assembly>();
        
        assemblies.Add(Assembly.GetExecutingAssembly());
        assemblies.Add(ReflectionUtils.LabApiAssembly);
        
        foreach (var kvp in PluginLoader.Plugins)
            assemblies.AddUnique(kvp.Value);

        foreach (var assembly in assemblies)
        {
            try
            {
                foreach (var type in assembly.GetTypes())
                {
                    try
                    {
                        if (type.IsSubclassOf(typeof(EventArgs)) && !type.IsGenericTypeDefinition)
                        {
                            types.Add(type);
                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }
            catch
            {
                // ignored
            }
        }

        ApiLog.Info("LabExtended", $"Patching &3{types.Count}&r replacement event types ..");

        foreach (var type in types)
        {
            try
            {
                var target = typeof(LabEvent<>).MakeGenericType(type).FindMethod("Invoke");
                var replacement = replacementMethod.MakeGenericMethod(type);

                if (ApiPatcher.Harmony.Patch(target, new(replacement)) != null)
                    ApiPatcher.labExPatchCountOffset++;
            }
            catch (Exception ex)
            {
                ApiLog.Warn("LabExtended", $"Failed to patch replacement for event &3{type}&r!:\n{ex}");
            }
        }
        
        types.Clear();
        assemblies.Clear();
    }
}