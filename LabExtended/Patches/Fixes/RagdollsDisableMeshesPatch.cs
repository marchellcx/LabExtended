using HarmonyLib;

using PlayerRoles.Ragdolls;

using UnityEngine;

namespace LabExtended.Patches.Fixes;

/// <summary>
/// Prevents skinned mesh renderers from updating on the server.
/// </summary>
public static class RagdollsDisableMeshesPatch
{
    [HarmonyPatch(typeof(BasicRagdoll), nameof(BasicRagdoll.Start))]
    private static void Postfix(BasicRagdoll __instance)
    {
        foreach (var renderer in __instance.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }
    }
}