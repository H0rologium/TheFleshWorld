using RimWorld;
using System.Text;
using Verse;

namespace TheFlesh.FleshCluster
{
    public class tfBuilding_FleshmassCore : Building
    {
        #region fields
        
        /// <summary>
        /// Cortier of 0 is only when the building spawns in. assuming normal logic, the building will automatically skip to at least tier 1
        /// after a short delay. 
        /// </summary>
        private int coreTier = 0;
        private const int SKIPS_MAX = 3;
        private const int MAX_TIER = 5;
        private const float AUTO_MAX_WEALTH_FLOOR = 1000000f;

        public int FleshCoreTier {  get { return coreTier; } }
        public int FleshCoreMAXTier { get { return MAX_TIER; } }
        
        #endregion

        #region utils
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look<int>(ref this.coreTier, "clusterTier", 0, false);
        }

        public bool AttemptPropagation()
        {
            switch (this.coreTier)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case MAX_TIER:
                    Log.Error("Tried to propagate on an unfinished tier!");
                    break;
                default:
                    Propagate_SpawnProtectiveWalls();
                    Propagate_DeterminePowerFromWealth();
                    break;
            }
            return true;
        }
        #endregion
        public override string GetInspectString()
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TFCoreTierLBL".Translate(this.FleshCoreTier));
            sb.Append(base.GetInspectString());
            return sb.ToString();
        }

        #region Propagation and Spawning Logic

        private void Propagate_TriggerNextTier()
        {
            if (this.coreTier < this.FleshCoreMAXTier)
            {
                if (!(this.FleshCoreTier == 0)) Propagate_SendOverheadMessage("TFCoreTierUp".Translate());
                coreTier++;
                Propagate_TrySpawnTieredThingsFor(this.FleshCoreTier);
            }
            else
            {
                Log.Error("[TheFlesh]: Attempted to increase tiers, but we are already at the max tier!!");
            }
        }

        private void Propagate_SendOverheadMessage(string msg)
        {
            var looktarget = new LookTargets(this);
            Messages.Message(msg,looktarget,MessageTypeDefOf.NegativeEvent,false);
        }

        /// <summary>
        /// Checks to see if a given cell passes the requirements to propagate a fleshy building to.
        /// </summary>
        /// <param name="cell">The cell to check</param>
        /// <returns>True if a non-player-owned cell that is within map bounds and has a Light terrain affordance.</returns>
        private bool Propagate_IsValidCellToPropagateTo(IntVec3 cell)
        {
            bool flag = true;
            Building possibleEdifice = cell.GetEdifice(this.Map);
            if (!cell.InBounds(this.Map)) flag = false;
            if (possibleEdifice != null && possibleEdifice.Faction == Faction.OfPlayer) flag = false;
            if (!cell.GetTerrain(this.Map).affordances.Contains(TerrainAffordanceDefOf.Light)) flag = false;
            return flag;
        }

        private void Propagate_TrySpawnTieredThingsFor(int tier)
        {
            List<ThingDef> buildingsToSpawn = new List<ThingDef>();
            List<PawnKindDef> pawnsToSpawn = new List<PawnKindDef>();
            switch (tier)
            {
                case 1:
                    buildingsToSpawn.AddRange([ThingDefOf.FleshmassSpitter]);
                    pawnsToSpawn.AddRange([PawnKindDefOf.Toughspike,PawnKindDefOf.Toughspike,PawnKindDefOf.Toughspike,PawnKindDefOf.Fingerspike,PawnKindDefOf.Fingerspike,InternalDefOf.tfSpiker]);
                    Propagate_TrySpawnBuildingsFor(ref buildingsToSpawn);
                    Propagate_TrySpawnPawnsFor(ref pawnsToSpawn);
                    break;
                default:
                    Log.Error("Trying to spawn a set of tiered Things for flesh core however was not provided a valid tier!");
                    break;
            }
        }

        private void Propagate_TrySpawnBuildingsFor(ref List<ThingDef> buildings)
        {
            while (buildings.Count > 0)
            {
                ThingDef nxtBuilding = buildings.PopFront();

                //Find nearest free cell to core
                //Spawn in buildings
                Propagate_CreateEffectsForBuildingSpawn();
            }
        }

        private void Propagate_TrySpawnPawnsFor(ref List<PawnKindDef> pawns)
        {
            while (pawns.Count > 0)
            {
               //PawnGenerator.GeneratePawn()
            }
        }

        /// <summary>
        /// Creates a flesh splatter and noise at a spawn position.
        /// </summary>
        /// <param name="pos">Source cell to spawn effects from</param>
        private void Propagate_CreateEffectsForBuildingSpawn(IntVec3 pos)
        {
            Log.Error("METHOD NOT IMPLEMENTED: CREATEEFFECTSFORBUILDINGSPAWN");
        }

        private void Propagate_SpawnProtectiveWalls()
        {
            IEnumerable<IntVec3> cells = GenAdj.CellsAdjacent8Way(this);
            for (int celli = 0; celli < cells.Count(); celli++)
            {
                IntVec3 nxtCell = cells.ElementAt(celli);
                if (!Propagate_IsValidCellToPropagateTo(nxtCell)) continue;
                ThingDef fleshMass = ThingDefOf.Fleshmass;
                GenSpawn.Spawn(fleshMass,nxtCell,this.Map,WipeMode.Vanish);
            }
            Propagate_CreateEffectsForBuildingSpawn(this.Position);
        }

        /// <summary>
        /// Runs only on the first time that the core propagates. This method checks to see if the core can skip waiting on certain tiers (multiplies speed) based on wealth.
        /// </summary>
        private void Propagate_DeterminePowerFromWealth()
        {
            //Every wealth interval should increase our threat factor
            float playerWealth = this.Map.wealthWatcher.WealthTotal;
            int skips = (playerWealth >= AUTO_MAX_WEALTH_FLOOR) ? this.FleshCoreMAXTier : 1+Math.Clamp((int)Math.Floor(playerWealth / 70000f),0,SKIPS_MAX);
            while (skips > 0)
            {
                skips--;
                Task.Delay(500);
                Propagate_TriggerNextTier();
            }
        }

        #endregion
    }
}
