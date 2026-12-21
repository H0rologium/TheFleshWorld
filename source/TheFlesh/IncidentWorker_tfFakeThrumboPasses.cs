using RimWorld;
using UnityEngine;
using Verse;

namespace TheFlesh
{
    public class IncidentWorker_tfFakeThrumboPasses : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            IntVec3 intVec;
            if (!TheFlesh.settings.enableSurpriseVisits._Value || !Rand.Chance(TheFlesh.settings.surpriseextrachance._Value)) return false;
            return !map.gameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout) &&
                !TheFleshTools.anomalyShutOff() &&
                TheFlesh.settings.enableSurpriseVisits._Value &&
                (!ModsConfig.BiotechActive || !map.gameConditionManager.ConditionIsActive(GameConditionDefOf.NoxiousHaze)) &&
                map.mapTemperature.SeasonAndOutdoorTemperatureAcceptableFor(ThingDefOf.Thrumbo, 0f) && this.TryFindEntryCell(map, out intVec);
        }
        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            IntVec3 intVec;
            if (!this.TryFindEntryCell(map, out intVec))
            {
                return false;
            }
            PawnKindDef thrumbo = PawnKindDefOf.Thrumbo;
            int num = GenMath.RoundRandom(StorytellerUtility.DefaultThreatPointsNow(map) / thrumbo.combatPower);
            int num2 = Rand.RangeInclusive(3, 6);
            num = Mathf.Clamp(num, 2, num2);
            int num3 = Rand.RangeInclusive(90000, 150000);
            IntVec3 intVec2 = IntVec3.Invalid;
            if (!RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(intVec, map, 10f, out intVec2))
            {
                intVec2 = IntVec3.Invalid;
            }
            Pawn pawn = null;
            for (int i = 0; i < num; i++)
            {
                IntVec3 intVec3 = CellFinder.RandomClosewalkCellNear(intVec, map, 10, null);
                pawn = PawnGenerator.GeneratePawn(thrumbo, null, null);
                GenSpawn.Spawn(pawn, intVec3, map, Rot4.Random, WipeMode.Vanish, false, false);
                pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + num3;
                if (intVec2.IsValid)
                {
                    pawn.mindState.forcedGotoPosition = CellFinder.RandomClosewalkCellNear(intVec2, map, 10, null);
                }
                TheFleshTools.TryInfectPawn(pawn);
                TheFleshTools.TryAddSeverity(pawn,0.95f);
            }
            base.SendStandardLetter("LetterLabelThrumboPassesSurprise".Translate(thrumbo.label).CapitalizeFirst(), "LetterThrumboPassesSurprise".Translate(thrumbo.label), LetterDefOf.PositiveEvent, parms, pawn, Array.Empty<NamedArgument>());
            return true;
        }

        private bool TryFindEntryCell(Map map, out IntVec3 cell)
        {
            return RCellFinder.TryFindRandomPawnEntryCell(out cell, map, CellFinder.EdgeRoadChance_Animal + 0.2f, false, null);
        }
    }
}
