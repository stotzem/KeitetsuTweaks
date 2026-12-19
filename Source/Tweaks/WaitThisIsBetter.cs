using System.Collections.Generic;
using System.Text.RegularExpressions;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Wait, this is better: royal apparel also counts for every lower title. Apparel tagged
    /// <c>RoyalTier&lt;n&gt;</c> gets the tags of all lower tiers, so a duke's clothes satisfy a
    /// knight. Covers modded apparel that uses the same tags. Applied once at startup, so it
    /// needs a restart. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class WaitThisIsBetter
    {
        private static readonly Regex TierTag = new Regex(@"^RoyalTier(\d+)$");

        static WaitThisIsBetter()
        {
            if (!KeitetsuTweaksMod.Settings.waitThisIsBetter)
            {
                return;
            }
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
            {
                List<string> tags = def.apparel?.tags;
                if (tags == null)
                {
                    continue;
                }
                int highest = 0;
                foreach (string tag in tags)
                {
                    Match match = TierTag.Match(tag);
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int tier) && tier > highest)
                    {
                        highest = tier;
                    }
                }
                for (int tier = 1; tier < highest; tier++)
                {
                    string tag = "RoyalTier" + tier;
                    if (!tags.Contains(tag))
                    {
                        tags.Add(tag);
                    }
                }
            }
        }
    }
}
