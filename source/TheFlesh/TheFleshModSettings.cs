using System;
using UnityEngine;
using Verse;

namespace TheFlesh
{
    public class TheFleshModSettings : ModSettings
    {
        public TheFleshModSettings.Setting<bool> mi_zerg_enablecarriers = new TheFleshModSettings.Setting<bool>(false);
        public TheFleshModSettings.Setting<bool> alwaysAllyWithStarway = new TheFleshModSettings.Setting<bool>(true);
        public TheFleshModSettings.Setting<bool> spreadonHit = new TheFleshModSettings.Setting<bool>(true);
        public TheFleshModSettings.Setting<bool> allowInfectedFingerspikes = new TheFleshModSettings.Setting<bool>(true);
        public TheFleshModSettings.Setting<bool> enableSurpriseVisits = new TheFleshModSettings.Setting<bool>(true);
        public TheFleshModSettings.Setting<bool> lesserMindDrop = new TheFleshModSettings.Setting<bool>(false);
        public TheFleshModSettings.Setting<float> severityPerHit = new TheFleshModSettings.Setting<float>(0.03f);
        public TheFleshModSettings.Setting<float> chanceperhitToApply = new TheFleshModSettings.Setting<float>(0.7f);
        public TheFleshModSettings.Setting<float> surpriseextrachance = new TheFleshModSettings.Setting<float>(1.0f);
        public TheFleshModSettings.Setting<bool> enableFleshHordeAssault = new TheFleshModSettings.Setting<bool>(true);
        public TheFleshModSettings.Setting<bool> onlySpreadOnBleed = new TheFleshModSettings.Setting<bool>(false);

        public override void ExposeData()
        {
            this.mi_zerg_enablecarriers.ScribeExpose("tfmi_zergcancarrymechanites");
            this.alwaysAllyWithStarway.ScribeExpose("alwaysAlly");
            this.spreadonHit.ScribeExpose("alwaysHitSpread");
            this.enableSurpriseVisits.ScribeExpose("enablesurprisevisits");
            this.allowInfectedFingerspikes.ScribeExpose("allowSickFingers");
            this.chanceperhitToApply.ScribeExpose("onhitApplyChance");
            this.severityPerHit.ScribeExpose("tmsevperhit");
            this.lesserMindDrop.ScribeExpose("tfbossdropmid");
            this.surpriseextrachance.ScribeExpose("surpriseExtraChance");
            this.enableFleshHordeAssault.ScribeExpose("tfenableHordeAssault");
            this.onlySpreadOnBleed.ScribeExpose("tfOnlySpreadMechanitesOnBleedingHits");
            base.ExposeData();
        }
        public class Setting<T>
        {
            public Setting(T defaultValue) { Default = defaultValue; _Value = defaultValue; }
            public T Default { get; private set; }
            public void ScribeExpose(string k) => Scribe_Values.Look<T>(ref this._Value, k, this.Default, false);
            public T _Value;
        }
    }

    

    public class TheFlesh : Mod
    {
        public static TheFleshModSettings settings { get; private set; }

        public TheFlesh(ModContentPack content) : base(content)
        {
            settings = GetSettings<TheFleshModSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard lst = new Listing_Standard();

            lst.Begin(inRect);

            lst.GapLine();

            if (ModLister.GetActiveModWithIdentifier("Horo.BTEOTW.betweenthestars", true) != null)
            {
                lst.Label($"<color=#14a82d>{"TFMS_MI_BTS_Title".Translate()}</color>");
                lst.CheckboxLabeled("TFMS_MI_BTS_AASD_Title".Translate(), ref settings.alwaysAllyWithStarway._Value, "TFMS_MI_BTS".Translate());
                lst.GapLine();
            }

            

            if (ModLister.GetActiveModWithIdentifier("mustard1557.musc.zerg", true) != null)
            {
                lst.Label($"<color=#14a82d>{"TFMS_MI_ZERG_Title".Translate()}</color>");
                lst.CheckboxLabeled("TFMS_MI_ZERG_EZC_Title".Translate(), ref settings.mi_zerg_enablecarriers._Value, $"<color=#f57842>{"TFMS_RESTART".Translate()}</color>{"TFMS_MI_ZERG".Translate()}");
                lst.GapLine();
            }



            lst.CheckboxLabeled("TFMS_Contactor_Title".Translate(), ref settings.spreadonHit._Value, "TFMS_Contactor".Translate());
            
            if (settings.spreadonHit._Value)
            {
                lst.Label($"Chance per hit to spread infection: {(settings.chanceperhitToApply._Value * 100f):F0}% (The default amount is 70%)");
                settings.chanceperhitToApply._Value = lst.Slider(settings.chanceperhitToApply._Value, 0f, 1f);

                lst.Label($"Severity per hit on infected creatures: {(settings.severityPerHit._Value * 100f):F0}% (The default amount is 3%)");
                settings.severityPerHit._Value = lst.Slider(settings.severityPerHit._Value, 0f, 1f);

                lst.CheckboxLabeled("TFMS_BLOODONLY".Translate(), ref settings.onlySpreadOnBleed._Value, "TFMS_BLOODONLY_DESC".Translate());
            }
            
            lst.GapLine();

            lst.CheckboxLabeled("TFMS_Fingers_Title".Translate(), ref settings.allowInfectedFingerspikes._Value, $"<color=#f57842>{"TFMS_RESTART".Translate()}</color>{"TFMS_Fingers".Translate()}");
            lst.CheckboxLabeled("TFMS_Surprises_Title".Translate(), ref settings.enableSurpriseVisits._Value, "TFMS_Surprises".Translate());
            if (settings.enableSurpriseVisits._Value)
            {
                lst.Label($"{"TFMS_ExtraSurpriseRoll_Title".Translate()}: {(settings.surpriseextrachance._Value * 100f):F0}% (The Default is 100%)");
                settings.surpriseextrachance._Value = lst.Slider(settings.surpriseextrachance._Value, 0f, 1f);
            }
            lst.CheckboxLabeled("TFMS_NEDrops_Title".Translate(), ref settings.lesserMindDrop._Value, "TFMS_NEDrops".Translate());
            lst.CheckboxLabeled("TFMS_TFHORDE_Title".Translate(), ref settings.enableFleshHordeAssault._Value, "TFMS_TFHORDE".Translate());



            lst.End();
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "The Flesh";
        }
    }
}
