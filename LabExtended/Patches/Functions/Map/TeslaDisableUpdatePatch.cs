using HarmonyLib;

namespace LabExtended.Patches.Functions.Map;

/// <summary>
/// Provides a Harmony patch that disables Tesla gate update processing.
/// </summary>
public static class TeslaDisableUpdatePatch
{
    [HarmonyPatch(typeof(TeslaGateController), nameof(TeslaGateController.FixedUpdate))]
    private static bool Prefix() => false;
}