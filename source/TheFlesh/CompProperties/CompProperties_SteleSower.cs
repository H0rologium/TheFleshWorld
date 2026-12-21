using TheFlesh.FleshCluster;

namespace TheFlesh.CompProperties
{
    public class CompProperties_SteleSower : Verse.CompProperties
    {
        private int lookRadius;
        public int LookRadius { get { return lookRadius; } set { lookRadius = value; } }
        public CompProperties_SteleSower()
        {
            this.compClass = typeof(CompSteleSower);
        }
    }
}
