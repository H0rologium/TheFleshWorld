using RimWorld;
using Verse;
using Verse.Noise;

namespace TheFlesh
{
    public class IncidentWorker_SurpriseInfection : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            if (!base.CanFireNowSub(parms) || TheFleshTools.anomalyShutOff() || !TheFlesh.settings.enableSurpriseVisits._Value)
            {
                return false;
            }
            if (!Rand.Chance(TheFlesh.settings.surpriseextrachance._Value)) return false;
            Map map = (Map)parms.target;
            return (map != null);
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            Pawn? pawn = TryFindVictim(map);
            if (pawn == null)
            {
                return false;
            }
            Hediff infection = TheFleshTools.TryInfectPawn(pawn);
            infection.Severity = 0.01f;
            infection.Tended(0.01f, 0.03f);
            Find.LetterStack.ReceiveLetter("ColonistInfectLabel".Translate(), String.Format("ColonistInfectText".Translate(),pawn.Name),LetterDefOf.NegativeEvent);
            return true;
        }

        private Pawn? TryFindVictim(Map targetMaps)
        {
            IEnumerable<Pawn> victims = targetMaps.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.IsColonist && p.IsOutside());
            if (victims == null) return null;
            Pawn? specificVictim = victims.Where((Pawn p) => TheFleshTools.isInfectible(p)).First<Pawn>();
            return specificVictim;
        }
    }
}
