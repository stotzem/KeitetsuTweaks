using UnityEngine;
using Verse;

namespace KeitetsuTweaks
{
    /// <summary>
    /// The mod settings page: a scrollable list of sections. Each control reads its label from
    /// the Keyed string <c>KeitetsuTweaks_&lt;field&gt;</c> and its tooltip from
    /// <c>KeitetsuTweaks_&lt;field&gt;_Desc</c>. Options that need a restart get a "*".
    /// </summary>
    internal static class SettingsWindow
    {
        private const float HeaderHeight = 64f;
        private const float IndentWidth = 24f;

        private static Vector2 scrollPosition;
        private static float viewHeight = 2000f;

        public static void Draw(Rect inRect, KeitetsuTweaksSettings s, string startupSignature)
        {
            DrawHeader(new Rect(inRect.x, inRect.y, inRect.width, HeaderHeight), s, startupSignature);

            var outRect = new Rect(inRect.x, inRect.y + HeaderHeight, inRect.width, inRect.height - HeaderHeight);
            var viewRect = new Rect(0f, 0f, outRect.width - 16f, viewHeight);
            Widgets.BeginScrollView(outRect, ref scrollPosition, viewRect);
            // One column of unlimited height: if the listing were limited to viewRect, content
            // taller than the last measured height would wrap into a new, off-screen column.
            var l = new Listing_Standard { maxOneColumn = true };
            l.Begin(new Rect(viewRect.x, viewRect.y, viewRect.width, 100000f));

            Section(l, "ItemsAndFood");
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

            Section(l, "Buildings");
            Check(l, nameof(s.noDefaultStorageSettings), ref s.noDefaultStorageSettings);
            Check(l, nameof(s.alwaysRefuelTurrets), ref s.alwaysRefuelTurrets);
            Check(l, nameof(s.increasedLinkablesRange), ref s.increasedLinkablesRange);
            if (s.increasedLinkablesRange)
            {
                IntSlider(l, nameof(s.linkablesRange), ref s.linkablesRange, 10, 100);
            }
            Check(l, nameof(s.sterileTilesArentUgly), ref s.sterileTilesArentUgly);

            Section(l, "RoomsAndFilth");
            PercentSlider(l, nameof(s.roomStatThresholds), ref s.roomStatThresholds, 0.25f, 1f);
            PercentSlider(l, nameof(s.roomSpaceThresholds), ref s.roomSpaceThresholds, 0.25f, 1f);
            Check(l, nameof(s.filthVanishes), ref s.filthVanishes);

            Section(l, "Colonists");
            Check(l, nameof(s.noDebuffForBanishing), ref s.noDebuffForBanishing);
            Check(l, nameof(s.endlessRecreation), ref s.endlessRecreation);

            Section(l, "Apparel");
            Check(l, nameof(s.renderHairOverClothing), ref s.renderHairOverClothing);
            Check(l, nameof(s.wearMasksWithHats), ref s.wearMasksWithHats);

            Section(l, "PlantsAndTrees");
            Check(l, nameof(s.tidyCropTextures), ref s.tidyCropTextures);

            Section(l, "StorytellerAndQuests");
            Check(l, nameof(s.randyFixes), ref s.randyFixes);
            Check(l, nameof(s.betterQuestRewards), ref s.betterQuestRewards);

            // DLC sections, only shown when the DLC is active.
            if (ModsConfig.RoyaltyActive)
            {
                Section(l, "Royalty");
                Check(l, nameof(s.gunlinksGiveMortarAccuracy), ref s.gunlinksGiveMortarAccuracy);
                Check(l, nameof(s.animaGrassNeverDies), ref s.animaGrassNeverDies);
                Check(l, nameof(s.meditationNoArtificialBuildings), ref s.meditationNoArtificialBuildings);
                Check(l, nameof(s.replantableAnima), ref s.replantableAnima);
            }
            if (ModsConfig.IdeologyActive)
            {
                Section(l, "Ideology");
                Check(l, nameof(s.allRolesAreCapable), ref s.allRolesAreCapable);
                Check(l, nameof(s.artistsAreProductionSpecialists), ref s.artistsAreProductionSpecialists);
                Check(l, nameof(s.gauranlenNoArtificialBuildings), ref s.gauranlenNoArtificialBuildings);
                Check(l, nameof(s.replantableGauranlen), ref s.replantableGauranlen);
            }
            if (ModsConfig.BiotechActive)
            {
                Section(l, "Biotech");
                Check(l, nameof(s.largerGeneBanks), ref s.largerGeneBanks);
                if (s.largerGeneBanks)
                {
                    IntSlider(l, nameof(s.geneBankCapacity), ref s.geneBankCapacity, 5, 40);
                }
                Check(l, nameof(s.poluxNoArtificialBuildings), ref s.poluxNoArtificialBuildings);
                Check(l, nameof(s.replantablePolux), ref s.replantablePolux);
            }
            if (ModsConfig.AnomalyActive)
            {
                Section(l, "Anomaly");
                Check(l, nameof(s.movableAnomalies), ref s.movableAnomalies);
                Check(l, nameof(s.replantableHarbinger), ref s.replantableHarbinger);
                // Only applies on top of filthVanishes (see Patches/RoomsAndFilth.xml).
                if (s.filthVanishes)
                {
                    Check(l, nameof(s.filthVanishesAnomaly), ref s.filthVanishesAnomaly);
                }
            }
            if (ModsConfig.OdysseyActive)
            {
                Section(l, "Odyssey");
                Check(l, nameof(s.replantableArchean), ref s.replantableArchean);
            }

            viewHeight = l.CurHeight + 12f;
            l.End();
            Widgets.EndScrollView();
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

        private static void Section(Listing_Standard l, string key)
        {
            l.Gap();
            Text.Font = GameFont.Medium;
            l.Label(("KeitetsuTweaks_Section_" + key).Translate());
            Text.Font = GameFont.Small;
            l.GapLine();
        }

        private static string Label(string field)
        {
            string label = ("KeitetsuTweaks_" + field).Translate();
            return KeitetsuTweaksSettings.RequiresRestart(field) ? label + " *" : label;
        }

        private static string Tooltip(string field) => ("KeitetsuTweaks_" + field + "_Desc").Translate();

        private static void Check(Listing_Standard l, string field, ref bool value) =>
            l.CheckboxLabeled(Label(field), ref value, Tooltip(field));

        /// <summary>An indented whole-number slider below its checkbox; the label gets the value as {0}.</summary>
        private static void IntSlider(Listing_Standard l, string field, ref int value, int min, int max)
        {
            l.Indent(IndentWidth);
            l.ColumnWidth -= IndentWidth;
            string label = ("KeitetsuTweaks_" + field).Translate(value);
            value = Mathf.RoundToInt(l.SliderLabeled(label, value, min, max, tooltip: Tooltip(field)));
            l.ColumnWidth += IndentWidth;
            l.Outdent(IndentWidth);
        }

        /// <summary>A multiplier slider shown in percent and rounded to 5 %.</summary>
        private static void PercentSlider(Listing_Standard l, string field, ref float value, float min, float max)
        {
            string label = Label(field).Formatted(value.ToStringPercent());
            float result = l.SliderLabeled(label, value, min, max, tooltip: Tooltip(field));
            value = Mathf.Round(result * 20f) / 20f;
        }
    }
}
