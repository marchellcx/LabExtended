using HarmonyLib;

using LabApi.Events;
using LabApi.Features.Console;

using LabExtended.Core;

using NorthwoodLib.Pools;

namespace LabExtended.Patches.Fixes.LabAPI;

/// <summary>
/// Patches <see cref="LabEvent.Invoke"/> to invoke <see cref="Action"/> as well as <see cref="LabEventHandler"/>.
/// </summary>
public static class LabApiEventInvokeActionPatch
{
    [HarmonyPatch(typeof(LabEvent), nameof(LabEvent.Invoke))]
    private static bool Prefix(LabEvent __instance)
    {
        var list = ListPool<Delegate>.Shared.Rent();
        
        __instance.GetSortedHandlers(list);
        
        foreach (var target in list)
        {
            try
            {
                if (target is LabEventHandler labEventHandler)
                {
                    labEventHandler();
                }
                else if (target is Action action)
                {
                    action();
                }
                else
                {
                    target.DynamicInvoke();
                    
                    ApiLog.Warn("LabExtended", $"Unsupported delegate type &3{target.GetType()}&r (method &6{target.Method}&r in &6{target.Method.DeclaringType?.FullName ?? "null"}&r");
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
}