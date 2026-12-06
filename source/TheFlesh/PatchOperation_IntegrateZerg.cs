using System.Xml;
using Verse;

namespace TheFlesh
{
    public class PatchOperation_IntegrateZerg : PatchOperation
    {
        public PatchOperation inner;

        protected override bool ApplyWorker(XmlDocument xml)
        {
            if (TheFlesh.settings.mi_zerg_enablecarriers._Value)
            {
                return inner?.Apply(xml) ?? false;
            }
            return true;//false will fail the patch, we don't want to error, just to skip
        }
    }
}
