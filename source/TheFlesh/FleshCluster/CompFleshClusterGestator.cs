using RimWorld;
using System.Text;
using Verse;

namespace TheFlesh.FleshCluster
{
    public class CompFleshClusterGestator : ThingComp
    {
        [Unsaved]
        private tfBuilding_FleshmassCore? cachedCore;
        private bool deactivated = false;
        private int nextSpawnTicks;
        public void ResetSpawnCooldown()
        {
            this.cachedCore = FindCoreBuilding();
            this.deactivated = this.cachedCore == null;
            if (!this.deactivated) this.nextSpawnTicks = (this.deactivated) ? -60000 : 60000-(this.cachedCore.FleshCoreTier * 5000);
            
        }

        private tfBuilding_FleshmassCore? FindCoreBuilding()
        {
            return (tfBuilding_FleshmassCore)base.parent.Map.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.tfFleshClusterCore).OfType<tfBuilding_FleshmassCore>().FirstOrDefault();
        }
               

        public override string CompInspectStringExtra()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(!(deactivated) ? $"Next gestation completes in: {this.nextSpawnTicks.ToStringTicksToPeriod(false,false,true,true,false).Colorize(ColoredText.DateTimeColor)}" : "rendered inert");
            return sb.ToString();
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look<bool>(ref deactivated, "gestatorDeactivated", false, false);
            Scribe_Values.Look<int>(ref nextSpawnTicks, "gestatorNextSpawnTicks", 0, false);
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (respawningAfterLoad)
            {
                this.cachedCore = null;
            }
            else
            {

                ResetSpawnCooldown();
            }
        }

        public override void CompTickRare()
        {
            if (this.cachedCore == null && !this.deactivated) this.cachedCore = FindCoreBuilding();
            base.CompTickRare();
            if (this.nextSpawnTicks <= -60000 || this.deactivated) return;
            this.nextSpawnTicks -= 250;
            if (this.nextSpawnTicks <= 0 && !(this.cachedCore == null))
            {
                ResetSpawnCooldown();
                ((tfBuilding_FleshClusterGestator)this.parent).SpawnFlesh(this.cachedCore);
            }
        }

    }
}
