using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Infestation-blocking floors: infestations don't pick a cell with a floor built from stone or
    /// metal (stone tiles, flagstone, steel, silver or gold tiles, concrete ...). Hives can still
    /// spread onto such floors from an infestation nearby. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [HarmonyPatch(typeof(InfestationCellFinder), "GetScoreAt")]
    internal static class InfestationBlockingFloors
    {
        private static HashSet<TerrainDef> hardFloors;

        /// <summary>Floors whose costs include stony or metallic stuff (blocks, steel, silver ...).</summary>
        private static HashSet<TerrainDef> HardFloors => hardFloors ??= new HashSet<TerrainDef>(
            DefDatabase<TerrainDef>.AllDefs.Where(t => t.costList != null && t.costList.Any(c => IsHard(c.thingDef))));

        private static bool IsHard(ThingDef def) =>
            def?.stuffProps?.categories != null
            && (def.stuffProps.categories.Contains(StuffCategoryDefOf.Stony)
                || def.stuffProps.categories.Contains(StuffCategoryDefOf.Metallic));

        private static void Postfix(IntVec3 cell, Map map, ref float __result)
        {
            if (__result > 0f && KeitetsuTweaksMod.Settings.infestationBlockingFloors
                && HardFloors.Contains(map.terrainGrid.TerrainAt(cell)))
            {
                __result = 0f;
            }
        }
    }
}
