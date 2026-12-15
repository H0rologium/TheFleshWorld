using RimWorld;
using Verse;

namespace TheFlesh.CompProperties
{
    public class HediffComp_FleshDecayingHediff : HediffComp_DisappearsAndKills
    {
        private CompHoldingPlatformTarget compHoldingPlatformTarget
        {
            get
            {
                return base.Pawn.TryGetComp<CompHoldingPlatformTarget>();
            }
        }
        protected override bool Paused
        {
            get
            {
                if (!this.disabled)
                {
                    CompHoldingPlatformTarget compHoldingPlatformTarget = this.compHoldingPlatformTarget;
                    return compHoldingPlatformTarget != null && compHoldingPlatformTarget.CurrentlyHeldOnPlatform;
                }
                return true;
            }
        }
        public override void CompPostPostRemoved()
        {
            base.CompPostPostRemoved();
            if (this.disabled)
            {
                return;
            }
            if (!base.Pawn.Dead)
            {
                base.Pawn.Kill(null, null);
            }
        }
    }
}
