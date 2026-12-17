using Verse;
using HarmonyLib;
using RimWorld;

namespace TheFlesh
{
    public class HarmonyPatches
    {
        public HarmonyPatches()
        {
            Log.Message("Constructing patches for The Flesh");
            return;
        }


        [StaticConstructorOnStartup]
        public static class HarmonyInit
        {
            static HarmonyInit()
            {
                HarmonyInit.harmonyInstance.PatchAll();
            }

            public static Harmony harmonyInstance = new Harmony("TheFlesh.HarmonyPatches");
        }

        #region Patches

        [HarmonyPatch(typeof(Pawn), "PostApplyDamage")]
        public static class PatchHediffComps
        {
            [HarmonyPostfix]
            public static void AddMechaniteInfectionOnHit(DamageInfo dinfo, Pawn __instance)
            {
                if (__instance == null || dinfo.Instigator == null) return;
                if (TheFleshTools.anomalyShutOff(true)) return;
                if (dinfo.Def.isRanged || dinfo.Def.isExplosive || dinfo.Def == DamageDefOf.AcidBurn) return;
                if (!TheFleshTools.isInfectible(__instance)) return;
                if (!TheFlesh.settings.spreadonHit._Value) return;
                if (TheFlesh.settings.onlySpreadOnBleed._Value && !(__instance.health.hediffSet.BleedRateTotal > 0f)) return;
                if (!Rand.Chance(TheFlesh.settings.chanceperhitToApply._Value)) return;
                //Check if attacker has infection
                bool hasBaseinf = ((Pawn)dinfo.Instigator).health.hediffSet.HasHediff(InternalDefOf.tfInfection);
                bool hasAdvinf = ((Pawn)dinfo.Instigator).health.hediffSet.HasHediff(InternalDefOf.tfInfection_entity);
                bool hasWhip = ((Pawn)dinfo.Instigator).health.hediffSet.HasHediff(HediffDef.Named("FleshWhip"));
                if (hasBaseinf || hasAdvinf || hasWhip)
                {
                    Hediff inff = __instance.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.tfInfection);
                    if (inff != null)
                    {
                        inff.Severity += TheFlesh.settings.severityPerHit._Value;
                    }
                    else
                    {
                        TheFleshTools.TryInfectPawn(__instance);
                    }
                }

            }
        }

        #endregion
        }
}
