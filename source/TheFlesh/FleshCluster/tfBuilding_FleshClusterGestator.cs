using RimWorld;
using System.Text;
using Verse;
using Verse.Sound;

namespace TheFlesh.FleshCluster
{
    public class tfBuilding_FleshClusterGestator : Building
    {
        public override string GetInspectString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.GetInspectString());
            return sb.ToString();
        }

        /// <summary>
        /// The comp will not run this method if there is no longer a core on the map. We still check one more time in case the core was removed in the ticks between the last cache and this method call.
        /// </summary>
        /// <param name="cachedCore"></param>
        public void SpawnFlesh(tfBuilding_FleshmassCore cachedCore)
        {
            PawnKindDef[] spawnGroup = tfBuilding_FleshmassCore.FleshCoreSpawnGroups.randomPropPawnSpawnsPerTier[cachedCore.FleshCoreTier];
            PawnFlyer flyer = new PawnFlyer();
            List<Building> potentialSpawnPoints = TheFleshTools.FindValidSpawnBuildings(base.Map).Where((Building b) => b.Position.InBounds(base.Map)).ToList();
            tfBuilding_FleshmassCore? currentCore = (tfBuilding_FleshmassCore)potentialSpawnPoints.Where((Building b) => b is tfBuilding_FleshmassCore).First();
            if (currentCore == null && cachedCore == null) return; else if (cachedCore != null) currentCore = cachedCore;//This building should deactivate without a core.
            foreach (PawnKindDef pawn in spawnGroup.Take(Math.Clamp(currentCore.FleshCoreTier,2,currentCore.FleshCoreMAXTier-1)))
            {
                Building chosenBuilding = potentialSpawnPoints.RandomElement();
                IntVec3 chosenSpawnPoint = chosenBuilding.Position;
                CellRect cellRect = GenAdj.OccupiedRect(chosenSpawnPoint, Rot4.North, chosenBuilding.def.Size).ContractedBy(2);
                IntVec3 randomCell = cellRect.RandomCell;
                IntVec3 iv3;
                if (!CellFinder.TryFindRandomCellNear(chosenSpawnPoint, base.Map, (chosenBuilding.def.size.x / 2) + 
                    (chosenBuilding.def == InternalDefOf.tfFleshClusterCore ? 5 : chosenBuilding.def.size.x / 2),
                    ((IntVec3 cell) => cell.InBounds(base.Map) && !cell.Fogged(base.Map) && cell.Walkable(base.Map) && !cell.Impassable(base.Map)),
                    out iv3, -1)) continue;
                PawnGenerationRequest pgr = new(pawn, base.Faction);
                Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
                flyer = PawnFlyer.MakeFlyer(InternalDefOf.tfFleshbeastEmergenceFlyer, requestedPawn, iv3, null, null, false, new UnityEngine.Vector3?(randomCell.ToVector3() + new UnityEngine.Vector3(0f, 0f, -1f)), null, default(LocalTargetInfo));
                GenSpawn.Spawn(flyer, randomCell, base.Map, WipeMode.Vanish);
                currentCore.DefendCoreLord.AddPawn(requestedPawn);
                SoundDefOf.Pawn_Fleshbeast_EmergeFromPitGate.PlayOneShot(chosenBuilding);
                Messages.Message("TFClusterGestatorReproduced".Translate(), MessageTypeDefOf.NeutralEvent, false);
            }
        }
    }
}
