using Verse;
using Verse.AI.Group;

namespace TheFlesh.FleshCluster
{
    public class LordToilData_DefendFleshClusterCore : LordToilData
    {
        public override void ExposeData()
        {
            Scribe_References.Look<tfBuilding_FleshmassCore>(ref this.core, "core", false);
        }

        public tfBuilding_FleshmassCore core;
    }
}
