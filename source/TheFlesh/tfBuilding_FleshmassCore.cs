using RimWorld;
using System.Text;
using Verse;

namespace TheFlesh
{
    public class tfBuilding_FleshmassCore : Building
    {
        #region fields
        
        private int coreTier = 0;

        public int FleshCoreTier {  get { return coreTier; } }
        
        #endregion

        #region utils
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look<int>(ref this.coreTier, "clusterTier", 0, false);
        }

        public bool AttemptPropagation()
        {
            Log.ErrorOnce(">== PROPAGATION SHOULD BE ATTEMPED NOW! ==<",67);
            return true;
        }
        #endregion
        public override string GetInspectString()
        {
            return $"{"TFCoreTierLBL".Translate()} {coreTier}";
        }
    }
}
