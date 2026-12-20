using RimWorld;
using Verse;
using Verse.Sound;

namespace TheFlesh.FleshCluster
{
    public class tfBuilding_FleshClusterStele : Building
    {
        public override void Kill(DamageInfo? dinfo = null, Hediff exactCulprit = null)
        {
            IntVec3 positionHeld = base.PositionHeld;
            Map mapHeld = base.MapHeld;
            PawnFlyer flyer = new PawnFlyer();
            PawnKindDef spawnPawn = InternalDefOf.tfBloater;
            IntVec3 chosenSpawnPoint = this.Position;
            CellRect cellRect = GenAdj.OccupiedRect(chosenSpawnPoint, Rot4.North, this.def.Size).ContractedBy(2);
            IntVec3 randomCell = cellRect.RandomCell;
            Map thisMap = base.Map;
            Faction thisFaction = base.Faction;
            ThingDef thisDef = this.def;
            SoundDefOf.Pawn_Fleshbeast_EmergeFromPitGate.PlayOneShot(this);
            base.Kill(dinfo, exactCulprit);
            PawnGenerationRequest pgr = new(spawnPawn, thisFaction);
            Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
            IntVec3 iv3;
            CellFinder.TryFindRandomCellNear(chosenSpawnPoint, thisMap, (thisDef.size.x / 2),
                ((IntVec3 cell) => !cell.Fogged(thisMap) && cell.Walkable(thisMap) && !cell.Impassable(thisMap)),
                out iv3, -1);
            flyer = PawnFlyer.MakeFlyer(InternalDefOf.tfFleshbeastEmergenceFlyer, requestedPawn, iv3, null, null, false, new UnityEngine.Vector3?(randomCell.ToVector3() + new UnityEngine.Vector3(0f, 0f, -1f)), null, default(LocalTargetInfo));
            GenSpawn.Spawn(requestedPawn, randomCell, thisMap, WipeMode.Vanish);
        }
    }
}
