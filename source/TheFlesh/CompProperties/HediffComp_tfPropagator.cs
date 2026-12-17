using RimWorld;
using TheFlesh.CompProperties;
using Verse;

namespace TheFlesh.CompProperties
{
    public class HediffComp_tfPropagator : HediffComp
    {
        #region Fields
        private static readonly IntRange SpikerCount = new IntRange(0, 2);
        private static readonly IntRange FingerCount = new IntRange(0, 1);
        private static readonly IntRange BloodFilthCountRange = new IntRange(1, 2);
        private float totalBodyDamageTaken;
        private const int SpawnDmgThreshHoldIncrements = 25;

        #endregion

        public override void Notify_PawnPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            if (!this.Pawn.Spawned) return;
            float preNum = this.totalBodyDamageTaken;
            this.totalBodyDamageTaken += totalDamageDealt;
            if ((int)preNum / SpawnDmgThreshHoldIncrements < this.totalBodyDamageTaken / SpawnDmgThreshHoldIncrements)
            {
                int randomFingerInRange = new IntRange(1,2).RandomInRange;
                RimWorld.Faction fac = this.Pawn.Faction;
                PawnGenerationContext ctx = PawnGenerationContext.NonPlayer;
                if (randomFingerInRange > 0)
                {
                    SpawnMinions(randomFingerInRange, PawnKindDefOf.Fingerspike, fac, ctx);
                    FleshbeastUtility.MeatSplatter(HediffComp_tfPropagator.BloodFilthCountRange.RandomInRange, this.Pawn.PositionHeld, this.Pawn.MapHeld, FleshbeastUtility.MeatExplosionSize.Small);
                    FilthMaker.TryMakeFilth(this.Pawn.PositionHeld, this.Pawn.MapHeld, ThingDefOf.Filth_TwistedFlesh, 1, FilthSourceFlags.None, true);
                }
                DrainBody(this.Pawn);
            }
        }

        private void SpawnMinions(int count, PawnKindDef pawnType, Faction faction, PawnGenerationContext pawntext)
        {
            count--;
            Pawn spawnPawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(pawnType, faction, pawntext, null, true, false, false, false, true, 0f, false, false, false, false, false, false, false, false, false, 0f, 0f, null, 0f, null, null, null, null, null, null, null, null, null, null, null));
            GenSpawn.Spawn(spawnPawn, this.Pawn.PositionHeld, this.Pawn.MapHeld, WipeMode.VanishOrMoveAside);
            FleshbeastUtility.SpawnPawnAsFlyer(spawnPawn, this.Pawn.MapHeld, this.Pawn.PositionHeld, 2, true);
            spawnPawn.health.RemoveAllHediffs();
            spawnPawn.health.AddHediff(InternalDefOf.tfDecayingFB, null, null, null);
            if (count > 0)
            {
                SpawnMinions(count, pawnType, faction, pawntext);
            }
        }

        private void DrainBody(Pawn p)
        {
            float consummationAmount = 0.05f;
            float hunger = p.needs.food.CurLevel;
            float rest = p.needs.rest.CurLevel;
            if (hunger > consummationAmount)
            {
                p.needs.food.CurLevel -= consummationAmount;
                return;
            }
            if (rest > consummationAmount)
            {
                p.needs.rest.CurLevel -= consummationAmount;
                return;
            }
            if (!p.health.hediffSet.HasHediff(InternalDefOf.HeartAttack)) p.health.AddHediff(InternalDefOf.HeartAttack);
        }
    }
}
