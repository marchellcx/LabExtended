using HarmonyLib;

using LightContainmentZoneDecontamination;

namespace LabExtended.Patches.Fixes;

/// <summary>
/// Fixes the decontamination announcement being spammed.
/// </summary>
public static class DecontaminationSpamPatch
{
    [HarmonyPatch(typeof(DecontaminationController), nameof(DecontaminationController.UpdateCountdown))]
    private static bool Prefix(DecontaminationController __instance) => __instance.DecontaminationOverride is DecontaminationStatus.Countdown;
}