using RimWorld;
using Verse;
using Verse.AI;

namespace TheFlesh
{
    public class JobDriver_TakeHemogenFromExtractor : JobDriver
    {
        private const TargetIndex ExtractorInd = TargetIndex.A;
        private const int Duration = 200;
        private Thing extractedHemogen;

        protected Building_HemogenExtractor Extractor =>
            (Building_HemogenExtractor)job.GetTarget(ExtractorInd).Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(
                Extractor,
                job,
                1,
                -1,
                null,
                errorOnFailed,
                false
            );
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDestroyedOrNull(ExtractorInd);
            this.FailOn(() => !Extractor.unloadingEnabled);
            this.FailOn(() => !Extractor.ReadyForHauling);

            yield return Toils_Goto.GotoThing(
                ExtractorInd,
                PathEndMode.Touch
            );

            Toil collectHemogen = Toils_General.Wait(
                Duration,
                ExtractorInd
            );

            collectHemogen.WithProgressBarToilDelay(ExtractorInd);
            collectHemogen.FailOnCannotTouch(
                ExtractorInd,
                PathEndMode.Touch
            );

            yield return collectHemogen;

            Toil extract = ToilMaker.MakeToil("ExtractHemogen");

            extract.initAction = () =>
            {
                extractedHemogen = Extractor.TakeOutHemogen();
                if (extractedHemogen == null) { EndJobWith(JobCondition.Incompletable); return; }
                else
                {
                    GenPlace.TryPlaceThing(extractedHemogen, Extractor.Position, Extractor.Map, ThingPlaceMode.Near);
                }
            };

            extract.defaultCompleteMode = ToilCompleteMode.Instant;

            yield return extract;

            yield return Toils_Haul.StartCarryThing(TargetIndex.A,false,true,false,true,false);

            Toil carryToCell = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
            yield return carryToCell;

            yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.B, carryToCell, true);
        }

    }
}
