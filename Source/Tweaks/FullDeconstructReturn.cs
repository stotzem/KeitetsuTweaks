using System.Collections.Generic;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Full deconstruct return: deconstructing a building or floor returns all the resources it
    /// cost instead of half. Sets <c>resourcesFractionWhenDeconstructed</c> to 1 wherever it is
    /// between 0 and 1. Applied at startup and whenever the settings are saved; turning it off
    /// restores the vanilla values kept here. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class FullDeconstructReturn
    {
        private static readonly Dictionary<BuildableDef, float> Original = new Dictionary<BuildableDef, float>();

        static FullDeconstructReturn()
        {
            foreach (BuildableDef def in DefDatabase<ThingDef>.AllDefs)
            {
                Remember(def);
            }
            foreach (BuildableDef def in DefDatabase<TerrainDef>.AllDefs)
            {
                Remember(def);
            }
            Apply();
        }

        private static void Remember(BuildableDef def)
        {
            if (def.resourcesFractionWhenDeconstructed > 0f && def.resourcesFractionWhenDeconstructed < 1f)
            {
                Original[def] = def.resourcesFractionWhenDeconstructed;
            }
        }

        public static void Apply()
        {
            bool on = KeitetsuTweaksMod.Settings.fullDeconstructReturn;
            foreach (KeyValuePair<BuildableDef, float> entry in Original)
            {
                entry.Key.resourcesFractionWhenDeconstructed = on ? 1f : entry.Value;
            }
        }
    }
}
