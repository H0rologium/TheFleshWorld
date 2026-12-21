using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace TheFlesh.FleshCluster
{
    public class CompCatchShells : ThingComp
    {
        private CompProperties.CompProperties_CatchShells Props
        {
            get
            {
                return (CompProperties.CompProperties_CatchShells)this.props;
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
            List<Thing> incomingProjectiles = GenRadial.RadialDistinctThingsAround(this.parent.Position, this.parent.Map, this.Props.LookRadius, true).ToList();           
            foreach (Thing t in incomingProjectiles)
            {
                if (!t.Position.InBounds(this.parent.Map)) continue;
                if (t is not Projectile) continue;
                if (t is not Projectile_Explosive) continue;
                if (!t.def.projectile.flyOverhead) continue;
                if (t.def == ThingDef.Named("Bullet_Shell_AcidSpit")) continue;
                t.Destroy(DestroyMode.Vanish);
                Messages.Message("TFClusterConsumeShell".Translate(),MessageTypeDefOf.NeutralEvent,false);
            }
        }
    }
}
