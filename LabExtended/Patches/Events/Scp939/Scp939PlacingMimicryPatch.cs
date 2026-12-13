using HarmonyLib;

using LabExtended.API;

using LabExtended.Events;
using LabExtended.Events.Scp939;

using Mirror;

using PlayerRoles.PlayableScps.Scp939.Mimicry;

using RelativePositioning;

namespace LabExtended.Patches.Events.Scp939;

/// <summary>
/// Provides Harmony patch logic for SCP-939 placing and removing mimicry points.
/// </summary>
/// <remarks>Handles permission checks and placement or removal events before updating the mimic point
/// state.</remarks>
public static class Scp939PlacingMimicryPatch
{
    [HarmonyPatch(typeof(MimicPointController), nameof(MimicPointController.ServerProcessCmd))]
    private static bool Prefix(MimicPointController __instance, NetworkReader reader)
    {
        if (!ExPlayer.TryGet(__instance.Owner, out var scp))
            return true;

        if (!scp.Toggles.CanUseMimicryAs939)
            return false;

        if (__instance.Active)
        {
            if (!ExScp939Events.OnRemovingMimicry(new(scp, __instance._syncPos, __instance._syncMessage)))
                return false;

            __instance._syncMessage = MimicPointController.RpcStateMsg.RemovedByUser;
            __instance.Active = false;
        }
        else
        {
            var placingArgs = new Scp939PlacingMimicryEventArgs(scp, new RelativePosition(__instance.CastRole.FpcModule.Position));

            if (!ExScp939Events.OnPlacingMimicry(placingArgs))
                return false;

            __instance._syncMessage = MimicPointController.RpcStateMsg.PlacedByUser;
            __instance._syncPos = placingArgs.Position;

            __instance.Active = true;
        }

        __instance.ServerSendRpc(true);
        return false;
    }
}