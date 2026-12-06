using RimWorld;
using System.Text;
using Verse;

namespace TheFlesh.FleshCluster
{
    public class CompFleshClusterCore : ThingComp
    {
        private CompProperties.CompProperties_FleshClusterCore Props
        {
            get
            {
                return (CompProperties.CompProperties_FleshClusterCore)this.props;
            }
        }

        private int nextPropagationTicks;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look<int>(ref this.nextPropagationTicks, "nextPropagationTicks", Props.TicksUntilPropagation, false);
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            if (!respawningAfterLoad)
            {
                if (this.nextPropagationTicks <= 0)
                {
                    this.nextPropagationTicks = Props.TicksUntilPropagation;
                }
            }
            base.PostSpawnSetup(respawningAfterLoad);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            this.TickIntervalDelta(Props.SpawnInterval);
        }

        private void TickIntervalDelta(int interval)
        {
            if (!this.parent.Spawned) return;
            if (this.parent.Position.Fogged(this.parent.Map)) return;
            this.nextPropagationTicks -= interval;
            this.CheckShouldPropagate();
        }

        private void CheckShouldPropagate()
        {
            if (this.nextPropagationTicks <= 0)
            {
                this.ResetCooldown();
                ((tfBuilding_FleshmassCore)this.parent).AttemptPropagation();
            }
        }

        private void ResetCooldown()
        {
            //Goes faster per tier
            this.nextPropagationTicks = (60000 / (((tfBuilding_FleshmassCore)this.parent).FleshCoreTier + 1));
        }

        public override string CompInspectStringExtra()
        {
            return "TFCorePropLBL".Translate(this.nextPropagationTicks.ToStringTicksToPeriod(true, false, true, true, false).Colorize(ColoredText.DateTimeColor));
        }
    }
}
