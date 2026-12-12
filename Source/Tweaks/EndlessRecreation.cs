using HarmonyLib;
using RimWorld;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Endless recreation: idle colonists keep enjoying recreation instead of wandering around.
    /// Recreation is held just below full (<see cref="Cap"/>): above it, recreation gains almost
    /// nothing and falls quickly. So the need is never full, recreation jobs don't end early and
    /// idle colonists always look for recreation. The setting is read on every call, so the tweak
    /// takes effect immediately. Inspired by Endless Recreation by seobongzu.
    /// </summary>
    internal static class EndlessRecreation
    {
        /// <summary>Recreation level (fraction of the maximum) above which gain stops.</summary>
        public const float Cap = 0.875f;

        /// <summary>Above this level recreation falls faster, so it settles at <see cref="Cap"/>.</summary>
        private const float FastFallLevel = Cap + 0.01f;

        private const float GainFactorAboveCap = 0.001f;
        private const float FallFactorAboveCap = 10f;

        private static bool On => KeitetsuTweaksMod.Settings.endlessRecreation;

        [HarmonyPatch(typeof(Need_Joy), nameof(Need_Joy.GainJoy))]
        private static class GainJoy
        {
            private static void Prefix(Need_Joy __instance, ref float amount)
            {
                if (On && __instance.CurLevelPercentage >= Cap)
                {
                    amount *= GainFactorAboveCap;
                }
            }
        }

        [HarmonyPatch(typeof(Need_Joy), "FallPerInterval", MethodType.Getter)]
        private static class FallPerInterval
        {
            private static void Postfix(Need_Joy __instance, ref float __result)
            {
                if (On && __instance.CurLevelPercentage >= FastFallLevel)
                {
                    __result *= FallFactorAboveCap;
                }
            }
        }
    }
}
