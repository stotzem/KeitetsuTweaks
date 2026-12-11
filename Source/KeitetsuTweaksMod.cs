using KeitetsuTweaks.Tweaks;
using UnityEngine;
using Verse;

namespace KeitetsuTweaks
{
    /// <summary>
    /// Entry point: loads the settings and hosts the settings page.
    /// The constructor runs before the game applies XML patches, so <see cref="PatchOperationTweak"/>
    /// can read the settings while the defs load.
    /// </summary>
    public class KeitetsuTweaksMod : Mod
    {
        public static KeitetsuTweaksSettings Settings { get; private set; }

        /// <summary>The restart-only settings as they were when the game started.</summary>
        private readonly string startupSignature;

        public KeitetsuTweaksMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<KeitetsuTweaksSettings>();
            startupSignature = Settings.RestartSignature();
        }

        public override string SettingsCategory() => "KeitetsuTweaks_SettingsCategory".Translate();

        public override void DoSettingsWindowContents(Rect inRect) =>
            SettingsWindow.Draw(inRect, Settings, startupSignature);

        public override void WriteSettings()
        {
            base.WriteSettings();
            RoomStatThresholds.Apply();
            TableSearchRadius.Apply();
        }
    }
}
