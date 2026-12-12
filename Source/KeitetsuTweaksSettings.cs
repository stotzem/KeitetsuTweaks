using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Verse;

namespace KeitetsuTweaks
{
    /// <summary>
    /// Marks a setting that is read by an XML patch (<see cref="PatchOperationTweak"/>) while the
    /// game loads, so a change only takes effect after a restart.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RequiresRestartAttribute : Attribute
    {
    }

    /// <summary>
    /// All tweak settings. Every default keeps vanilla behaviour, so a tweak is off until the
    /// player turns it on. Fields are saved, reset and looked up by name through reflection: a new
    /// setting only needs a public field here (bool, int or float).
    /// </summary>
    public class KeitetsuTweaksSettings : ModSettings
    {
        // Items and food
        [RequiresRestart] public bool stackableChunks;
        [RequiresRestart] public int chunkStackLimit = 25;
        [RequiresRestart] public bool insectJellyIsntAMeal;
        [RequiresRestart] public bool lessDesirableLongTermFood;
        public bool tableSearchRadius;
        public int tableSearchRadiusValue = 75;

        // Buildings
        [RequiresRestart] public bool noDefaultStorageSettings;
        [RequiresRestart] public bool alwaysRefuelTurrets;
        [RequiresRestart] public bool increasedLinkablesRange;
        [RequiresRestart] public int linkablesRange = 50;
        [RequiresRestart] public bool sterileTilesArentUgly;
        [RequiresRestart] public bool largerGeneBanks;
        [RequiresRestart] public int geneBankCapacity = 8;
        [RequiresRestart] public bool movableAnomalies;

        // Rooms and filth
        public float roomStatThresholds = 1f;
        public float roomSpaceThresholds = 1f;
        [RequiresRestart] public bool filthVanishes;
        [RequiresRestart] public bool filthVanishesAnomaly;

        // Colonists
        [RequiresRestart] public bool noDebuffForBanishing;
        public bool endlessRecreation;
        [RequiresRestart] public bool allRolesAreCapable;
        [RequiresRestart] public bool artistsAreProductionSpecialists;

        // Apparel
        [RequiresRestart] public bool renderHairOverClothing;
        [RequiresRestart] public bool wearMasksWithHats;
        [RequiresRestart] public bool gunlinksGiveMortarAccuracy;

        // Plants and trees
        [RequiresRestart] public bool tidyCropTextures;
        [RequiresRestart] public bool animaGrassNeverDies;
        [RequiresRestart] public bool meditationNoArtificialBuildings;
        [RequiresRestart] public bool gauranlenNoArtificialBuildings;
        [RequiresRestart] public bool poluxNoArtificialBuildings;
        [RequiresRestart] public bool replantableAnima;
        [RequiresRestart] public bool replantableGauranlen;
        [RequiresRestart] public bool replantablePolux;
        [RequiresRestart] public bool replantableHarbinger;
        [RequiresRestart] public bool replantableArchean;

        // Storyteller and quests
        [RequiresRestart] public bool randyFixes;
        [RequiresRestart] public bool betterQuestRewards;

        private static readonly FieldInfo[] Fields = typeof(KeitetsuTweaksSettings)
            .GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        private static readonly KeitetsuTweaksSettings Defaults = new KeitetsuTweaksSettings();

        public override void ExposeData()
        {
            base.ExposeData();
            foreach (FieldInfo field in Fields)
            {
                switch (field.GetValue(this))
                {
                    case bool b:
                        Scribe_Values.Look(ref b, field.Name, (bool)field.GetValue(Defaults));
                        field.SetValue(this, b);
                        break;
                    case int i:
                        Scribe_Values.Look(ref i, field.Name, (int)field.GetValue(Defaults));
                        field.SetValue(this, i);
                        break;
                    case float f:
                        Scribe_Values.Look(ref f, field.Name, (float)field.GetValue(Defaults));
                        field.SetValue(this, f);
                        break;
                }
            }
        }

        /// <summary>Restore every setting to its default.</summary>
        public void Reset()
        {
            foreach (FieldInfo field in Fields)
            {
                field.SetValue(this, field.GetValue(Defaults));
            }
        }

        /// <summary>The field of a setting, or null if there is none with that name.</summary>
        public static FieldInfo Field(string name) => Fields.FirstOrDefault(f => f.Name == name);

        public static bool RequiresRestart(string name) =>
            Field(name)?.GetCustomAttribute<RequiresRestartAttribute>() != null;

        /// <summary>A setting's value formatted for XML (invariant culture).</summary>
        public string Format(string name) =>
            Convert.ToString(Field(name)?.GetValue(this), CultureInfo.InvariantCulture)?.ToLowerInvariant();

        /// <summary>
        /// The values of all settings that need a restart, to tell whether they changed since the
        /// game was started.
        /// </summary>
        public string RestartSignature() => string.Join(";", Fields
            .Where(f => f.GetCustomAttribute<RequiresRestartAttribute>() != null)
            .Select(f => f.Name + "=" + Format(f.Name)));
    }
}
