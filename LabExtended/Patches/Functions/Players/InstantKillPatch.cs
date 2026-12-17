using HarmonyLib;

using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;

using LabExtended.API;
using LabExtended.API.Containers;
using LabExtended.Core;
using LabExtended.Utilities;
using Mirror;
using PlayerRoles;
using PlayerRoles.FirstPersonControl;
using PlayerStatsSystem;

namespace LabExtended.Patches.Functions.Players;

/// <summary>
/// Implements the <see cref="SwitchContainer.HasInstantKill"/> toggle.
/// </summary>
public static class InstantKillPatch
{
    private static FastEvent<Action<ReferenceHub, DamageHandlerBase>> OnAnyPlayerDamaged { get; } =
        FastEvents.DefineEvent<Action<ReferenceHub, DamageHandlerBase>>(typeof(PlayerStats),
            nameof(PlayerStats.OnAnyPlayerDamaged));
    
    private static FastEvent<Action<DamageHandlerBase>> OnThisPlayerDamaged { get; } =
        FastEvents.DefineEvent<Action<DamageHandlerBase>>(typeof(PlayerStats),
            nameof(PlayerStats.OnThisPlayerDamaged));
    
    [HarmonyPatch(typeof(PlayerStats), nameof(PlayerStats.DealDamage))]
    private static bool Prefix(PlayerStats __instance, DamageHandlerBase handler, ref bool __result)
    {
        try
        {
            if (handler is not AttackerDamageHandler attackerDamageHandler
                || !ExPlayer.TryGet(attackerDamageHandler.Attacker.Hub, out var attacker)
                || !attacker.Toggles.HasInstantKill
                || (!attacker.Toggles.InstantKillIgnoresGodMode && __instance._hub.characterClassManager.GodMode))
                return true;

            if (__instance._hub.roleManager.CurrentRole is IDamageHandlerProcessingRole damageHandlerProcessingRole)
                handler = damageHandlerProcessingRole.ProcessDamageHandler(handler);

            var hurtingArgs = new PlayerHurtingEventArgs(attacker.ReferenceHub, __instance._hub, handler);

            PlayerEvents.OnHurting(hurtingArgs);

            if (!hurtingArgs.IsAllowed)
                return false;

            handler.ApplyDamage(__instance._hub);

            PlayerEvents.OnHurt(new(attacker.ReferenceHub, __instance._hub, handler));

            OnAnyPlayerDamaged.InvokeEvent(null, __instance._hub, handler);
            OnThisPlayerDamaged.InvokeEvent(null, handler);

            __instance._hurtTimestamp = NetworkTime.time;
            __instance.KillPlayer(handler);

            __result = true;
            return false;
        }
        catch (Exception ex)
        {
            ApiLog.Error("InstantKillPatch", ex);
            return true;
        }
    }
}