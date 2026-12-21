using RimWorld;
using RimWorld.Planet;
using System.Text;
using Verse;
using Verse.AI.Group;
using Verse.Noise;
using Verse.Sound;

namespace TheFlesh.FleshCluster
{
    public class tfBuilding_FleshmassCore : Building
    {
        #region fields
        
        /// <summary>
        /// Cortier of 0 is only when the building spawns in. assuming normal logic, the building will automatically skip to at least tier 1
        /// after a short delay. 
        /// </summary>
        private int coreTier = 0;
        private int propagationSpawnsThisTier = 0;
        private Lord defendCoreLord;
        [Unsaved(false)]
        private List<Pawn> cachedLordPawns;
        private const int SKIPS_MAX = 3;
        private const int MAX_TIER = 5;
        private const float AUTO_MAX_WEALTH_FLOOR = 1000000f;
        private const int PROP_BUILDING_SPAWNRADIUS_MULT = 8;
        private const int PROP_CORE_PAWN_SPAWN_RADIUS_CELLS = 5;

        public int FleshCoreTier {  get { return coreTier; } }
        public int FleshCoreMAXTier { get { return MAX_TIER; } }
        public int PropagationSpawnsThisTier { get { return this.propagationSpawnsThisTier; } set { this.propagationSpawnsThisTier = value; }  }
        
        public Lord DefendCoreLord
        {
            get
            {
                if (this.defendCoreLord == null)
                {
                    this.defendCoreLord = LordMaker.MakeNewLord(base.Faction, new LordJob_DefendFleshClusterCore(this), base.Map, null);
                }
                return this.defendCoreLord;
            }
        }

        public static class FleshCoreSpawnGroups
        {
            public static readonly List<ThingDef[]> tieredSpawnBuildings = [Array.Empty<ThingDef>(),
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode],
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterGestator],
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterGestator, InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterIntestinalBuilding],
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele],
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele,ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele]];
            public static readonly List<PawnKindDef[]> tieredSpawnPawns = [Array.Empty<PawnKindDef>(),
            [PawnKindDefOf.Toughspike, PawnKindDefOf.Toughspike, PawnKindDefOf.Toughspike, PawnKindDefOf.Fingerspike, PawnKindDefOf.Fingerspike, InternalDefOf.tfSpiker],
            [InternalDefOf.tfBloater,InternalDefOf.tfBloater,InternalDefOf.tfBloater,InternalDefOf.tfBloater],
            [InternalDefOf.tfFleshHulk,InternalDefOf.tfBloater,InternalDefOf.tfBloater,InternalDefOf.tfBloater,PawnKindDefOf.Bulbfreak,PawnKindDefOf.Bulbfreak,PawnKindDefOf.Bulbfreak],
            [InternalDefOf.tfFleshHulk,InternalDefOf.tfFleshHulk,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfBloater,PawnKindDefOf.Bulbfreak],
            [InternalDefOf.tfFleshHulk,InternalDefOf.tfFleshHulk,InternalDefOf.tfFleshHulk,InternalDefOf.tfFleshHulk,InternalDefOf.tfFleshHulk,InternalDefOf.tfFleshHulk]];

            //Tiered spawns only used when a tier is reached. random spawns used whenever core propagates

            public static readonly List<ThingDef[]> randomPropBuildingSpawnsPerTier = [Array.Empty<ThingDef>(),
            [InternalDefOf.FleshClusterShriekingPillar,ThingDefOf.Fleshbulb,InternalDefOf.FleshClusterSensorNode],
            [InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterSensorNode,ThingDefOf.FleshmassSpitter],
            [InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterShriekingPillar, InternalDefOf.FleshClusterStele],
            [InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterSensorNode],
            [InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterIntestinalBuilding,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterStele,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar]];
            public static readonly List<PawnKindDef[]> randomPropPawnSpawnsPerTier = [Array.Empty<PawnKindDef>(),
            [PawnKindDefOf.Fingerspike,PawnKindDefOf.Trispike,PawnKindDefOf.Trispike],
            [InternalDefOf.tfSpiker,InternalDefOf.tfSpiker,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,PawnKindDefOf.Toughspike,PawnKindDefOf.Toughspike],
            [PawnKindDefOf.Toughspike,PawnKindDefOf.Toughspike,PawnKindDefOf.Bulbfreak,PawnKindDefOf.Bulbfreak,InternalDefOf.tfBloater,InternalDefOf.tfBloater],
            [InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,PawnKindDefOf.Bulbfreak,PawnKindDefOf.Bulbfreak,InternalDefOf.tfSpiker,InternalDefOf.tfSpiker,PawnKindDefOf.Trispike,PawnKindDefOf.Trispike,PawnKindDefOf.Trispike],
            [InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,PawnKindDefOf.Bulbfreak,InternalDefOf.tfBloater]];

        }


        /// <summary>
        /// As the core propagates and tiers up, it can afflict increasingly worse afflictions upon the colony.
        /// Do not call when tier is 0.
        /// </summary>
        private static class Propagation_Affliction
        {
            private delegate void Afflict_Callbacks(Map map, int tier);

            public static void TryAffliction(int tier, Map map, bool forceRaidResult = false)
            {
                //Afflictions by increasing roughness
                IntRange roughness = tier == 1 ? IntRange.Zero : new IntRange(0, tier - 1);
                Afflict_Callbacks afflictions = forceRaidResult ? Afflict_HordeRaids : Afflict_Animal;
                if (!forceRaidResult)
                {
                    afflictions += Afflict_BurstTrees_Sub;
                    afflictions += Afflict_WildMenInfected;
                    afflictions += Afflict_PsychicUnease;
                    afflictions += Afflict_HordeRaids;
                }
                //As tiers go up the minimum 'worst' affliction should be raised
                Delegate[] randAffliction = afflictions.GetInvocationList();
                randAffliction[forceRaidResult ? 0 : Math.Clamp(roughness.RandomInRange,(tier > 3) ? tier - 2 : 0, randAffliction.Length)].DynamicInvoke([map,tier]);
            }

            private static void Afflict_Animal(Map map, int tier)
            {
                float cpMult = tier * 150f;
                Pawn animal = map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.IsAnimal 
                    && TheFleshTools.isInfectible(p)
                    && p.kindDef.combatPower <= cpMult
                    && IncidentWorker_AnimalInsanityMass.AnimalUsable(p)
                ).RandomElement();
                if (animal == null) return;
                Messages.Message("TFClusterAnimalInfectMessage".Translate(), MessageTypeDefOf.NegativeHealthEvent, true);
                Hediff infection = TheFleshTools.TryInfectPawn(animal);
                infection.Severity = 0.94f;
                animal.health.AddHediff(HediffMaker.MakeHediff(HediffDefOf.Scaria,animal));
                animal.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter);
            }

            private static void Afflict_BurstTrees_Sub(Map map, int tier)
            {
                Afflict_BurstTrees(map, tier, false);
            }

            private static void Afflict_BurstTrees(Map map, int tier, bool isRecursion = false)
            {
                if (isRecursion)
                {
                    if (AllHarbingerTreesOnMap(map).Count == 0) return;
                    Thing tree = AllHarbingerTreesOnMap(map).First();
                    FilthMaker.TryMakeFilth(tree.PositionHeld, map, ThingDefOf.Filth_TwistedFlesh, 15, FilthSourceFlags.Unnatural, true);
                    SoundDefOf.FleshmassBirth.PlayOneShot(new TargetInfo(tree.PositionHeld, map));
                    Thing treeLoot = ThingMaker.MakeThing(ThingDefOf.Bioferrite);
                    treeLoot.stackCount = new IntRange(10, 30).RandomInRange;
                    GenPlace.TryPlaceThing(treeLoot, tree.Position, map, ThingPlaceMode.Near, null, null, null, 4);
                    IntVec3 treePos = tree.PositionHeld;
                    tree.Destroy(DestroyMode.Vanish);
                    Thing nxt = ThingMaker.MakeThing(InternalDefOf.FleshClusterShriekingPillar);
                    nxt.SetFaction(Faction.OfEntities);
                    GenSpawn.Spawn(nxt, treePos, map, WipeMode.Vanish);
                    Afflict_BurstTrees(map, tier, true);
                }
                else
                {
                    List<Thing> trees = AllHarbingerTreesOnMap(map);
                    if (trees.Count == 0) return;
                    Find.LetterStack.ReceiveLetter("TFClusterTreeBurstLabel".Translate(), "TFClusterTreeBurstText".Translate(), trees.Count >= 5 ? LetterDefOf.ThreatBig : LetterDefOf.ThreatSmall, null, 0, true);
                    Afflict_BurstTrees(map, tier, true);
                }
            }

            private static List<Thing> AllHarbingerTreesOnMap(Map m) => m.listerThings.ThingsOfDef(ThingDefOf.Plant_TreeHarbinger);

            private static void Afflict_WildMenInfected(Map map, int tier)
            {
                for (int iter = 0; iter < tier; iter++)
                {
                    IntVec3 nextWalkinCell;
                    Faction formerFaction;
                    if (CellFinder.TryFindRandomEdgeCellWith((IntVec3 c) => map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Ignore, out nextWalkinCell) 
                        && Find.FactionManager.TryGetRandomNonColonyHumanlikeFaction(out formerFaction, false, true, TechLevel.Undefined, TechLevel.Undefined, false, false ))
                    {
                        DevelopmentalStage dStage = DevelopmentalStage.Adult;
                        PawnKindDef wildPerson = PawnKindDefOf.WildMan;
                        PawnGenerationContext pawnGenContext = PawnGenerationContext.NonPlayer;
                        PlanetTile? tile = new PlanetTile?(map.Tile);
                        Pawn result = PawnGenerator.GeneratePawn(new PawnGenerationRequest(wildPerson, formerFaction,pawnGenContext,tile,false,false,false,true,true,0,false,true,false,true,false,false,false,false,false,0,0,null,0,null,null,null,null,null,null,null,null,null,null,null,null,false));
                        result.SetFaction(null, null);
                        GenSpawn.Spawn(result, nextWalkinCell, map, WipeMode.VanishOrMoveAside);
                        FleshbeastUtility.TryGiveMutation(result, HediffDefOf.FleshWhip);
                        Hediff bloodHediff = result.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
                        FleshbeastUtility.TryGiveMutation(result, HediffDefOf.FleshWhip);
                        FleshbeastUtility.TryGiveMutation(result, HediffDefOf.FleshmassStomach);
                        //Adding mutations causes bloodloss so this should really never be null
                        if (bloodHediff != null) result.health.RemoveHediff(bloodHediff);
                        FleshbeastUtility.TryGiveMutation(result, HediffDefOf.FleshmassLung);
                        FleshbeastUtility.TryGiveMutation(result, HediffDefOf.FleshmassLung);
                        bloodHediff = result.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
                        if (bloodHediff != null) result.health.RemoveHediff(bloodHediff);
                        Hediff h = TheFleshTools.TryInfectPawn(result);
                        h.Tended(0.01f,0.02f);
                        TheFleshTools.TryAddSeverity(result, 0.8f);
                    }
                    Messages.Message("TFClusterWildWander".Translate(), MessageTypeDefOf.NegativeEvent, true);
                }
            }

            private static void Afflict_PsychicUnease(Map map, int tier)
            {
                Find.LetterStack.ReceiveLetter("TFClusterPsychicScrambleLBL".Translate(), "TFClusterPsychicScramble".Translate(), LetterDefOf.ThreatSmall, null, 0, true);

                List<Pawn> localPawns = map.mapPawns.FreeColonistsAndPrisoners.Where((Pawn p) => p.Spawned && 
                !(p.health.hediffSet.HasHediff(InternalDefOf.FleshPsychicUnease) || p.health.hediffSet.HasHediff(InternalDefOf.FleshPsychicScramble) || p.health.hediffSet.HasHediff(InternalDefOf.FleshCatatonic))
                ).ToList();
                foreach (Pawn p in localPawns)
                {
                    float psySensitivity = p.GetStatValue(StatDefOf.PsychicSensitivity, true);
                    if (psySensitivity < 0.01f) continue;
                    if (psySensitivity > 0.01f && psySensitivity < 0.60f) { p.health.AddHediff(InternalDefOf.FleshPsychicUnease); }
                    if (psySensitivity > 0.60f && psySensitivity < 1.3f) { p.health.AddHediff(InternalDefOf.FleshPsychicScramble); }
                    if (psySensitivity > 1.3f && psySensitivity < 2.0f) { p.mindState.mentalBreaker.TryDoMentalBreak("Massive Organism Psychic Organ", DefDatabase<MentalBreakDef>.GetNamed("DarkVisions")); }
                    //Psy sens above 200%
                    if (psySensitivity > 2.0f)
                    {
                        p.health.AddHediff(InternalDefOf.FleshCatatonic);
                        Find.LetterStack.ReceiveLetter("TFClusterCatatonicLBL".Translate(p.Name.ToString()), "TFClusterCatatonicText".Translate(p.Name.ToString()), LetterDefOf.ThreatSmall,new LookTargets(p));
                    }
                }
            }
            /// <summary>
            /// Only runs when at max tier and the affliction is rolled. Or when TryAffliction is called with the 'forceRaidResult' parameter set to true.
            /// </summary>
            /// <param name="map">Map where the flesh core resides</param>
            /// <param name="tier">core tier. redundant.</param>
            private static void Afflict_HordeRaids(Map map, int tier)
            {
                //As an example, if PlayerWealth is 120,000F:
                //Step 1 results in 4f. Casts to INT
                //Step 2 multiplies result by tier. So 4*5 = 20
                //Step 3 adds a random amount of extra spawns between 1 - (tier) so ~23
                int spawnCount = ((int)(Math.Round(WealthUtility.PlayerWealth / 30000f)) * tier) + new IntRange(1, tier * 2).RandomInRange;
                List<PawnKindDef> fleshbeasts = GenerateFleshbeastHordeKinds(spawnCount);
                PawnFlyer flyer = new PawnFlyer();
                List<Building> potentialSpawnPoints = TheFleshTools.FindValidSpawnBuildings(map);
                int pawnCountToSpawn = fleshbeasts.Count();
                if (pawnCountToSpawn > 0 && potentialSpawnPoints.Find((Building b) => b.def == InternalDefOf.tfFleshClusterCore) != null) Find.LetterStack.ReceiveLetter("TFClusterHorde".Translate(), "TFClusterHordeTXT".Translate(),LetterDefOf.ThreatBig,new LookTargets(potentialSpawnPoints.Find((Building b) => b.def == InternalDefOf.tfFleshClusterCore)));
                while (pawnCountToSpawn > 0)
                {
                    Building chosenBuilding = potentialSpawnPoints.RandomElement();
                    IntVec3 chosenSpawnPoint = chosenBuilding.Position;
                    CellRect cellRect = GenAdj.OccupiedRect(chosenSpawnPoint, Rot4.North, chosenBuilding.def.Size).ContractedBy(2);
                    IntVec3 randomCell = cellRect.RandomCell;
                    PawnGenerationRequest pgr = new(fleshbeasts.PopFront(), Faction.OfEntities);
                    Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
                    IntVec3 iv3;
                    CellFinder.TryFindRandomCellNear(chosenSpawnPoint, map, (chosenBuilding.def.size.x / 2) + (chosenBuilding.def == InternalDefOf.tfFleshClusterCore ? PROP_CORE_PAWN_SPAWN_RADIUS_CELLS : chosenBuilding.def.size.x / 2),
                        ((IntVec3 cell) => !cell.Fogged(map) && cell.Walkable(map) && !cell.Impassable(map)),
                        out iv3, -1);
                    requestedPawn.rotationTracker.FaceCell(iv3);
                    flyer = PawnFlyer.MakeFlyer(InternalDefOf.tfFleshbeastEmergenceFlyer, requestedPawn, iv3, null, null, false, new UnityEngine.Vector3?(randomCell.ToVector3() + new UnityEngine.Vector3(0f, 0f, -1f)), null, default(LocalTargetInfo));
                    GenSpawn.Spawn(requestedPawn, chosenSpawnPoint, map, WipeMode.Vanish);
                    LordMaker.MakeNewLord(Faction.OfEntities, new LordJob_FleshbeastAssault(), map, new List<Pawn> { requestedPawn });
                    SoundDefOf.Pawn_Fleshbeast_EmergeFromPitGate.PlayOneShot(chosenBuilding);
                    pawnCountToSpawn--;
                    Task.Delay(tier);
                }
            }

            private static List<PawnKindDef> GenerateFleshbeastHordeKinds(int count)
            {
                PawnKindDef[] possibleKinds = { PawnKindDefOf.Fingerspike, InternalDefOf.tfSpiker, PawnKindDefOf.Trispike, PawnKindDefOf.Toughspike, InternalDefOf.tfBloater, PawnKindDefOf.Bulbfreak, InternalDefOf.tfNewborn, InternalDefOf.tfFleshHulk };
                List<PawnKindDef> result = new List<PawnKindDef>();
                while (count > 0)
                {
                    result.Add(possibleKinds.RandomElement());
                    count--;
                }
                return result;
            }
        }

        #endregion

        #region utils
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look<int>(ref this.coreTier, "clusterTier", 0, false);
            Scribe_Values.Look<int>(ref this.propagationSpawnsThisTier, "propSpawnsThisTier", 0, false);
            Scribe_References.Look<Lord>(ref this.defendCoreLord, "defendCoreLord", false);
        }

        public bool AttemptPropagation()
        {
            IntRange randAffliction = new IntRange(0, 10);
            if (randAffliction.RandomInRange <= this.coreTier)
            {
                Propagation_Affliction.TryAffliction(this.coreTier, base.Map);
            }
            if (this.coreTier >= MAX_TIER && this.propagationSpawnsThisTier > MAX_TIER)
                Propagation_Affliction.TryAffliction(this.coreTier, base.Map, true);
            //Extra goodies for tiers
            switch (this.coreTier)
            {
                case 3:
                case 4:
                case MAX_TIER:
                    Propagate_SpawnProtectiveWalls(this,true);
                    break;
                case 0:
                    Propagate_SpawnProtectiveWalls(this,true);
                    Propagate_DeterminePowerFromWealth();
                    break;
                default:
                    break;
            }
            ThingDef[] propBuildings = FleshCoreSpawnGroups.randomPropBuildingSpawnsPerTier[this.coreTier];
            PawnKindDef[] propPawns = FleshCoreSpawnGroups.randomPropPawnSpawnsPerTier[this.coreTier];
            Propagate_TrySpawnBuildingsFor(propBuildings.Take(new IntRange(1, FleshCoreSpawnGroups.randomPropPawnSpawnsPerTier[this.coreTier].Count()).RandomInRange).ToArray());
            Propagate_TrySpawnPawnsFor(propPawns.Take(this.coreTier).ToArray());
            this.propagationSpawnsThisTier++;
            if (this.coreTier == MAX_TIER) Propagate_TryAndFogMap();
            Propagate_CheckTierReadiness();
            return true;
        }

        public override void PreSwapMap()
        {
            base.PreSwapMap();
            this.cachedLordPawns = new List<Pawn>();
            if (this.defendCoreLord != null)
            {
                this.cachedLordPawns.AddRange(this.defendCoreLord.ownedPawns);
            }
        }

        public override void PostSwapMap()
        {
            base.PostSwapMap();
            Lord lord = this.defendCoreLord;
            if (lord != null)
            {
                lord.RemovePawns(this.cachedLordPawns);
            }
            this.cachedLordPawns.RemoveAll((Pawn p) => !p.Spawned);
            this.defendCoreLord = null;
            this.DefendCoreLord.AddPawns(this.cachedLordPawns, true);
            this.cachedLordPawns = null;
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (!respawningAfterLoad && !base.BeingTransportedOnGravship)
            {
                if (base.Faction != Faction.OfEntities)
                {
                    this.SetFaction(Faction.OfEntities, null);
                }
            }
        }

        public override void Kill(DamageInfo? dinfo = null, Hediff exactCulprit = null)
        {
            IntVec3 positionHeld = base.PositionHeld;
            Map mapHeld = base.MapHeld;
            base.Kill(dinfo, exactCulprit);
            GameCondition pall = mapHeld.gameConditionManager.GetActiveCondition(GameConditionDefOf.GrayPall);
            if (pall != null) pall.End();

        }

        #endregion
        public override string GetInspectString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TFCoreTierLBL".Translate(this.FleshCoreTier));
            if (Prefs.DevMode) sb.AppendLine($"DEVMODE: Props This Tier: {this.propagationSpawnsThisTier}".Colorize(ColoredText.FactionColor_Hostile));
            sb.Append(base.GetInspectString());
            return sb.ToString();
        }

        #region Propagation and Spawning Logic
        /// <summary>
        /// Call this to check if the core is ready to tier up.
        /// </summary>
        private void Propagate_CheckTierReadiness()
        {
            if (this.propagationSpawnsThisTier > this.coreTier && (this.coreTier != MAX_TIER)) Propagate_TriggerNextTier();
        }
        private void Propagate_TriggerNextTier(bool isSilent = false)
        {
            if (this.coreTier < this.FleshCoreMAXTier)
            {
                if (!isSilent) Propagate_SendOverheadMessage("TFCoreTierUp".Translate());
                this.coreTier++;
                this.propagationSpawnsThisTier = 0;
                Propagate_TrySpawnTieredThingsFor(this.FleshCoreTier);
            }
            else
            {
                Log.Error("[TheFlesh]: Attempted to increase tiers, but we are already at the max tier!!");
            }
        }

        private void Propagate_SendOverheadMessage(string msg)
        {
            var looktarget = new LookTargets(this);
            Messages.Message(msg,looktarget,MessageTypeDefOf.NegativeEvent,true);
        }

        /// <summary>
        /// Checks to see if a given cell passes the requirements to propagate a fleshy building to.
        /// </summary>
        /// <param name="cell">The cell to check</param>
        /// <returns>True if a non-player-owned cell that is within map bounds and has a Light terrain affordance.</returns>
        private bool Propagate_IsValidCellToPropagateTo(IntVec3 cell)
        {
            bool flag = true;
            Building possibleEdifice = cell.GetEdifice(this.Map);
            flag = !cell.Impassable(this.Map);
            if (!cell.InBounds(this.Map)) flag = false;
            if (possibleEdifice != null && (possibleEdifice.Faction == Faction.OfPlayer || possibleEdifice.Faction == base.Faction)) flag = false;
            if (!cell.GetTerrain(this.Map).affordances.Contains(TerrainAffordanceDefOf.Light)) flag = false;
            return flag;
        }

        private void Propagate_TrySpawnTieredThingsFor(int tier)
        {
            ThingDef[] buildingsToSpawn = FleshCoreSpawnGroups.tieredSpawnBuildings.ElementAt(coreTier);
            PawnKindDef[] pawnsToSpawn = FleshCoreSpawnGroups.tieredSpawnPawns.ElementAt(coreTier);
            Propagate_TrySpawnBuildingsFor(buildingsToSpawn);
            Propagate_TrySpawnPawnsFor(pawnsToSpawn);
        }

        private void Propagate_TrySpawnBuildingsFor(ThingDef[] buildings)
        {
            int iter = 0;
            while (buildings.Length > iter)
            {
                ThingDef curBuilding = buildings[iter];
                Thing nxt = ThingMaker.MakeThing(curBuilding);
                iter++;
                nxt.SetFaction(Faction.OfEntities);
                IntVec3 coreCell = this.Position;
                IntVec3 nearestViable;
                if (CellFinder.TryFindRandomCellNear(coreCell,this.Map,((PROP_BUILDING_SPAWNRADIUS_MULT*this.FleshCoreTier) +
                    this.propagationSpawnsThisTier), 
                    ((IntVec3 c) => Propagate_IsValidCellToPropagateTo(c) && GenSpawn.CanSpawnAt(nxt.def,c,this.Map)),out nearestViable))
                {
                    GenSpawn.Spawn(nxt,nearestViable,this.Map,WipeMode.VanishOrMoveAside);
                    Propagate_CreateEffectsForBuildingSpawn(nearestViable);
                    if (curBuilding == ThingDefOf.FleshmassSpitter || curBuilding == InternalDefOf.FleshClusterSensorNode) Propagate_SpawnProtectiveWalls((Building)nxt);
                }
            }
        }

        private void Propagate_TryAndFogMap()
        {
            if (!base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.GrayPall)) base.Map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOf.GrayPall));
        }

        private void Propagate_TrySpawnPawnsFor(PawnKindDef[] pawns)
        {
            PawnFlyer flyer = new PawnFlyer();
            List<PawnKindDef> spawnPawns = pawns.ToList();
            List<Building> potentialSpawnPoints = TheFleshTools.FindValidSpawnBuildings(base.Map).Where((Building b) => b.Position.InBounds(base.Map)).ToList();
            int pawnCountToSpawn = pawns.Length;
            while (pawnCountToSpawn > 0)
            {
                Building chosenBuilding = potentialSpawnPoints.RandomElement();
                IntVec3 chosenSpawnPoint = chosenBuilding.Position;
                CellRect cellRect = GenAdj.OccupiedRect(chosenSpawnPoint, Rot4.North, chosenBuilding.def.Size);
                IntVec3 randomCell = cellRect.RandomCell;
                PawnGenerationRequest pgr = new(spawnPawns.PopFront(), base.Faction);
                Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
                IntVec3 iv3;
                CellFinder.TryFindRandomCellNear(chosenSpawnPoint, base.Map, (chosenBuilding.def.size.x / 2) + (chosenBuilding.def == InternalDefOf.tfFleshClusterCore ? PROP_CORE_PAWN_SPAWN_RADIUS_CELLS : chosenBuilding.def.size.x / 2),
                    ((IntVec3 cell) => !cell.Fogged(base.Map) && cell.Walkable(base.Map) && !cell.Impassable(base.Map)),
                    out iv3, -1);
                flyer = PawnFlyer.MakeFlyer(InternalDefOf.tfFleshbeastEmergenceFlyer, requestedPawn, iv3, null, null, false, new UnityEngine.Vector3?(randomCell.ToVector3() + new UnityEngine.Vector3(0f, 0f, -1f)), null, default(LocalTargetInfo));
                GenSpawn.Spawn(flyer, randomCell, base.Map, WipeMode.Vanish);
                this.DefendCoreLord.AddPawn(requestedPawn);
                SoundDefOf.Pawn_Fleshbeast_EmergeFromPitGate.PlayOneShot(chosenBuilding);
                pawnCountToSpawn--;
            }
        }

        /// <summary>
        /// Creates a flesh splatter and noise at a spawn position.
        /// </summary>
        /// <param name="pos">Source cell to spawn effects from</param>
        private void Propagate_CreateEffectsForBuildingSpawn(IntVec3 pos, int count = 10)
        {
            FilthMaker.TryMakeFilth(pos,base.Map,ThingDefOf.Filth_TwistedFlesh,count,FilthSourceFlags.Unnatural,true);
            SoundDefOf.FleshmassBirth.PlayOneShot(new TargetInfo(pos,base.Map));
        }

        private void Propagate_SpawnProtectiveWalls(Building defendSRC, bool isCore = false)
        {
            IEnumerable<IntVec3> cells = GenAdj.CellsAdjacent8Way(defendSRC);
            HashSet<IntVec3> firstLayer = new HashSet<IntVec3>();
            // First layer
            foreach (IntVec3 cell in cells)
            {
                if (!Propagate_IsValidCellToPropagateTo(cell)) continue;
                firstLayer.Add(cell);
                GenSpawn.Spawn(ThingDefOf.Fleshmass,cell,defendSRC.Map,WipeMode.VanishOrMoveAside);
            }
            // Extra layer if core
            if (isCore)
            {
                HashSet<IntVec3> secondLayer = new HashSet<IntVec3>();
                foreach (IntVec3 cell in firstLayer)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        for (int z = -1; z <= 1; z++)
                        {
                            if (x == 0 && z == 0) continue;
                            IntVec3 adjacent = new IntVec3(cell.x + x,0,cell.z + z);
                            if (firstLayer.Contains(adjacent) || !Propagate_IsValidCellToPropagateTo(adjacent)) continue;
                            if (defendSRC.Map.thingGrid.ThingsListAt(adjacent).Any(t => t.def == ThingDefOf.Fleshmass)) continue;
                            secondLayer.Add(adjacent);
                        }
                    }
                }
                foreach (IntVec3 cell in secondLayer)
                {
                    GenSpawn.Spawn(ThingDefOf.Fleshmass,cell,defendSRC.Map,WipeMode.VanishOrMoveAside);
                }
            }
            Propagate_CreateEffectsForBuildingSpawn(defendSRC.Position,40);
        }

        /// <summary>
        /// Runs only on the first time that the core propagates. This method checks to see if the core can skip waiting on certain tiers (multiplies speed) based on wealth.
        /// </summary>
        private void Propagate_DeterminePowerFromWealth()
        {
            //Every wealth interval should increase our threat factor
            float playerWealth = this.Map.wealthWatcher.WealthTotal;
            int skips = (playerWealth >= AUTO_MAX_WEALTH_FLOOR) ? this.FleshCoreMAXTier : Math.Clamp((int)Math.Floor(playerWealth / 70000f),1,SKIPS_MAX);
            while (skips > 0)
            {
                skips--;
                Task.Delay(100);
                Propagate_TriggerNextTier(true);
            }
        }


        #endregion
    }
}