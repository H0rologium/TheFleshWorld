using Verse;
using Verse.AI.Group;

namespace TheFlesh.FleshCluster
{
    public class LordJob_DefendFleshClusterCore : LordJob
    {
        private tfBuilding_FleshmassCore coreBuilding;
        public LordJob_DefendFleshClusterCore() { }
        public LordJob_DefendFleshClusterCore(tfBuilding_FleshmassCore core)
        {
            this.coreBuilding = core;
        }

        public override StateGraph CreateGraph()
        {
            StateGraph sg = new StateGraph();
            sg.AddToil(new LordToil_DefendFleshClusterCore(this.coreBuilding));
            return sg;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look<tfBuilding_FleshmassCore>(ref this.coreBuilding, "coreBuilding", false);
        }
    }
}
