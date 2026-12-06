using RimWorld;
using System.Text;
using Verse;

namespace TheFlesh
{
    public class tfBuilding_FleshmassCore : Building
    {
        #region fields
        
        private int coreTier = 0;

        public int FleshCoreTier {  get { return coreTier; } }
        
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
                    coreTier++;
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
            sb.AppendLine("TFCoreTierLBL".Translate(coreTier));
            sb.Append(base.GetInspectString());
            return sb.ToString();
        }

        #region Propagation and Spawning Logic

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

        private void Propagate_SpawnProtectiveWalls()
        {
            IEnumerable<IntVec3> cells = GenAdj.CellsAdjacent8Way(this);
            for (int celli = 0; celli < cells.Count(); celli++)
            {
                IntVec3 nxtCell = cells.ElementAt(celli);
                if (!Propagate_IsValidCellToPropagateTo(nxtCell)) continue;
                GenSpawn.Spawn(ThingDefOf.Fleshmass,nxtCell,this.Map,WipeMode.Vanish);
            }
        }

        private void Propagate_DeterminePowerFromWealth()
        {
            Log.ErrorOnce("not implemented!",67);
        }

        #endregion
    }
}
