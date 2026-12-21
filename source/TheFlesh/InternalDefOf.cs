using RimWorld;
using Verse;
using Verse.AI;

namespace TheFlesh
{
    [DefOf]
    public static class InternalDefOf
    {
        static InternalDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
        }
        public static ThingDef FleshLairSpawner;
        public static ThingDef tfMindPitGate;
        public static ThingDef tfMechaniteSerum;
        public static ThingDef DyingFleshMind;
        public static ThingDef tfFleshClusterCore;
        public static ThingDef FleshClusterSpawner;
        public static ThingDef FleshClusterSensorNode;
        public static ThingDef FleshClusterShriekingPillar;
        public static ThingDef FleshClusterGestator;
        public static ThingDef FleshClusterStele;
        public static ThingDef FleshClusterIntestinalBuilding;
        public static ThingDef HemogenExtractor;

        public static FactionDef SWBioDivision;

        public static HediffDef HeartAttack;
        public static HediffDef tfInfection;
        public static HediffDef tfInfection_entity;
        public static HediffDef tfMechanitePurgerAdv;
        public static HediffDef tfHoraxWeaken;
        public static HediffDef FleshPsychicScramble;
        public static HediffDef tfDecayingFB; 
        public static HediffDef FleshPsychicUnease;
        public static HediffDef FleshCatatonic;

        public static PawnKindDef tfNewborn;
        public static PawnKindDef tfBloater;
        public static PawnKindDef tfPolymeri;
        public static PawnKindDef tfFleshHulk;
        public static PawnKindDef tfSpiker;
        public static PawnKindDef tfTwistedThrumbo;

        public static GameConditionDef GCFleshDayBreak;
        public static GameConditionDef FleshDayBreak_Onset;
        public static WeatherDef FleshDayBreak;

        public static EffecterDef tFleshMindDeath;

        public static DutyDef DefendFleshClusterCore;

        public static ThoughtDef Thought_FleshShriekerHeard;

        public static ThingDef tfFleshbeastEmergenceFlyer;

        public static JobDef TakeHemogenOutOfExtractor;
    }
}
