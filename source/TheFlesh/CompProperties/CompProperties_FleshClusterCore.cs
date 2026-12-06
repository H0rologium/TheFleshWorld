using RimWorld;
using System.Text;
using Verse;
namespace TheFlesh.CompProperties
{
    public class CompProperties_FleshClusterCore : Verse.CompProperties
    {
        private int ticksUntilPropagation = 0;
        private const int spawnRareTickInterval = 250;

        public int SpawnInterval { get { return spawnRareTickInterval; }  }

        public int TicksUntilPropagation { get { return ticksUntilPropagation; } set { ticksUntilPropagation = value; } }

        public CompProperties_FleshClusterCore()
        {
            this.compClass = typeof(FleshCluster.CompFleshClusterCore);
        }

        

    }
}
