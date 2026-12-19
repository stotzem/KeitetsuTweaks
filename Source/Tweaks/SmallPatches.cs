using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Tweaks that are a single Harmony patch. Each checks its setting on every call, so it takes
    /// effect immediately. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    internal static class SmallPatches
    {
        private static KeitetsuTweaksSettings Settings => KeitetsuTweaksMod.Settings;

        /// <summary>Don't generate relations: new pawns get no random family or other relations.</summary>
        [HarmonyPatch(typeof(PawnGenerator), "GeneratePawnRelations")]
        private static class DontGenerateRelations
        {
            private static bool Prefix() => !Settings.dontGenerateRelations;
        }

        /// <summary>No breakdowns: buildings no longer break down. Broken ones stay broken until repaired.</summary>
        [HarmonyPatch(typeof(CompBreakdownable), nameof(CompBreakdownable.CheckForBreakdown))]
        private static class NoBreakdowns
        {
            private static bool Prefix() => !Settings.noBreakdowns;
        }

        /// <summary>Lower prisoner expectations: prisoners of the colony expect no more than "low".</summary>
        [HarmonyPatch(typeof(ExpectationsUtility), nameof(ExpectationsUtility.CurrentExpectationFor), typeof(Pawn))]
        private static class LowerPrisonerExpectations
        {
            private static void Postfix(Pawn p, ref ExpectationDef __result)
            {
                if (Settings.lowerPrisonerExpectations && p.IsPrisonerOfColony && __result != null
                    && __result.order > ExpectationDefOf.Low.order)
                {
                    __result = ExpectationDefOf.Low;
                }
            }
        }

        /// <summary>You look fine: colonists no longer go to the styling station on their own.</summary>
        [HarmonyPatch(typeof(JobGiver_UseStylingStationAutomatic), "TryGiveJob")]
        private static class YouLookFine
        {
            private static bool Prefix(ref Job __result)
            {
                if (!Settings.youLookFine)
                {
                    return true;
                }
                __result = null;
                return false;
            }
        }

        /// <summary>
        /// Proper suppression: slaves whose suppression is at or above the threshold neither start
        /// nor join a rebellion.
        /// </summary>
        [HarmonyPatch(typeof(SlaveRebellionUtility), nameof(SlaveRebellionUtility.CanParticipateInSlaveRebellion))]
        private static class ProperSuppression
        {
            private static void Postfix(Pawn pawn, ref bool __result)
            {
                if (__result && Settings.properSuppression && pawn.needs != null
                    && pawn.needs.TryGetNeed(out Need_Suppression need)
                    && need.CurLevelPercentage >= Settings.suppressionThreshold)
                {
                    __result = false;
                }
            }
        }
    }
}
