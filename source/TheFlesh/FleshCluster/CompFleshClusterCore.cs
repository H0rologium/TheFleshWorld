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

        public override void CompTickRare()
        {
            this.TickIntervalDelta(Props.SpawnInterval);
        }

        private void TickIntervalDelta(int interval)
        {
            if (!this.parent.Spawned) return;
            if (this.parent.Position.Fogged(this.parent.Map)) return;
            Props.TicksUntilPropagation -= interval;
            this.CheckShouldPropagate();
        }

        private void CheckShouldPropagate()
        {
            if (Props.TicksUntilPropagation <= 0)
            {
                this.ResetCooldown();
                ((tfBuilding_FleshmassCore)this.parent).AttemptPropagation();
            }
        }

        private void ResetCooldown()
        {
            //Goes faster per tier
            Props.TicksUntilPropagation = (60000 / (((tfBuilding_FleshmassCore)this.parent).FleshCoreTier + 1));
        }

        public override string CompInspectStringExtra()
        {
            return $"{"TFCorePropLBL".Translate()} {Props.TicksUntilPropagation.ToStringTicksToPeriod(true, false, true, true, false).Colorize(ColoredText.DateTimeColor)}";
        }
    }
}
