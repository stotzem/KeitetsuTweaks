using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Marks the ancient wrecks and ruins that <c>Patches/Buildings.xml</c> made deconstructible.
    /// Only added while the tweak is on.
    /// </summary>
    public class AncientRuin : DefModExtension
    {
    }

    /// <summary>
    /// Ancient deconstruction: gives the deconstructible wrecks and ruins (see
    /// <see cref="AncientRuin"/>) something to return. Without a cost list they would return
    /// nothing, so each gets steel slag by size, or with the materials option steel and
    /// components. Deconstructing returns half of it, or all with full deconstruct return.
    /// Applied once at startup, like the XML patch. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class AncientDeconstruction
    {
        static AncientDeconstruction()
        {
            KeitetsuTweaksSettings settings = KeitetsuTweaksMod.Settings;
            if (!settings.ancientDeconstruction)
            {
                return;
            }
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
            {
                if (!def.HasModExtension<AncientRuin>() || !def.costList.NullOrEmpty())
                {
                    continue;
                }
                int area = def.size.x * def.size.z;
                def.costList = settings.ancientDeconstructionMaterials
                    ? new List<ThingDefCountClass>
                    {
                        new ThingDefCountClass(ThingDefOf.Steel, Mathf.Clamp(area * 10, 20, 200)),
                        new ThingDefCountClass(ThingDefOf.ComponentIndustrial, Mathf.Clamp(area / 6, 1, 5)),
                    }
                    : new List<ThingDefCountClass>
                    {
                        new ThingDefCountClass(ThingDefOf.ChunkSlagSteel, Mathf.Clamp(area / 2, 2, 12)),
                    };
            }
        }
    }
}
