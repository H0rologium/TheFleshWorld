using RimWorld;
using UnityEngine;
using Verse;

namespace TheFlesh
{
    [StaticConstructorOnStartup]
    public static class TheFleshTools
    {
        #region Methods

        public static Hediff TryInfectPawn(Pawn victim)
        {
            Hediff activeinfection = victim.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.tfInfection);
            if (activeinfection == null) activeinfection = victim.health.AddHediff(InternalDefOf.tfInfection);
            //Please don't check the commit history its embarassing how long that lasted for
            return activeinfection;
        }

        public static void TryAddSeverity(Pawn victim, float severity = 1f)
        {
            victim.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.tfInfection).Severity += severity;
        }

        public static List<Building> FindValidSpawnBuildings(Map map)
        {
            List<Building> results = map.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.FleshClusterIntestinalBuilding)
                .Concat(map.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.tfFleshClusterCore))
                .Where(b => b.Spawned && b.Map == map && b.Position.InBounds(b.Map)).ToList();
            return results;
        }

        public static PawnKindDef GetReshapedPawnKindFor(Pawn p)
        {
            PawnKindDef result;

            result = (p.kindDef == PawnKindDef.Named("Boomalope")) ? InternalDefOf.tfBloater : InternalDefOf.tfNewborn;
            if (ModsConfig.BiotechActive) result = p.kindDef == PawnKindDef.Named("Toxalope") ? InternalDefOf.tfBloater : result;
            result = (p.kindDef == PawnKindDef.Named("Thrumbo")) ? InternalDefOf.tfTwistedThrumbo : result;
            return result;
        }

        #endregion

        #region Checks
        public static bool isInfectible(Pawn victim)
        {
            if (ModsConfig.OdysseyActive) if (victim.kindDef == PawnKindDef.Named("AlphaThrumbo")) return false;
            Hediff hasHediff = victim.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.tfMechanitePurgerAdv);
            Hediff hasEntityHediff = victim.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.tfInfection_entity);
            RaceProperties rProps = victim.RaceProps;
            return (victim.Spawned &&
                rProps.IsFlesh &&
                hasHediff == null &&
                hasEntityHediff == null &&
                !victim.Dead &&
                !rProps.IsAnomalyEntity &&
                !rProps.Dryad &&
                !rProps.IsDrone &&
                !rProps.IsMechanoid &&
                !rProps.IsWorkMech
                );
        }

        public static bool isInfected(Pawn victim)
        {
            return (victim.health.hediffSet.HasHediff(InternalDefOf.tfInfection));
        }

        public static bool isInfected(Pawn victim, bool entitySpecific)
        {
            //IsEntity uses FACTION checking too
            return (victim.health.hediffSet.HasHediff(InternalDefOf.tfInfection_entity) && (victim.IsEntity == entitySpecific || entitySpecific == (victim.Faction == Faction.OfHoraxCult)));
        }

        public static bool isDaytime(float curGameHour)
        {
            return (curGameHour >= 5f && curGameHour <= 18f);
        }

        public static bool isDawning(float curGameHour)
        {
            return (curGameHour >= 3f && curGameHour < 5f);
        }

        public static bool isReadytoDie(Pawn victim)
        {
            return !(victim.HasDeathRefusalOrResurrecting || victim.Deathresting);
        }

        /// <summary>
        /// Checks if anomalous events are turned off. Does not check if anomaly is active or not.
        /// </summary>
        /// <param name="ignoreAmbientHorror">setting this to true will cause this method to ignore if ambient horror mode is on or not</param>
        /// <returns> true if ambient horror is on, or if the anomaly ending was reached and the connection to the void was disrupted</returns>
        public static bool anomalyShutOff(bool ignoreAmbientHorror=false)
        {
            return ((Find.Anomaly.AmbientHorrorMode && !ignoreAmbientHorror) || Find.Anomaly.LevelDef == MonolithLevelDefOf.Disrupted);
        }

        #endregion
    }
}
