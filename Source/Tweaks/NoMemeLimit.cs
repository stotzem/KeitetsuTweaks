using HarmonyLib;
using RimWorld;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// No meme limit: an ideoligion can have any number of normal memes instead of at most four.
    /// Randomizing still picks a vanilla number of memes, and fluid ideoligions keep their own
    /// limits. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    internal static class NoMemeLimit
    {
        private const int Limit = 1000;

        private static bool randomizing;

        [HarmonyPatch(typeof(Dialog_ChooseMemes), "MemeCountRangeAbsolute", MethodType.Getter)]
        private static class MemeCountRangeAbsolute
        {
            private static void Postfix(ref IntRange __result)
            {
                if (KeitetsuTweaksMod.Settings.noMemeLimit && !randomizing
                    && __result == IdeoFoundation.MemeCountRangeAbsolute)
                {
                    __result = new IntRange(__result.min, Limit);
                }
            }
        }

        [HarmonyPatch(typeof(Dialog_ChooseMemes), "RandomGeneratedMemeCount")]
        private static class RandomGeneratedMemeCount
        {
            private static void Prefix() => randomizing = true;

            private static void Finalizer() => randomizing = false;
        }
    }
}
