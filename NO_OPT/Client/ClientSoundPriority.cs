using System.Runtime.CompilerServices;
using HarmonyLib;
using NO_OPT.Modules;
using UnityEngine;

namespace NO_OPT.Client;

// When more sounds want to play than there is room for, Unity drops the ones with the lowest priority first. The game
// gives a far engine the same priority as a near one; this lowers it with distance.
[OptimisationModule(ModuleScope.Client, "--- Client - Sound ---", "Nearest Sounds First", true,
    "When sounds are dropped, drop the distant ones first.")]
internal sealed class ClientSoundPriority : OptimisationModule
{
    private sealed class Sounds
    {
        internal AudioSource[] Sources = [];
        internal int[] Priority = [];
        internal ClientActivityTier Tier;
    }

    private static ConditionalWeakTable<Unit, Sounds> _known = new();
    private static int _index;

    protected override void Configure()
    {
    }

    protected override void OnDisable()
    {
        var units = UnitRegistry.allUnits;
        if (units != null)
            foreach (var unit in units)
                if (unit != null && _known.TryGetValue(unit, out var sounds))
                    Set(sounds, ClientActivityTier.Full);
        _known = new();
    }

    private static void Set(Sounds sounds, ClientActivityTier tier)
    {
        if (sounds.Tier == tier)
            return;
        for (var i = 0; i < sounds.Sources.Length; i++)
            if (sounds.Sources[i] != null)
                sounds.Sources[i].priority = Mathf.Min(255, sounds.Priority[i] + 32 * (int)tier);
        sounds.Tier = tier;
    }

    private static Sounds Create(Unit unit)
    {
        var sources = unit.GetComponentsInChildren<AudioSource>(true);
        var priority = new int[sources.Length];
        for (var i = 0; i < sources.Length; i++)
            priority[i] = sources[i].priority;
        return new Sounds { Sources = sources, Priority = priority };
    }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(CameraStateManager), nameof(CameraStateManager.LateUpdate))]
        [HarmonyPostfix]
        private static void Sweep()
        {
            var units = UnitRegistry.allUnits;
            if (units == null || units.Count == 0 || !Adaptive.TryCamera(out var camera))
                return;
            for (var n = Mathf.Min(8, units.Count); n > 0; n--)
            {
                if (_index >= units.Count)
                    _index = 0;
                var unit = units[_index++];
                if (unit == null || GameManager.IsLocalAircraft(unit))
                    continue;
                Set(_known.GetValue(unit, Create), ClientActivity.GetTier(unit.transform.position, camera));
            }
        }
    }
}
