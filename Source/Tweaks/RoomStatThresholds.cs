using System.Collections.Generic;
using System.Linq;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Better room stats: scales the thresholds of the room stat stages (e.g. "very impressive"),
    /// so smaller and cheaper rooms reach them. Impressiveness, wealth and beauty use
    /// <see cref="KeitetsuTweaksSettings.roomStatThresholds"/>, space uses
    /// <see cref="KeitetsuTweaksSettings.roomSpaceThresholds"/>. Only positive thresholds are
    /// scaled, so "ugly" and "neutral" keep their meaning. Applied at startup and whenever the
    /// settings are saved, from the vanilla values kept here.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class RoomStatThresholds
    {
        private static readonly string[] GeneralStats = { "Impressiveness", "Wealth", "Beauty" };
        private const string SpaceStat = "Space";

        private static readonly List<(RoomStatScoreStage stage, float original, bool space)> Stages =
            new List<(RoomStatScoreStage, float, bool)>();

        static RoomStatThresholds()
        {
            foreach (string defName in GeneralStats.Append(SpaceStat))
            {
                RoomStatDef def = DefDatabase<RoomStatDef>.GetNamedSilentFail(defName);
                if (def?.scoreStages == null)
                {
                    continue;
                }
                foreach (RoomStatScoreStage stage in def.scoreStages)
                {
                    Stages.Add((stage, stage.minScore, defName == SpaceStat));
                }
            }
            Apply();
        }

        public static void Apply()
        {
            KeitetsuTweaksSettings settings = KeitetsuTweaksMod.Settings;
            foreach ((RoomStatScoreStage stage, float original, bool space) in Stages)
            {
                float factor = space ? settings.roomSpaceThresholds : settings.roomStatThresholds;
                stage.minScore = original > 0f ? original * factor : original;
            }
        }
    }
}
