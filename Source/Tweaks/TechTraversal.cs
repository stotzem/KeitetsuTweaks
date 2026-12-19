using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Profile;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Tech traversal: the colony's tech level grows with its research. Once enough of the
    /// research of its current level is done (<see cref="KeitetsuTweaksSettings.techTraversalPercentNeeded"/>),
    /// the colony moves up a level, between the lowest and highest level set. Research above the
    /// colony's level costs more per level (vanilla: 50 %, counted from industrial at most) and
    /// research below it can cost less. Options hide research above the colony's level or research
    /// that can't be started yet, and show the level and progress in the research window.
    ///
    /// The tech level is the player faction def's <c>techLevel</c>, which the game reads
    /// everywhere. It is recomputed when a game starts or loads, when a project is finished and
    /// when the settings are saved, and restored to the def's own value when the tweak is off or
    /// the game is left. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class TechTraversal
    {
        /// <summary>The highest level vanilla counts the cost increase from.</summary>
        private const TechLevel VanillaCostCap = TechLevel.Industrial;

        private const float MaxCostDecrease = 0.95f;

        private static readonly Dictionary<FactionDef, TechLevel> Original =
            DefDatabase<FactionDef>.AllDefs.Where(d => d.isPlayer).ToDictionary(d => d, d => d.techLevel);

        private static readonly AccessTools.FieldRef<MainTabWindow_Research, ResearchProjectDef> SelectedProject =
            AccessTools.FieldRefAccess<MainTabWindow_Research, ResearchProjectDef>("selectedProject");

        private static readonly AccessTools.FieldRef<MainTabWindow_Research, List<ResearchProjectDef>> CachedVisibleProjects =
            AccessTools.FieldRefAccess<MainTabWindow_Research, List<ResearchProjectDef>>("cachedVisibleResearchProjects");

        private static KeitetsuTweaksSettings Settings => KeitetsuTweaksMod.Settings;

        private static bool On => Settings.techTraversal;

        /// <summary>The selectable tech levels, from animal to archotech.</summary>
        public static TechLevel[] Levels { get; } =
            Enum.GetValues(typeof(TechLevel)).Cast<TechLevel>().Where(l => l != TechLevel.Undefined).ToArray();

        private static TechLevel Lowest => (TechLevel)Mathf.Min(Settings.techTraversalLowestLevel, Settings.techTraversalHighestLevel);

        private static TechLevel Highest => (TechLevel)Settings.techTraversalHighestLevel;

        /// <summary>Recomputes the colony's tech level, or restores it when the tweak is off.</summary>
        public static void Update()
        {
            Faction player = Current.Game?.World?.factionManager?.OfPlayer;
            if (player == null || !Original.TryGetValue(player.def, out TechLevel original))
            {
                return;
            }
            player.def.techLevel = On ? Compute(original) : original;
        }

        /// <summary>Restores every player faction def to its own tech level.</summary>
        public static void Restore()
        {
            foreach (KeyValuePair<FactionDef, TechLevel> entry in Original)
            {
                entry.Key.techLevel = entry.Value;
            }
        }

        private static TechLevel Compute(TechLevel original)
        {
            TechLevel level = Settings.techTraversalAlwaysLowest ? Lowest : (TechLevel)Mathf.Max((int)original, (int)Lowest);
            while (level < Highest)
            {
                Progress(level, out int done, out int total);
                if (total > 0 && done < total * Settings.techTraversalPercentNeeded)
                {
                    break;
                }
                level++;
            }
            return (TechLevel)Mathf.Min((int)level, (int)Highest);
        }

        /// <summary>How many of the counted projects of a level are finished.</summary>
        public static void Progress(TechLevel level, out int done, out int total)
        {
            done = 0;
            total = 0;
            HashSet<string> excluded = KeitetsuTweaksSettings.ParseList(Settings.techTraversalExcludedMods);
            foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
            {
                if (project.techLevel == level && Counts(project, excluded))
                {
                    total++;
                    if (project.IsFinished)
                    {
                        done++;
                    }
                }
            }
        }

        private static bool Counts(ResearchProjectDef project, HashSet<string> excluded)
        {
            if (project.knowledgeCategory != null || !Find.Storyteller.difficulty.AllowedBy(project.hideWhen))
            {
                return false;
            }
            if (Settings.techTraversalIgnoreTechprints && project.TechprintCount > 0)
            {
                return false;
            }
            ModContentPack mod = project.modContentPack;
            if (mod == null || mod.IsOfficialMod)
            {
                return true;
            }
            return !Settings.techTraversalOnlyOfficial && !excluded.Contains(mod.PackageIdPlayerFacing.ToLowerInvariant());
        }

        /// <summary>Mods (not the game or its DLCs) that add research, for the exclusion list.</summary>
        public static List<ModContentPack> ResearchMods() => DefDatabase<ResearchProjectDef>.AllDefsListForReading
            .Select(p => p.modContentPack)
            .Where(m => m != null && !m.IsOfficialMod)
            .Distinct()
            .OrderBy(m => m.Name)
            .ToList();

        [HarmonyPatch(typeof(Game), nameof(Game.FinalizeInit))]
        private static class GameFinalizeInit
        {
            private static void Postfix() => Update();
        }

        [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.FinishProject))]
        private static class FinishProject
        {
            private static void Postfix()
            {
                Update();
                // Let the research window pick up newly reachable projects.
                if (On && MainButtonDefOf.Research.TabWindow is MainTabWindow_Research window)
                {
                    CachedVisibleProjects(window) = null;
                }
            }
        }

        [HarmonyPatch(typeof(MemoryUtility), nameof(MemoryUtility.ClearAllMapsAndWorld))]
        private static class LeaveGame
        {
            private static void Postfix() => Restore();
        }

        /// <summary>
        /// Research cost factor: per level the colony is below the project, the cost rises by the
        /// set increase (vanilla counts from industrial at most; the tweak counts every level).
        /// Per level above it, the cost falls by the set decrease, to at most 95 % off.
        /// </summary>
        [HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostFactor))]
        private static class CostFactor
        {
            private static bool Prefix(ResearchProjectDef __instance, TechLevel researcherTechLevel, ref float __result)
            {
                if (!On || __instance.techLevel == TechLevel.Undefined)
                {
                    return true;
                }
                int levels = (int)__instance.techLevel - (int)researcherTechLevel;
                __result = levels >= 0
                    ? 1f + levels * Settings.techTraversalCostIncrease
                    : Mathf.Max(1f - MaxCostDecrease, 1f + levels * Settings.techTraversalCostDecrease);
                return false;
            }
        }

        /// <summary>Hides research above the colony's level or research that can't be started yet.</summary>
        [HarmonyPatch(typeof(MainTabWindow_Research), nameof(MainTabWindow_Research.VisibleResearchProjects), MethodType.Getter)]
        private static class VisibleResearchProjects
        {
            /// <summary>The cached list last filtered, so each new cache is filtered once.</summary>
            private static List<ResearchProjectDef> filtered;

            private static void Postfix(List<ResearchProjectDef> __result)
            {
                if (__result == filtered || !On || !(Settings.techTraversalHideHigherTech || Settings.techTraversalHideUnreachable))
                {
                    return;
                }
                filtered = __result;
                TechLevel level = Faction.OfPlayer.def.techLevel;
                __result.RemoveAll(p => !p.IsFinished && !Find.ResearchManager.IsCurrentProject(p) && p.knowledgeCategory == null
                    && ((Settings.techTraversalHideHigherTech && p.techLevel != TechLevel.Undefined && p.techLevel > level)
                        || (Settings.techTraversalHideUnreachable && !p.PrerequisitesCompleted)));
            }
        }

        /// <summary>Shows the colony's tech level and the progress on the selected project's level.</summary>
        [HarmonyPatch(typeof(MainTabWindow_Research), "DrawProjectPrimaryInfo")]
        private static class DrawProjectPrimaryInfo
        {
            private static void Postfix(MainTabWindow_Research __instance, Rect rect, ref float y)
            {
                ResearchProjectDef project = SelectedProject(__instance);
                if (!On || !Settings.techTraversalShowCounter || project == null
                    || project.techLevel == TechLevel.Undefined || project.knowledgeCategory != null)
                {
                    return;
                }
                Progress(project.techLevel, out int done, out int total);
                string text = "KeitetsuTweaks_TechTraversalCounter".Translate(
                    Faction.OfPlayer.def.techLevel.ToStringHuman().CapitalizeFirst(),
                    project.techLevel.ToStringHuman().CapitalizeFirst(),
                    done, total, Settings.techTraversalPercentNeeded.ToStringPercent());
                Widgets.Label(0f, ref y, rect.width, text);
                y += 10f;
            }
        }
    }
}
