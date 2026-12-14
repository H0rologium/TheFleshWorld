using RimWorld;
using System.Collections.Generic;
using System.Linq;
using TheFlesh.FleshCluster;
using Verse;
using Verse.AI.Group;

namespace TheFlesh
{
    public class PsychicRitualToil_PurgeMechanitesPlayer : PsychicRitualToil
    {
        private const float WEAKEN_THRESHOLD = 0.55f;
        private const float FC_DELAY_PROPAGATION_THRESHOLD = 0.75f;
        public PsychicRitualToil_PurgeMechanitesPlayer(PsychicRitualRoleDef invokerRole)
        {
            this.invokerRole = invokerRole;
        }

        public override void Start(PsychicRitual psychicRitual, PsychicRitualGraph parent)
        {
            Pawn pawn = psychicRitual.assignments.FirstAssignedPawn(this.invokerRole);
            if (pawn == null)
            {
                return;
            }
            if (TheFleshTools.anomalyShutOff()) return;
            this.CleanMechanites(psychicRitual);
            Find.LetterStack.ReceiveLetter("CleanRitualCompleteLabel".Translate(psychicRitual.def.label),"CleanRitualCompleteText".Translate(pawn, psychicRitual.def.Named("RITUAL"),
                (psychicRitual.PowerPercent>=WEAKEN_THRESHOLD ? $"\n\n{"AdditionalRitualRewardTF".Translate()}" : string.Empty),
                (psychicRitual.PowerPercent>=FC_DELAY_PROPAGATION_THRESHOLD ? $"\n\n{"AdditionalRitualRewardDelayCore".Translate()}" : string.Empty)), LetterDefOf.PositiveEvent,LookTargets.Invalid, null, null, null, null, 0, true);
        }

        private void CleanMechanites(PsychicRitual rit)
        {
            float effectiveness = rit.PowerPercent;
            List<Pawn> aberrants = rit.Map.mapPawns.AllPawnsSpawned.ToList<Pawn>();
            while (aberrants.Count > 0)
            {
                Pawn potential = aberrants.PopFront();
                if (TheFleshTools.isInfected(potential))
                {
                    potential.health.RemoveHediff(potential.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.tfInfection));
                    
                }
                if (effectiveness >= WEAKEN_THRESHOLD && TheFleshTools.isInfected(potential,true))
                {
                    potential.health.AddHediff(InternalDefOf.tfHoraxWeaken);
                }
            }
            if (effectiveness >= FC_DELAY_PROPAGATION_THRESHOLD)
            {
                Building? core = rit.Map.listerBuildings.allBuildingsNonColonist.Where((Building b) => b.def == InternalDefOf.tfFleshClusterCore).FirstOrDefault();
                if (core != null)
                {
                    CompFleshClusterCore coreComp = ((tfBuilding_FleshmassCore)core).GetComp<CompFleshClusterCore>();
                    coreComp.ResetCooldown();
                    ((tfBuilding_FleshmassCore)core).PropagationSpawnsThisTier = 0;
                }
                List<Building> gestators = rit.Map.listerBuildings.allBuildingsNonColonist.Where((Building c) => c.def == InternalDefOf.FleshClusterGestator).ToList();
                foreach (Building gestator in gestators)
                {
                    CompFleshClusterGestator gest = ((tfBuilding_FleshClusterGestator)gestator).GetComp<CompFleshClusterGestator>();
                    gest.ResetSpawnCooldown();
                }
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look<PsychicRitualRoleDef>(ref this.invokerRole, "invokerRole");
        }

        public PsychicRitualRoleDef invokerRole;

    }
}
