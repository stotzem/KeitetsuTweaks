using System.Collections.Generic;
using RimWorld;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Table search radius: how far pawns walk to find a table for a meal. Sets
    /// <c>chairSearchRadius</c> of every food (anything ingestible for nutrition) to
    /// <see cref="KeitetsuTweaksSettings.tableSearchRadiusValue"/>. Applied at startup and whenever
    /// the settings are saved; turning it off restores the vanilla values kept here.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class TableSearchRadius
    {
        private static readonly Dictionary<IngestibleProperties, float> Original =
            new Dictionary<IngestibleProperties, float>();

        static TableSearchRadius()
        {
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
            {
                if (def.ingestible != null && def.ingestible.preferability != FoodPreferability.NeverForNutrition)
                {
                    Original[def.ingestible] = def.ingestible.chairSearchRadius;
                }
            }
            Apply();
        }

        public static void Apply()
        {
            KeitetsuTweaksSettings settings = KeitetsuTweaksMod.Settings;
            foreach (KeyValuePair<IngestibleProperties, float> entry in Original)
            {
                entry.Key.chairSearchRadius = settings.tableSearchRadius ? settings.tableSearchRadiusValue : entry.Value;
            }
        }
    }
}
