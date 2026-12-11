using RimWorld;
using Verse;
using Verse.AI.Group;
using Verse.AI;

namespace TheFlesh.FleshCluster
{
    public class LordToil_DefendFleshClusterCore : LordToil
    {
        private const int LOITER_RAD_BASE_CELLS = 30;
        private const int LOITER_MULT_PER_TIER = 8;
        private const int SWITCH_DEFEND_POINT_INTERVAL_TICKS = 3600;
        public LordToilData data; 
        private LordToilData_DefendFleshClusterCore Data 
        {
            get
            {
                return (LordToilData_DefendFleshClusterCore)this.data;
            }
        }

        private LordToil_DefendFleshClusterCore()
        {
            this.data = new LordToilData_DefendFleshClusterCore();
        }

        public LordToil_DefendFleshClusterCore(tfBuilding_FleshmassCore core) : this()
        {
            this.Data.core = core;
        }

        public override void UpdateAllDuties()
        {
            foreach (Pawn p in this.lord.ownedPawns)
            {
                this.UpdateDefendPoint(p);
            }
        }

        public override void LordToilTick()
        {
            if (this.Data.core.DestroyedOrNull()) { base.Map.lordManager.RemoveLord(this.lord); return; }
            foreach (Pawn p in this.lord.ownedPawns) { if (p.IsHashIntervalTick(SWITCH_DEFEND_POINT_INTERVAL_TICKS)) this.UpdateDefendPoint(p); }
        }

        private void UpdateDefendPoint(Pawn pawn)
        {
            if (pawn.mindState == null || pawn.mindState.CombatantRecently) return;
            IntVec3 iv3 = this.Data.core.Position;
            int i = 0;
            for (i = 0; i < 100; i++)
            {
                bool flag = false;
                foreach (IntVec3 iv2 in GenAdj.CardinalDirections)
                {
                    IntVec3 iv = iv3 + iv2;
                    if (iv.InBounds(base.Map) && iv.Standable(base.Map) && pawn.CanReach(iv, PathEndMode.OnCell, Danger.Deadly, false, true, TraverseMode.ByPawn))
                    {
                        flag = true; 
                        break;
                    }
                }
                if (flag) break;
            }
            iv3 = (i == 100 || iv3 == IntVec3.Invalid) ? this.Data.core.Position : iv3;
            pawn.mindState.duty = new PawnDuty(InternalDefOf.DefendFleshClusterCore, iv3, -1f);
            pawn.mindState.duty.focusSecond = iv3;
            pawn.mindState.duty.radius = LOITER_RAD_BASE_CELLS+(this.Data.core.FleshCoreTier*LOITER_MULT_PER_TIER);
            pawn.mindState.duty.wanderRadius = (LOITER_RAD_BASE_CELLS + this.Data.core.FleshCoreTier);
        }

        public override void Notify_PawnDamaged(Pawn victim, DamageInfo dinfo)
        {
            if (dinfo.Instigator == null || !victim.HostileTo(dinfo.Instigator)) return;
            this.lord.Notify_PawnLost(victim, PawnLostCondition.LeftVoluntarily, null);
            victim.mindState.enemyTarget = dinfo.Instigator;
            victim.mindState.lastEngageTargetTick = Find.TickManager.TicksGame;
            victim.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }
    }
}
