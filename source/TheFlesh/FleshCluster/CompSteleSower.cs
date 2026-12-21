using RimWorld;
using Verse;

namespace TheFlesh.FleshCluster
{
    public class CompSteleSower : ThingComp
    {
        private CompProperties.CompProperties_SteleSower Props
        {
            get
            {
                return (CompProperties.CompProperties_SteleSower)this.props;
            }
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!this.parent.Spawned)
            {
                return;
            }
            if (Find.TickManager.TicksGame % 250 == 0)
            {
                this.CompTickRare();
            }
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            List<Thing> nearbyFleshbeasts = GenRadial.RadialDistinctThingsAround(this.parent.Position, this.parent.Map, this.Props.LookRadius, true).ToList();
            foreach (Thing t in nearbyFleshbeasts)
            {
                if (!t.Position.InBounds(this.parent.Map)) continue;
                if (t is not Pawn) continue;
                if (!TheFleshTools.isInfected((Pawn)t, true)) continue;
                Pawn p = (Pawn)t;
                if (!p.health.hediffSet.HasHediff(HediffDefOf.RageSpeed)) p.health.AddHediff(HediffDefOf.RageSpeed);
                if (!p.health.hediffSet.HasHediff(HediffDefOf.Metalblood)) p.health.AddHediff(HediffDefOf.Metalblood);
                if (p.HitPoints < p.MaxHitPoints) p.HitPoints += (p.MaxHitPoints-p.HitPoints/4);
            }
        }

        public override string CompInspectStringExtra()
        {
            return "TFClusterSteleBuffRadiusLabel".Translate(this.Props.LookRadius);
        }
    }
}
