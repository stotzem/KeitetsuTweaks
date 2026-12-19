using System;
using System.Collections.Generic;
using System.Linq;
using KeitetsuTweaks.Tweaks;
using RimWorld;
using UnityEngine;
using Verse;

namespace KeitetsuTweaks
{
    /// <summary>
    /// The mod settings page: main tabs for groups of sections, sub-tabs for the sections, each
    /// with a short description (<c>KeitetsuTweaks_Group_&lt;key&gt;_Desc</c>,
    /// <c>KeitetsuTweaks_Section_&lt;key&gt;_Desc</c>) and a scrollable list of controls. Each
    /// control reads its label from the Keyed string <c>KeitetsuTweaks_&lt;field&gt;</c> and shows
    /// <c>KeitetsuTweaks_&lt;field&gt;_Desc</c> below it. Options that need a restart get a "*".
    /// </summary>
    internal static class SettingsWindow
    {
        private const float HeaderHeight = 64f;
        private const float IndentWidth = 24f;
        private const float Margin = 10f;
        private const float DescriptionGap = 8f;

        /// <summary>A section tab: its key (the Keyed string KeitetsuTweaks_Section_&lt;key&gt;) and its controls.</summary>
        private sealed class Section
        {
            public readonly string Key;
            public readonly Action<Listing_Standard, KeitetsuTweaksSettings> Draw;

            public Section(string key, Action<Listing_Standard, KeitetsuTweaksSettings> draw)
            {
                Key = key;
                Draw = draw;
            }
        }

        /// <summary>A main tab (the Keyed string KeitetsuTweaks_Group_&lt;key&gt;) with its sections as sub-tabs.</summary>
        private sealed class Group
        {
            public readonly string Key;
            public readonly List<Section> Sections = new List<Section>();

            public Group(string key) => Key = key;

            public Group Add(Section section)
            {
                Sections.Add(section);
                return this;
            }
        }

        // The selected tabs are kept for the game session only. Each group remembers its sub-tab.
        private static string selectedGroup;
        private static readonly Dictionary<string, string> selectedSection = new Dictionary<string, string>();
        private static Vector2 scrollPosition;
        private static float viewHeight = 2000f;

        public static void Draw(Rect inRect, KeitetsuTweaksSettings s, string startupSignature)
        {
            DrawHeader(new Rect(inRect.x, inRect.y, inRect.width, HeaderHeight), s, startupSignature);

            List<Group> groups = VisibleGroups();
            Group group = groups.Find(g => g.Key == selectedGroup) ?? groups[0];
            selectedGroup = group.Key;
            selectedSection.TryGetValue(group.Key, out string sectionKey);
            Section section = group.Sections.Find(t => t.Key == sectionKey) ?? group.Sections[0];
            selectedSection[group.Key] = section.Key;

            // Main tabs on an outer box; inside it, the sub-tabs on an inner box with the controls.
            float top = inRect.y + HeaderHeight + TabDrawer.TabHeight;
            var outerRect = new Rect(inRect.x, top, inRect.width, inRect.yMax - top);
            Widgets.DrawMenuSection(outerRect);
            var mainTabs = groups.ConvertAll(g => new TabRecord(("KeitetsuTweaks_Group_" + g.Key).Translate(), () =>
            {
                selectedGroup = g.Key;
                scrollPosition = Vector2.zero;
            }, g == group));
            TabDrawer.DrawTabs(outerRect, mainTabs);

            var innerRect = outerRect.ContractedBy(Margin);
            innerRect.yMin += Description(innerRect, "KeitetsuTweaks_Group_" + group.Key) + Margin + TabDrawer.TabHeight;
            Widgets.DrawMenuSection(innerRect);
            var subTabs = group.Sections.ConvertAll(t => new TabRecord(("KeitetsuTweaks_Section_" + t.Key).Translate(), () =>
            {
                selectedSection[group.Key] = t.Key;
                scrollPosition = Vector2.zero;
            }, t == section));
            TabDrawer.DrawTabs(innerRect, subTabs);

            var outRect = innerRect.ContractedBy(Margin);
            outRect.yMin += Description(outRect, "KeitetsuTweaks_Section_" + section.Key) + Margin;
            var viewRect = new Rect(0f, 0f, outRect.width - 16f, viewHeight);
            Widgets.BeginScrollView(outRect, ref scrollPosition, viewRect);
            // One column of unlimited height: if the listing were limited to viewRect, content
            // taller than the last measured height would wrap into a new, off-screen column.
            var l = new Listing_Standard { maxOneColumn = true };
            l.Begin(new Rect(viewRect.x, viewRect.y, viewRect.width, 100000f));
            section.Draw(l, s);
            viewHeight = l.CurHeight + 12f;
            l.End();
            Widgets.EndScrollView();
        }

        /// <summary>The main tabs and their sections in display order; DLC sections only when the DLC is active.</summary>
        private static List<Group> VisibleGroups()
        {
            var groups = new List<Group>
            {
                new Group("Colony")
                    .Add(new Section("ItemsAndFood", ItemsAndFood))
                    .Add(new Section("Buildings", Buildings))
                    .Add(new Section("RoomsAndFilth", RoomsAndFilth))
                    .Add(new Section("Research", Research)),
                new Group("People")
                    .Add(new Section("Colonists", Colonists))
                    .Add(new Section("Apparel", Apparel)),
                new Group("World")
                    .Add(new Section("PlantsAndTrees", PlantsAndTrees))
                    .Add(new Section("StorytellerAndQuests", StorytellerAndQuests)),
            };
            var dlcs = new Group("DLCs");
            if (ModsConfig.RoyaltyActive) dlcs.Add(new Section("Royalty", Royalty));
            if (ModsConfig.IdeologyActive) dlcs.Add(new Section("Ideology", Ideology));
            if (ModsConfig.BiotechActive) dlcs.Add(new Section("Biotech", Biotech));
            if (ModsConfig.AnomalyActive) dlcs.Add(new Section("Anomaly", Anomaly));
            if (ModsConfig.OdysseyActive) dlcs.Add(new Section("Odyssey", Odyssey));
            if (dlcs.Sections.Count > 0) groups.Add(dlcs);
            return groups;
        }

        private static void ItemsAndFood(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.stackableChunks), ref s.stackableChunks);
            if (s.stackableChunks)
            {
                IntSlider(l, nameof(s.chunkStackLimit), ref s.chunkStackLimit, 2, 75);
            }
            Check(l, nameof(s.insectJellyIsntAMeal), ref s.insectJellyIsntAMeal);
            Check(l, nameof(s.lessDesirableLongTermFood), ref s.lessDesirableLongTermFood);
            Check(l, nameof(s.tableSearchRadius), ref s.tableSearchRadius);
            if (s.tableSearchRadius)
            {
                IntSlider(l, nameof(s.tableSearchRadiusValue), ref s.tableSearchRadiusValue, 10, 150);
            }
            Check(l, nameof(s.hayDoesntNeedCooling), ref s.hayDoesntNeedCooling);
            Check(l, nameof(s.prettyPreciousMetals), ref s.prettyPreciousMetals);
            Check(l, nameof(s.strongerSteel), ref s.strongerSteel);
        }

        private static void Buildings(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.noDefaultStorageSettings), ref s.noDefaultStorageSettings);
            Check(l, nameof(s.alwaysRefuelTurrets), ref s.alwaysRefuelTurrets);
            Check(l, nameof(s.increasedLinkablesRange), ref s.increasedLinkablesRange);
            if (s.increasedLinkablesRange)
            {
                IntSlider(l, nameof(s.linkablesRange), ref s.linkablesRange, 10, 100);
            }
            Check(l, nameof(s.sterileTilesArentUgly), ref s.sterileTilesArentUgly);
            Check(l, nameof(s.fullDeconstructReturn), ref s.fullDeconstructReturn);
            Check(l, nameof(s.noBreakdowns), ref s.noBreakdowns);
            Check(l, nameof(s.minifiableCryptosleepCaskets), ref s.minifiableCryptosleepCaskets);
            Check(l, nameof(s.lagFreeLamps), ref s.lagFreeLamps);
            Check(l, nameof(s.ancientDeconstruction), ref s.ancientDeconstruction);
            if (s.ancientDeconstruction)
            {
                SubCheck(l, nameof(s.ancientDeconstructionMaterials), ref s.ancientDeconstructionMaterials);
            }
        }

        private static void Research(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.techTraversal), ref s.techTraversal);
            if (!s.techTraversal)
            {
                return;
            }
            SubCheck(l, nameof(s.techTraversalAlwaysLowest), ref s.techTraversalAlwaysLowest);
            LevelSlider(l, nameof(s.techTraversalLowestLevel), ref s.techTraversalLowestLevel);
            LevelSlider(l, nameof(s.techTraversalHighestLevel), ref s.techTraversalHighestLevel);
            PercentSlider(l, nameof(s.techTraversalPercentNeeded), ref s.techTraversalPercentNeeded, 0.05f, 1f, indent: true);
            PercentSlider(l, nameof(s.techTraversalCostIncrease), ref s.techTraversalCostIncrease, 0f, 2f, indent: true);
            PercentSlider(l, nameof(s.techTraversalCostDecrease), ref s.techTraversalCostDecrease, 0f, 0.5f, indent: true);
            SubCheck(l, nameof(s.techTraversalShowCounter), ref s.techTraversalShowCounter);
            SubCheck(l, nameof(s.techTraversalHideHigherTech), ref s.techTraversalHideHigherTech);
            SubCheck(l, nameof(s.techTraversalHideUnreachable), ref s.techTraversalHideUnreachable);
            SubCheck(l, nameof(s.techTraversalIgnoreTechprints), ref s.techTraversalIgnoreTechprints);
            SubCheck(l, nameof(s.techTraversalOnlyOfficial), ref s.techTraversalOnlyOfficial);
            if (!s.techTraversalOnlyOfficial)
            {
                ExcludedModsList(l, s);
            }
        }

        private static void RoomsAndFilth(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            PercentSlider(l, nameof(s.roomStatThresholds), ref s.roomStatThresholds, 0.25f, 1f);
            PercentSlider(l, nameof(s.roomSpaceThresholds), ref s.roomSpaceThresholds, 0.25f, 1f);
            Check(l, nameof(s.filthVanishes), ref s.filthVanishes);
        }

        private static void Colonists(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.noDebuffForBanishing), ref s.noDebuffForBanishing);
            Check(l, nameof(s.endlessRecreation), ref s.endlessRecreation);
            Check(l, nameof(s.dontGenerateRelations), ref s.dontGenerateRelations);
            Check(l, nameof(s.dontPackFood), ref s.dontPackFood);
            Check(l, nameof(s.insultingSpreeNerf), ref s.insultingSpreeNerf);
            Check(l, nameof(s.lowerPrisonerExpectations), ref s.lowerPrisonerExpectations);
            Check(l, nameof(s.skilledStonecutting), ref s.skilledStonecutting);
        }

        private static void Apparel(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.renderHairOverClothing), ref s.renderHairOverClothing);
            Check(l, nameof(s.wearMasksWithHats), ref s.wearMasksWithHats);
        }

        private static void PlantsAndTrees(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.tidyCropTextures), ref s.tidyCropTextures);
        }

        private static void StorytellerAndQuests(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.randyFixes), ref s.randyFixes);
            Check(l, nameof(s.betterQuestRewards), ref s.betterQuestRewards);
            Check(l, nameof(s.incidentPawnStats), ref s.incidentPawnStats);
            Check(l, nameof(s.infestationBlockingFloors), ref s.infestationBlockingFloors);
            Check(l, nameof(s.orbitalTraderAlert), ref s.orbitalTraderAlert);
            Check(l, nameof(s.traderPawnAlert), ref s.traderPawnAlert);
            Check(l, nameof(s.dynamicPopulation), ref s.dynamicPopulation);
            if (s.dynamicPopulation)
            {
                IntSlider(l, nameof(s.populationCriticallyLow), ref s.populationCriticallyLow, 0, 50);
                IntSlider(l, nameof(s.populationLow), ref s.populationLow, 1, 60);
                IntSlider(l, nameof(s.populationTypical), ref s.populationTypical, 2, 70);
                IntSlider(l, nameof(s.populationHigh), ref s.populationHigh, 3, 80);
                IntSlider(l, nameof(s.populationCriticallyHigh), ref s.populationCriticallyHigh, 4, 90);
                IntSlider(l, nameof(s.populationMaximum), ref s.populationMaximum, 5, 100);
                // Keep the sizes in order, so the sliders show what the storyteller uses.
                int[] sizes = DynamicPopulation.Sizes(s);
                s.populationLow = sizes[1];
                s.populationTypical = sizes[2];
                s.populationHigh = sizes[3];
                s.populationCriticallyHigh = sizes[4];
                s.populationMaximum = sizes[5];
            }
            Check(l, nameof(s.raidStrategies), ref s.raidStrategies);
            if (s.raidStrategies)
            {
                RaidStrategyList(l, s);
            }
        }

        private static void Royalty(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.gunlinksGiveMortarAccuracy), ref s.gunlinksGiveMortarAccuracy);
            Check(l, nameof(s.animaGrassNeverDies), ref s.animaGrassNeverDies);
            Check(l, nameof(s.meditationNoArtificialBuildings), ref s.meditationNoArtificialBuildings);
            Check(l, nameof(s.replantableAnima), ref s.replantableAnima);
            Check(l, nameof(s.noBackstoryLimits), ref s.noBackstoryLimits);
            Check(l, nameof(s.waitThisIsBetter), ref s.waitThisIsBetter);
        }

        private static void Ideology(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.allRolesAreCapable), ref s.allRolesAreCapable);
            Check(l, nameof(s.artistsAreProductionSpecialists), ref s.artistsAreProductionSpecialists);
            Check(l, nameof(s.gauranlenNoArtificialBuildings), ref s.gauranlenNoArtificialBuildings);
            Check(l, nameof(s.replantableGauranlen), ref s.replantableGauranlen);
            Check(l, nameof(s.unlockedIdeologyBuildings), ref s.unlockedIdeologyBuildings);
            Check(l, nameof(s.disableDesiredApparel), ref s.disableDesiredApparel);
            Check(l, nameof(s.slaveStrapsForNudists), ref s.slaveStrapsForNudists);
            Check(l, nameof(s.noMemeLimit), ref s.noMemeLimit);
            Check(l, nameof(s.youLookFine), ref s.youLookFine);
            Check(l, nameof(s.properSuppression), ref s.properSuppression);
            if (s.properSuppression)
            {
                PercentSlider(l, nameof(s.suppressionThreshold), ref s.suppressionThreshold, 0.1f, 1f, indent: true);
            }
        }

        private static void Biotech(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.largerGeneBanks), ref s.largerGeneBanks);
            if (s.largerGeneBanks)
            {
                IntSlider(l, nameof(s.geneBankCapacity), ref s.geneBankCapacity, 5, 40);
            }
            Check(l, nameof(s.poluxNoArtificialBuildings), ref s.poluxNoArtificialBuildings);
            Check(l, nameof(s.replantablePolux), ref s.replantablePolux);
        }

        private static void Anomaly(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.movableAnomalies), ref s.movableAnomalies);
            Check(l, nameof(s.replantableHarbinger), ref s.replantableHarbinger);
            // Only applies on top of filthVanishes (see Patches/RoomsAndFilth.xml).
            if (s.filthVanishes)
            {
                Check(l, nameof(s.filthVanishesAnomaly), ref s.filthVanishesAnomaly);
            }
        }

        private static void Odyssey(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            Check(l, nameof(s.replantableArchean), ref s.replantableArchean);
            Check(l, nameof(s.cheapGravAnchors), ref s.cheapGravAnchors);
        }

        /// <summary>A checkbox per raid strategy (except friendly reinforcements); checked ones can be used.</summary>
        private static void RaidStrategyList(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            HashSet<string> disabled = KeitetsuTweaksSettings.ParseList(s.disabledRaidStrategies);
            bool changed = false;
            Indented(l, () =>
            {
                foreach (RaidStrategyDef def in DefDatabase<RaidStrategyDef>.AllDefs.OrderBy(d => d.defName))
                {
                    if (def == RaidStrategyDefOf.ImmediateAttackFriendly)
                    {
                        continue;
                    }
                    string key = "KeitetsuTweaks_RaidStrategy_" + def.defName;
                    string label = key.CanTranslate() ? key.Translate().ToString() : GenText.SplitCamelCase(def.defName);
                    bool on = !disabled.Contains(def.defName);
                    bool wasOn = on;
                    l.CheckboxLabeled(label, ref on);
                    if (on != wasOn)
                    {
                        if (on) disabled.Remove(def.defName); else disabled.Add(def.defName);
                        changed = true;
                    }
                }
                Description(l, "raidStrategyList");
            });
            if (changed)
            {
                s.disabledRaidStrategies = KeitetsuTweaksSettings.FormatList(disabled);
            }
        }

        /// <summary>A checkbox per mod that adds research; checked ones are counted for the tech level.</summary>
        private static void ExcludedModsList(Listing_Standard l, KeitetsuTweaksSettings s)
        {
            HashSet<string> excluded = KeitetsuTweaksSettings.ParseList(s.techTraversalExcludedMods);
            bool changed = false;
            Indented(l, () =>
            {
                l.Label("KeitetsuTweaks_techTraversalExcludedMods".Translate());
                List<ModContentPack> mods = TechTraversal.ResearchMods();
                if (mods.Count == 0)
                {
                    GUI.color = ColoredText.SubtleGrayColor;
                    l.Label("KeitetsuTweaks_techTraversalNoResearchMods".Translate());
                    GUI.color = Color.white;
                }
                foreach (ModContentPack mod in mods)
                {
                    string id = mod.PackageIdPlayerFacing.ToLowerInvariant();
                    bool counted = !excluded.Contains(id);
                    bool wasCounted = counted;
                    l.CheckboxLabeled(mod.Name, ref counted);
                    if (counted != wasCounted)
                    {
                        if (counted) excluded.Remove(id); else excluded.Add(id);
                        changed = true;
                    }
                }
                Description(l, "techTraversalExcludedMods");
            });
            if (changed)
            {
                s.techTraversalExcludedMods = KeitetsuTweaksSettings.FormatList(excluded);
            }
        }

        /// <summary>
        /// Draws the description <c>&lt;key&gt;_Desc</c> in gray at the top of <paramref name="rect"/>
        /// and returns its height.
        /// </summary>
        private static float Description(Rect rect, string key)
        {
            string text = (key + "_Desc").Translate();
            float height = Text.CalcHeight(text, rect.width);
            GUI.color = ColoredText.SubtleGrayColor;
            Widgets.Label(new Rect(rect.x, rect.y, rect.width, height), text);
            GUI.color = Color.white;
            return height;
        }

        private static void DrawHeader(Rect rect, KeitetsuTweaksSettings s, string startupSignature)
        {
            var buttonRect = new Rect(rect.xMax - 180f, rect.y, 180f, 30f);
            if (Widgets.ButtonText(buttonRect, "KeitetsuTweaks_ResetAll".Translate()))
            {
                s.Reset();
            }

            var textRect = new Rect(rect.x, rect.y, rect.width - buttonRect.width - 12f, rect.height);
            string text = "KeitetsuTweaks_RestartNote".Translate();
            if (s.RestartSignature() != startupSignature)
            {
                text += "\n" + "KeitetsuTweaks_RestartNeeded".Translate().Colorize(ColorLibrary.RedReadable);
            }
            Widgets.Label(textRect, text);
        }

        private static string Label(string field)
        {
            string label = ("KeitetsuTweaks_" + field).Translate();
            return KeitetsuTweaksSettings.RequiresRestart(field) ? label + " *" : label;
        }

        /// <summary>
        /// The description <c>KeitetsuTweaks_&lt;field&gt;_Desc</c> in gray below its control, so
        /// players see what an option does without hovering.
        /// </summary>
        private static void Description(Listing_Standard l, string field)
        {
            GUI.color = ColoredText.SubtleGrayColor;
            l.Label(("KeitetsuTweaks_" + field + "_Desc").Translate());
            GUI.color = Color.white;
            l.Gap(DescriptionGap);
        }

        private static void Check(Listing_Standard l, string field, ref bool value)
        {
            l.CheckboxLabeled(Label(field), ref value);
            Description(l, field);
        }

        /// <summary>An indented checkbox for an option that belongs to the checkbox above it.</summary>
        private static void SubCheck(Listing_Standard l, string field, ref bool value)
        {
            bool result = value;
            Indented(l, () => Check(l, field, ref result));
            value = result;
        }

        /// <summary>Draws <paramref name="draw"/> indented by <see cref="IndentWidth"/>.</summary>
        private static void Indented(Listing_Standard l, Action draw)
        {
            l.Indent(IndentWidth);
            l.ColumnWidth -= IndentWidth;
            draw();
            l.ColumnWidth += IndentWidth;
            l.Outdent(IndentWidth);
        }

        /// <summary>An indented slider over the tech levels; the label gets the level as {0}.</summary>
        private static void LevelSlider(Listing_Standard l, string field, ref int value)
        {
            TechLevel[] levels = TechTraversal.Levels;
            int index = Mathf.Max(0, Array.IndexOf(levels, (TechLevel)value));
            Indented(l, () =>
            {
                string label = ("KeitetsuTweaks_" + field).Translate(levels[index].ToStringHuman().CapitalizeFirst());
                index = Mathf.RoundToInt(l.SliderLabeled(label, index, 0, levels.Length - 1));
                Description(l, field);
            });
            value = (int)levels[index];
        }

        /// <summary>An indented whole-number slider below its checkbox; the label gets the value as {0}.</summary>
        private static void IntSlider(Listing_Standard l, string field, ref int value, int min, int max)
        {
            int result = value;
            Indented(l, () =>
            {
                string label = ("KeitetsuTweaks_" + field).Translate(result);
                result = Mathf.RoundToInt(l.SliderLabeled(label, result, min, max));
                Description(l, field);
            });
            value = result;
        }

        /// <summary>A slider shown in percent and rounded to 5 %, indented below its checkbox if <paramref name="indent"/>.</summary>
        private static void PercentSlider(Listing_Standard l, string field, ref float value, float min, float max, bool indent = false)
        {
            float result = value;
            void Draw()
            {
                string label = Label(field).Formatted(result.ToStringPercent());
                result = Mathf.Round(l.SliderLabeled(label, result, min, max) * 20f) / 20f;
                Description(l, field);
            }
            if (indent)
            {
                Indented(l, Draw);
            }
            else
            {
                Draw();
            }
            value = result;
        }
    }
}
