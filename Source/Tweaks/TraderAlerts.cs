using System.Collections.Generic;
using RimWorld;
using Verse;

namespace KeitetsuTweaks.Tweaks
{
    /// <summary>
    /// Orbital trader alert: an alert while an orbital trade ship is in range of a map with a
    /// powered comms console. The game finds alerts by their class, so it always exists and only
    /// shows while its setting is on. Inspired by Tweaks Galore by Neronix17.
    /// </summary>
    public class Alert_KeitetsuTweaks_OrbitalTrader : Alert
    {
        public Alert_KeitetsuTweaks_OrbitalTrader()
        {
            defaultLabel = "KeitetsuTweaks_OrbitalTraderAlert".Translate();
            defaultPriority = AlertPriority.Medium;
        }

        public override TaggedString GetExplanation()
        {
            var lines = new List<string>();
            foreach (Map map in Find.Maps)
            {
                foreach (TradeShip ship in Ships(map))
                {
                    lines.Add("  - " + ship.FullTitle + " (" + ship.ticksUntilDeparture.ToStringTicksToPeriod() + ")");
                }
            }
            return "KeitetsuTweaks_OrbitalTraderAlert_Desc".Translate() + "\n\n" + string.Join("\n", lines);
        }

        public override AlertReport GetReport()
        {
            if (!KeitetsuTweaksMod.Settings.orbitalTraderAlert)
            {
                return false;
            }
            foreach (Map map in Find.Maps)
            {
                foreach (TradeShip _ in Ships(map))
                {
                    return true;
                }
            }
            return false;
        }

        private static IEnumerable<TradeShip> Ships(Map map)
        {
            if (!map.IsPlayerHome || !CommsConsoleUtility.PlayerHasPoweredCommsConsole(map))
            {
                yield break;
            }
            foreach (PassingShip ship in map.passingShipManager.passingShips)
            {
                if (ship is TradeShip tradeShip)
                {
                    yield return tradeShip;
                }
            }
        }
    }

    /// <summary>
    /// Trader alert: an alert while a trader you can trade with (caravan, visitor or quest
    /// trader) is on one of your maps. Clicking it jumps to the trader. Inspired by Tweaks Galore by
    /// Neronix17.
    /// </summary>
    public class Alert_KeitetsuTweaks_TraderPawn : Alert
    {
        private readonly List<Pawn> traders = new List<Pawn>();

        public Alert_KeitetsuTweaks_TraderPawn()
        {
            defaultLabel = "KeitetsuTweaks_TraderPawnAlert".Translate();
            defaultPriority = AlertPriority.Medium;
        }

        public override TaggedString GetExplanation()
        {
            var lines = new List<string>();
            foreach (Pawn trader in traders)
            {
                lines.Add("  - " + trader.LabelShortCap + (trader.Faction != null ? " (" + trader.Faction.Name + ")" : ""));
            }
            return "KeitetsuTweaks_TraderPawnAlert_Desc".Translate() + "\n\n" + string.Join("\n", lines);
        }

        public override AlertReport GetReport()
        {
            traders.Clear();
            if (!KeitetsuTweaksMod.Settings.traderPawnAlert)
            {
                return false;
            }
            foreach (Map map in Find.Maps)
            {
                if (!map.IsPlayerHome)
                {
                    continue;
                }
                foreach (Pawn pawn in map.mapPawns.AllHumanlikeSpawned)
                {
                    if (pawn.CanTradeNow && !pawn.HostileTo(Faction.OfPlayer))
                    {
                        traders.Add(pawn);
                    }
                }
            }
            return AlertReport.CulpritsAre(traders);
        }
    }
}
