using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Raid strategies: switched-off strategies (sieges, sappers, breachers, drop pods ...) are
    /// never chosen for a raid. A faction that could only use switched-off strategies doesn't raid.
    /// Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [HarmonyPatch]
    internal static class RaidStrategies
    {
        /// <summary>
        /// The base method and every override, since some overrides (mechanoid sieges, also in
        /// mods) don't call the base method.
        /// </summary>
        private static IEnumerable<MethodBase> TargetMethods() =>
            new[] { typeof(RaidStrategyWorker) }.Concat(typeof(RaidStrategyWorker).AllSubclasses())
                .Select(t => AccessTools.DeclaredMethod(t, nameof(RaidStrategyWorker.CanUseWith)))
                .Where(m => m != null && !m.IsAbstract);

        private static HashSet<string> disabled;
        private static string disabledSource;

        /// <summary>The defNames from <see cref="KeitetsuTweaksSettings.disabledRaidStrategies"/>.</summary>
        public static HashSet<string> Disabled
        {
            get
            {
                string source = KeitetsuTweaksMod.Settings.disabledRaidStrategies;
                if (disabled == null || source != disabledSource)
                {
                    disabled = KeitetsuTweaksSettings.ParseList(source);
                    disabledSource = source;
                }
                return disabled;
            }
        }

        private static void Postfix(RaidStrategyWorker __instance, ref bool __result)
        {
            if (__result && KeitetsuTweaksMod.Settings.raidStrategies && Disabled.Contains(__instance.def.defName))
            {
                __result = false;
            }
        }
    }
}
