using System.Xml;
using Verse;

namespace TheFlesh
{
    public class PatchOperation_ILikeMyFingers : PatchOperation
    {
        public PatchOperation inner;

        protected override bool ApplyWorker(XmlDocument xml)
        {
            if (TheFlesh.settings.allowInfectedFingerspikes._Value)
            {
                return inner?.Apply(xml) ?? false;
            }
            return true;//false will fail the patch, we don't want to error, just to skip
        }
    }
}
