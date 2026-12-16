using System.Text;
using Verse;

namespace TheFlesh.FleshCluster
{
    public class tfBuilding_FleshClusterGestator : Building
    {
        [Unsaved]
        private tfBuilding_FleshmassCore core;
        public override string GetInspectString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.GetInspectString());
            return sb.ToString();
        }

        public void SpawnFlesh(tfBuilding_FleshmassCore cachedCore)
        {

        }
    }
}
