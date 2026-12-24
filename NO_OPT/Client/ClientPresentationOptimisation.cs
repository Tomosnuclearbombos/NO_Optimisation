using HarmonyLib;
using NO_OPT.Modules;

namespace NO_OPT.Client;

[OptimisationModule(ModuleScope.Client, "--- Client ---", "1. Distant Unit Rendering Optimisation", true,
    "Stops drawing and animating planes, vehicles and ships past the Strategic Fidelity Distance. The unit you " +
    "follow and your targets are always drawn.")]
internal sealed class ClientPresentationOptimisation : OptimisationModule
{
    protected override void OnDisable()
    {
        ClientPresentationManager.RestoreAll();
    }
    
    [HarmonyPatch]
    private static class TurretPatches
    {
        // Stop animating turrets of sleeping units
        [HarmonyPatch(typeof(Turret), nameof(Turret.FixedUpdate))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool TurretFixedUpdatePrefix(Turret __instance)
        {
            var unit = __instance.GetAttachedUnit();
            if (unit == null || unit.IsServer || unit.LocalSim)
                return true;
            
            return !ClientPresentationManager.IsSleeping(unit);
        }
    }
    
    [HarmonyPatch]
    private static class PresentationPatches
    {
        [HarmonyPatch(typeof(CameraStateManager), nameof(CameraStateManager.LateUpdate))]
        [HarmonyPostfix]
        private static void CameraStateManagerLateUpdatePostfix()
        {
            ClientPresentationManager.Tick();
        }
        
        [HarmonyPatch(typeof(CameraStateManager), nameof(CameraStateManager.SetFollowingUnit))]
        [HarmonyPrefix]
        private static void CameraStateManagerSetFollowingUnitPrefix(Unit unit)
        {
            if (unit != null)
                ClientPresentationManager.Wake(unit);
        }
    }
}
