using HarmonyLib;

using LabApi.Events.Arguments.Scp079Events;
using LabApi.Events.Handlers;

using LabExtended.API;
using LabExtended.Extensions;

using MapGeneration;

using Mirror;

using PlayerRoles.PlayableScps.Scp079;

namespace LabExtended.Patches.Functions.Scp079;

/// <summary>
/// Provides Harmony patches for processing SCP-079 Tesla gate ability commands.
/// </summary>
public static class Scp079TeslaAbilityPatch
{
    [HarmonyPatch(typeof(Scp079TeslaAbility), nameof(Scp079TeslaAbility.ServerProcessCmd))]
    private static bool Prefix(Scp079TeslaAbility __instance, NetworkReader reader)
    {
        if (!__instance.IsReady)
            return false;

        if (__instance.CurrentCamSync == null || !__instance.CurrentCamSync.TryGetCurrentCamera(out var cam))
            return false;

        if (!ExTeslaGate.Lookup.TryGetFirst(x => RoomUtils.CompareCoords(x.Value.Position, cam.Position), out var gate))
            return false;

        if (gate.Value.IsDisabled)
            return false;

        var usingTeslaArgs = new Scp079UsingTeslaEventArgs(__instance.Owner, gate.Value.Base);
        
        Scp079Events.OnUsingTesla(usingTeslaArgs);

        if (!usingTeslaArgs.IsAllowed)
            return false;
        
        __instance.RewardManager.MarkRoom(cam.Room);
        __instance.AuxManager.CurrentAux -= __instance._cost;

        gate.Value.Base.RpcInstantBurst(TeslaGate.TriggerReason.Scp079);

        __instance._nextUseTime = NetworkTime.time + __instance._cooldown;
        __instance.ServerSendRpc(false);
        
        Scp079Events.OnUsedTesla(new(__instance.Owner, gate.Value.Base));
        return false;
    }
}