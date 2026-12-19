using HarmonyLib;
using RimWorld;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Dynamic population: the colony sizes at which the storyteller considers the population
    /// critically low, low, typical, high, critically high and maximum. The storyteller's population
    /// curve is replaced by one with the same intents (8, 2, 1, 0.35, 0, -1, as in vanilla) at these
    /// sizes, for every storyteller. The intent decides how often people join, so the curve
    /// controls how large the colony tends to grow. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [HarmonyPatch(typeof(StorytellerUtilityPopulation), "CalculatePopulationIntent")]
    internal static class DynamicPopulation
    {
        private static readonly float[] Intents = { 8f, 2f, 1f, 0.35f, 0f, -1f };

        private static SimpleCurve curve;
        private static string curveKey;

        private static void Prefix(StorytellerDef def, out SimpleCurve __state)
        {
            __state = null;
            if (!KeitetsuTweaksMod.Settings.dynamicPopulation || def.populationIntentFactorFromPopCurve == null)
            {
                return;
            }
            // Swapped in for this call only, so the def itself stays untouched.
            __state = def.populationIntentFactorFromPopCurve;
            def.populationIntentFactorFromPopCurve = Curve();
        }

        private static void Postfix(StorytellerDef def, SimpleCurve __state)
        {
            if (__state != null)
            {
                def.populationIntentFactorFromPopCurve = __state;
            }
        }

        private static SimpleCurve Curve()
        {
            int[] sizes = Sizes(KeitetsuTweaksMod.Settings);
            string key = string.Join(",", sizes);
            if (curve == null || key != curveKey)
            {
                curve = new SimpleCurve();
                for (int i = 0; i < sizes.Length; i++)
                {
                    curve.Add(new CurvePoint(sizes[i], Intents[i]));
                }
                curveKey = key;
            }
            return curve;
        }

        /// <summary>The six sizes, each at least one above the one before.</summary>
        public static int[] Sizes(KeitetsuTweaksSettings s)
        {
            int[] sizes =
            {
                s.populationCriticallyLow, s.populationLow, s.populationTypical,
                s.populationHigh, s.populationCriticallyHigh, s.populationMaximum,
            };
            for (int i = 1; i < sizes.Length; i++)
            {
                if (sizes[i] <= sizes[i - 1])
                {
                    sizes[i] = sizes[i - 1] + 1;
                }
            }
            return sizes;
        }
    }
}
