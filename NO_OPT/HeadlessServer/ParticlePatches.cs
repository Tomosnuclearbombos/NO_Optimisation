using Cysharp.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace NO_OPT.HeadlessServer;

internal sealed partial class HeadlessServerOptimisations
{
    [HarmonyPatch]
    private static class ParticlePatches
    {
        private static readonly ParticleEffectManager.PrefabEffect EmptyEffect = new(null, null);
        
        [HarmonyPatch(typeof(VaporEffect), nameof(VaporEffect.OnEnable))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool VaporEffectOnEnablePrefix(VaporEffect __instance)
        {
            __instance.enabled = false;
            return false;
        }
        
        [HarmonyPatch(typeof(TrailEmitter), nameof(TrailEmitter.OnEnable))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool TrailEmitterOnEnablePrefix(TrailEmitter __instance)
        {
            __instance.trailSystem?.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            __instance.enabled = false;
            return false;
        }
        
        [HarmonyPatch(typeof(Downwash), nameof(Downwash.Awake))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool DownwashAwakePrefix(Downwash __instance)
        {
            __instance.enabled = false;
            foreach (var system in __instance.GetComponentsInChildren<ParticleSystem>(true))
                system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (__instance.forceField != null)
                __instance.forceField.enabled = false;
            return false;
        }
        
        [HarmonyPatch(typeof(DownwashEffect), nameof(DownwashEffect.Start))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool DownwashEffectStartPrefix(DownwashEffect __instance)
        {
            __instance.enabled = false;
            return false;
        }
        
        [HarmonyPatch(typeof(ParticleEffectManager), nameof(ParticleEffectManager.GetPrefabEffect))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool GetPrefabEffectPrefix(ref ParticleEffectManager.PrefabEffect __result)
        {
            __result = EmptyEffect;
            return false;
        }
        
        [HarmonyPatch(typeof(DamageParticles), nameof(DamageParticles.Update))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool DamageParticlesUpdatePrefix(DamageParticles __instance)
        {
            if (__instance.snapToWater)
                __instance.transform.position = new Vector3(__instance.transform.position.x, Datum.LocalSeaY,
                    __instance.transform.position.z);
            return false;
        }
        
        // Takes the visuals off and lets the game's own Start and Update deal the damage
        [HarmonyPatch(typeof(Shockwave), nameof(Shockwave.Start))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static void ShockwaveStartPrefix(Shockwave __instance)
        {
            __instance.disruptClouds = false;
            if (__instance.vaporCloud != null)
                Object.Destroy(__instance.vaporCloud);
            if (__instance.groundDecal != null)
                Object.Destroy(__instance.groundDecal);
            __instance.vaporCloud = null;
            __instance.groundDecal = null;
            __instance.waterDecal = null;
        }
        
        [HarmonyPatch(typeof(MushroomCloud), nameof(MushroomCloud.Start))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool MushroomCloudStartPrefix(MushroomCloud __instance)
        {
            __instance.enabled = false;
            foreach (var system in __instance.GetComponentsInChildren<ParticleSystem>(true))
                system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (var forceField in __instance.GetComponentsInChildren<ParticleSystemForceField>(true))
                forceField.enabled = false;
            if (__instance.lensFlare != null)
                __instance.lensFlare.enabled = false;
            return false;
        }
        
        [HarmonyPatch(typeof(Gun), nameof(Gun.Awake))]
        [HarmonyPostfix]
        // ReSharper disable once InconsistentNaming
        private static void GunAwakePostfix(Gun __instance)
        {
            foreach (var particles in __instance.muzzleParticles)
                if (particles != null)
                    particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            __instance.muzzleParticles = [];
            __instance.ejectionTransform = null;
            // The sounds stay: since 0.35 an idle gun reads the first one before it goes to sleep
        }
        
        [HarmonyPatch(typeof(Missile), nameof(Missile.Awake))]
        [HarmonyPostfix]
        // ReSharper disable once InconsistentNaming
        private static void MissileAwakePostfix(Missile __instance)
        {
            __instance.flightSound = null;
            foreach (var motor in __instance.motors)
            {
                foreach (var particles in motor.particleSystems)
                    if (particles != null)
                        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                motor.particleSystems = [];
                motor.audioSources = [];
                motor.startupSource = null;
                foreach (var light in motor.lights)
                    if (light != null)
                        light.enabled = false;
                motor.lights = [];
                motor.trailEmitters = [];
            }
        }
        
        [HarmonyPatch(typeof(MissileLauncher), nameof(MissileLauncher.OnEnable))]
        [HarmonyPostfix]
        // ReSharper disable once InconsistentNaming
        private static void MissileLauncherOnEnablePostfix(MissileLauncher __instance)
        {
            if (__instance.launchParticles != null)
                __instance.launchParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            __instance.launchParticles = null;
            __instance.launchSound = null;
        }
        
        [HarmonyPatch(typeof(EscapeCapsule), nameof(EscapeCapsule.StartEjection))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static void EscapeCapsuleStartEjectionPrefix(EscapeCapsule __instance)
        {
            __instance.launchSystems = [];
        }
        
        [HarmonyPatch(typeof(FuelTank), nameof(FuelTank.PunctureTank))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool FuelTankPunctureTankPrefix(FuelTank __instance, float leakRate)
        {
            __instance.isLeaking = true;
            __instance.leakRate = Mathf.Clamp(leakRate, __instance.leakRate, __instance.maxLeakRate);
            return false;
        }
        
        [HarmonyPatch(typeof(SpecialFlareEjector), nameof(SpecialFlareEjector.EjectFlare))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        // ReSharper disable once InconsistentNaming
        private static bool SpecialFlareEjectorEjectFlarePrefix(ref UniTask __result)
        {
            __result = UniTask.CompletedTask;
            return false;
        }
    }
}
