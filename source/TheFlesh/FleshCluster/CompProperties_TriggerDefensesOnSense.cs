using Verse;

namespace TheFlesh.FleshCluster
{
    public class CompProperties_TriggerDefensesOnSense : Verse.CompProperties
    {
        public CompProperties_TriggerDefensesOnSense()
        {
            this.compClass = typeof(CompTriggerDefensesOnSense);
        }

        public float radius;
        public int enableAfterTicks;
        public bool onlyHumanlike;
    }
}
