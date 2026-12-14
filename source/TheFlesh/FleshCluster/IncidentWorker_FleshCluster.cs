using RimWorld;
using Verse;
namespace TheFlesh.FleshCluster
{
    public class IncidentWorker_FleshCluster : IncidentWorker
    {
        public static readonly LargeBuildingSpawnParms FleshCoreSpawnParms = new LargeBuildingSpawnParms
        {
            ignoreTerrainAffordance = true,
            overrideSize = new IntVec2(6,6)
        };

        #region Spawners

        protected override bool CanFireNowSub(IncidentParms parms)
        {
            return Faction.OfEntities != null && !TheFleshTools.anomalyShutOff() && !((Map)parms.target).Biome.inVacuum && ((Map)parms.target).listerThings.ThingsOfDef(InternalDefOf.tfFleshClusterCore).Count == 0;
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            //Ok so i know im not dropping anything however these methods consistently find good points far from the colony which i need. No reason to reinvent the wheel here.
            IntVec3 spawnPos;
            if (!LargeBuildingCellFinder.TryFindCell(out spawnPos, map, IncidentWorker_FleshCluster.FleshCoreSpawnParms.ForThing(InternalDefOf.tfFleshClusterCore), null, null, false)) return false;
            BuildingGroundSpawner bgs = (BuildingGroundSpawner)ThingMaker.MakeThing(InternalDefOf.FleshClusterSpawner, null);
            FleshCluster.tfBuilding_FleshmassCore tunnel = bgs.ThingToSpawn as FleshCluster.tfBuilding_FleshmassCore;
            tunnel.SetFaction(Faction.OfEntities, null);
            //If managed directly in the buildingClass we can access methods and properties (such as coreTier) here, however i am moving the logic to its own Comp class
            
            GenSpawn.Spawn(bgs, spawnPos, map, WipeMode.Vanish);
            base.SendStandardLetter("TFClusterLetterLabel".Translate(), "TFClusterLetterText".Translate(), LetterDefOf.ThreatBig,parms,bgs, Array.Empty<NamedArgument>());
            Find.TickManager.slower.SignalForceNormalSpeedShort();
            return true;
        }
        #endregion
    }
}
