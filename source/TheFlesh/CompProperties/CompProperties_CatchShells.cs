using TheFlesh.Abilities;
using TheFlesh.FleshCluster;

namespace TheFlesh.CompProperties
{
    public class CompProperties_CatchShells : Verse.CompProperties
    {
        private int lookRadius;
        public int LookRadius { get { return lookRadius; } set { lookRadius = value; } }
        public CompProperties_CatchShells()
        {
            this.compClass = typeof(CompCatchShells);
        }
    }
}
