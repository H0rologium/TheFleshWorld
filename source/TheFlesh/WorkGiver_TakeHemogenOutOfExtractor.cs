using RimWorld;
using Verse;
using Verse.AI;

namespace TheFlesh
{
    public class WorkGiver_TakeHemogenOutOfExtractor : WorkGiver_Scanner
    {
        public override ThingRequest PotentialWorkThingRequest
        {
            get
            {
                return ThingRequest.ForDef(InternalDefOf.HemogenExtractor);
            }
        }
        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            return !ModsConfig.AnomalyActive || !ModsConfig.BiotechActive; 
        }

        public override PathEndMode PathEndMode
        {
            get
            {
                return PathEndMode.Touch;
            }
        }
        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Building_HemogenExtractor building_Extractor = t as Building_HemogenExtractor;
            return building_Extractor != null && building_Extractor.unloadingEnabled && building_Extractor.ReadyForHauling && !t.IsBurning() && pawn.CanReserve(t, 1, -1, null, forced);
        }
        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return JobMaker.MakeJob(InternalDefOf.TakeHemogenOutOfExtractor, t);
        }
    }
}
