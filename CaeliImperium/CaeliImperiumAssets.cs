using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using static CaeliImperium.CaeliImperiumContent.Items;
using RoR2.ExpansionManagement;
using RoR2.ContentManagement;
using CaeliImperium.Items;
using CaeliImperium.NetworkMessages;
using R2API;
using System;
using CaeliImperium.Bodies;
using RoR2.Skills;
using CaeliImperiumEntityStates.Test;
using CaeliImperium.Interactables;
using CaeliImperium.Stages;
using CaeliImperium.Components;
using CaeliImperium.ScriptableObjects;
using UnityEngine.Rendering.PostProcessing;
using CaeliImperium.Configs;

namespace CaeliImperium;

public static class CaeliImperiumAssets
{
    public static AssetBundle assetBundle;
    public static GameObject LemurianFireballGhost;
    public static GameObject LemurianBruiserMegaFireballGhost;
    public static GameObject VultureWindbladeProjectileGhost;
    public static GameObject MiniMushroomSporeGrenadeProjectile;
    public static GameObject MiniMushroomSporeGrenadeGhost;
    public static GameObject MinorConstructProjectileGhost;
    public static GameObject FlyingVerminSpitProjectileGhost;
    public static GameObject BellBallProjectileGhost;
    public static GameObject BellBallSmallProjectileGhost;
    public static GameObject GreaterWispProjectileGhost;
    public static GameObject HermitCrabBombProjectile;
    public static GameObject HermitCrabBombOptProjectile;
    public static GameObject HermitCrabBombGhost;
    public static GameObject HermitCrabBombOptGhost;
    public static GameObject BeetleQueenSpitProejctileGhost;
    public static GameObject ClayBossTarBallProjectileGhost;
    public static GameObject GrandparentBossBoulderProjectileGhost;
    public static GameObject GrandparentBossMiniBoulderProjectileGhost;
    public static GameObject PlayerCharacterMasterControllerPrefab;
    public static GameObject HuntressArrowRainIndicator;
    public static GameObject ClassicRunPrefab;
    public static GameObject IgniteOnKillExplosion;
    public static GameObject LoaderExplosion;
    public static GameObject LoaderBody;
    public static GameObject MercMaster;
    public static GameObject MercBody;
    public static GameObject CaptainBody;
    public static GameObject TreebotBody;
    public static GameObject MinorConstructBody;
    public static GameObject ExtractorUnitBody;
    public static GameObject VultureHunterBody;
    public static GameObject TitanGoldBody;
    public static GameObject FalseSonBossBody;
    public static GameObject FalseSonBossLunarShardBody;
    public static GameObject FalseSonBossBrokenLunarShardBody;
    public static GameObject BrotherBody;
    public static GameObject BrotherHurtBody;
    public static GameObject SolusHeartBody;
    public static GameObject SolusWingBody;
    public static GameObject MiniVoidRaidCrabBaseBody;
    public static GameObject MiniVoidRaidCrabPhase1Body;
    public static GameObject MiniVoidRaidCrabPhase2Body;
    public static GameObject MiniVoidRaidCrabPhase3Body;
    public static GameObject ReaperBody;
    public static GameObject ProvidenceBody;
    public static GameObject SimpleDotCrosshair;
    public static CharacterCameraParams StandardCharacterCameraParams;
    public static CharacterCameraParams StandardHugeCharacterCameraParams;
    public static GameObject GenericFootstepDust;
    public static GameObject GenericHugeFootstepDust;
    public static GameObject GenericLargeFootstepDust;
    public static GameObject LightSniperTargetVisualizer;
    public static DeployableSlot mercenaryGhostDeployable;
    public static GameObject EquipmentPicker;
    public static GameObject EquipmentPickerSlot;
    public static GameObject SpeedPathPrefab;
    public static GameObject GlobalSpeedPathPrefab;
    public static GameObject SpeedPathEndPrefab;
    public static GameObject LassoJoint;
    public static GameObject LassoEffect;
    public static EffectDef SuperSecretScreamEffect;
    public static SkillDef LassoTestSkill;
    public static ItemTag CannotbeCraftedFromMonsterChest;
    public static DccsPool ArenaMonstersDccsPool;
    public static Material Predict;
    public static Material DoesntPredict;
    public static Material Parriable;
    public static Material Staggered;
    public static SceneCollection Stage1;
    public static SceneCollection Stage2;
    public static SceneCollection Stage3;
    public static SceneCollection Stage4;
    public static SceneCollection Stage5;
    public static SceneCollection LoopStage1;
    public static SceneCollection LoopStage2;
    public static SceneCollection LoopStage3;
    public static SceneCollection LoopStage4;
    public static SceneCollection LoopStage5;
    public static ItemTierDef VoidTier1;
    public static ItemTierDef VoidTier2;
    public static ItemTierDef VoidTier3;
    public static ItemTierDef VoidBoss;
    public static ItemTierDef Lunar;
    public static MusicTrackDef MainMenuMusic;
    public static MusicTrackDef CharaceterSelectScreenMusic;
    public static PostProcessProfile NestPP;
    public static CIMusicTrackDef CaeliImperiumMainMenuMusic;
    public static Sprite CaeliImperiumLogo;
    public static GameObject MainCamera;
    public static SceneDef TitanicPlains;
    public static SurfaceDef MetalSurface;
    public static GameObject GlitchHUD;
    public static GameObject VoiceMessage;
    public static GameObject TitleController;
    public static Action<Material> onMaterialFound;
    public static R2API.DamageAPI.ModdedDamageType CannotHitstun;
    public static void Init()
    {
        assetBundle = AssetBundle.LoadFromFileAsync(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(CaeliImperiumPlugin.PluginInfo.Location), "assetbundles", "caeliimperiumassets")).assetBundle;
        SoundAPI.SoundBanks.Add(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(CaeliImperiumPlugin.PluginInfo.Location), "soundbanks", "CaeliImperiumBankOld.bnk"));
        SoundAPI.SoundBanks.Add(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(CaeliImperiumPlugin.PluginInfo.Location), "soundbanks", "CaeliImperiumBank.bnk"));
        CaeliImperiumUtils.AddMusic("Play_CaeliImperiumMusicSystem", "CaeliImperiumMusic");
        PlayerCharacterMasterControllerPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Core/PlayerMaster.prefab").WaitForCompletion();
        ClassicRunPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/ClassicRun/ClassicRun.prefab").WaitForCompletion();
        ClassicRunPrefab.AddComponent<CaeliImperiumExpansionRunComponent>();
        LemurianFireballGhost = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Lemurian/FireballGhost.prefab").WaitForCompletion();
        LemurianBruiserMegaFireballGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_LemurianBruiser.MegaFireballGhost_prefab).WaitForCompletion();
        VultureWindbladeProjectileGhost = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Vulture/WindbladeProjectileGhost.prefab").WaitForCompletion();
        MiniMushroomSporeGrenadeGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_MiniMushroom.SporeGrenadeGhost_prefab).WaitForCompletion();
        MiniMushroomSporeGrenadeProjectile = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_MiniMushroom.SporeGrenadeProjectile_prefab).WaitForCompletion();
        MinorConstructProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_MajorAndMinorConstruct.MinorConstructProjectileGhost_prefab).WaitForCompletion();
        FlyingVerminSpitProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_FlyingVermin.VerminSpitGhost_prefab).WaitForCompletion();
        BellBallProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Bell.BellBallGhost_prefab).WaitForCompletion();
        BellBallSmallProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Bell.BellBallSmallGhost_prefab).WaitForCompletion();
        GreaterWispProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_GreaterWisp.WispCannonGhost_prefab).WaitForCompletion();
        HermitCrabBombProjectile = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_HermitCrab.HermitCrabBombProjectile_prefab).WaitForCompletion();
        HermitCrabBombOptProjectile = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_HermitCrab.HermitCrabBombProjectile_opt_prefab).WaitForCompletion();
        HermitCrabBombGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_HermitCrab.HermitCrabBombGhost_prefab).WaitForCompletion();
        HermitCrabBombOptGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_HermitCrab.HermitCrabBombGhost_opt_prefab).WaitForCompletion();
        BeetleQueenSpitProejctileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_BeetleQueen.BeetleQueenSpitGhost_prefab).WaitForCompletion();
        ClayBossTarBallProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_ClayBoss.TarballGhost_prefab).WaitForCompletion();
        GrandparentBossBoulderProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Grandparent.GrandparentBoulderGhost_prefab).WaitForCompletion();
        GrandparentBossMiniBoulderProjectileGhost = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Grandparent.GrandparentMiniBoulderGhost_prefab).WaitForCompletion();
        LightSniperTargetVisualizer = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Railgunner.RailgunnerSniperTargetVisualizerLight_prefab).WaitForCompletion();
        ArenaMonstersDccsPool = Addressables.LoadAssetAsync<DccsPool>("RoR2/Base/arena/dpArenaMonsters.asset").WaitForCompletion();
        SimpleDotCrosshair = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/UI/SimpleDotCrosshair.prefab").WaitForCompletion();
        IgniteOnKillExplosion = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/IgniteOnKill/IgniteExplosionVFX.prefab").WaitForCompletion();
        StandardCharacterCameraParams = Addressables.LoadAssetAsync<CharacterCameraParams>("RoR2/Base/Common/ccpStandard.asset").WaitForCompletion();
        StandardHugeCharacterCameraParams = Addressables.LoadAssetAsync<CharacterCameraParams>("RoR2/Base/Common/ccpStandardHuge.asset").WaitForCompletion();
        MercMaster = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Merc/MercMonsterMaster.prefab").WaitForCompletion();
        MercBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Merc.MercBody_prefab).WaitForCompletion();
        CaptainBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Captain.CaptainBody_prefab).WaitForCompletion();
        TreebotBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Treebot.TreebotBody_prefab).WaitForCompletion();
        MinorConstructBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_MajorAndMinorConstruct.MinorConstructBody_prefab).WaitForCompletion();
        ExtractorUnitBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_ExtractorUnit.ExtractorUnitBody_prefab).WaitForCompletion();
        LoaderBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Loader.LoaderBody_prefab).WaitForCompletion();
        VultureHunterBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_VultureHunter.VultureHunterBody_prefab).WaitForCompletion();
        TitanGoldBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Titan.TitanGoldBody_prefab).WaitForCompletion();
        FalseSonBossBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_FalseSonBoss.FalseSonBossBody_prefab).WaitForCompletion();
        FalseSonBossLunarShardBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_FalseSonBoss.FalseSonBossBodyLunarShard_prefab).WaitForCompletion();
        FalseSonBossBrokenLunarShardBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_FalseSonBoss.FalseSonBossBodyBrokenLunarShard_prefab).WaitForCompletion();
        BrotherBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Brother.BrotherBody_prefab).WaitForCompletion();
        BrotherHurtBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Brother.BrotherHurtBody_prefab).WaitForCompletion();
        SolusHeartBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_SolusHeart.SolusHeartBody_prefab).WaitForCompletion();
        SolusWingBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_SolusWing.SolusWingBody_prefab).WaitForCompletion();
        MiniVoidRaidCrabBaseBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_VoidRaidCrab.MiniVoidRaidCrabBodyBase_prefab).WaitForCompletion();
        MiniVoidRaidCrabPhase1Body = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_VoidRaidCrab.MiniVoidRaidCrabBodyPhase1_prefab).WaitForCompletion();
        MiniVoidRaidCrabPhase2Body = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_VoidRaidCrab.MiniVoidRaidCrabBodyPhase2_prefab).WaitForCompletion();
        MiniVoidRaidCrabPhase3Body = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_VoidRaidCrab.MiniVoidRaidCrabBodyPhase3_prefab).WaitForCompletion();
        ReaperBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4_ReaperBoss.ReaperBossBody_prefab).WaitForCompletion();
        ProvidenceBody = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.ProvBody_prefab).WaitForCompletion();
        LoaderExplosion = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Loader.LoaderGroundSlam_prefab).WaitForCompletion();
        HuntressArrowRainIndicator = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressArrowRainIndicator_prefab).WaitForCompletion();
        GenericFootstepDust = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/GenericFootstepDust.prefab").WaitForCompletion();
        GenericHugeFootstepDust = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/GenericHugeFootstepDust.prefab").WaitForCompletion();
        GenericLargeFootstepDust = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/GenericLargeFootstepDust.prefab").WaitForCompletion();
        Stage1 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/sgStage1.asset").WaitForCompletion();
        Stage2 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/sgStage2.asset").WaitForCompletion();
        Stage3 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/sgStage3.asset").WaitForCompletion();
        Stage4 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/sgStage4.asset").WaitForCompletion();
        Stage5 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/sgStage5.asset").WaitForCompletion();
        LoopStage1 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/loopSgStage1.asset").WaitForCompletion();
        LoopStage2 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/loopSgStage2.asset").WaitForCompletion();
        LoopStage3 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/loopSgStage3.asset").WaitForCompletion();
        LoopStage4 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/loopSgStage4.asset").WaitForCompletion();
        LoopStage5 = Addressables.LoadAssetAsync<SceneCollection>("RoR2/Base/SceneGroups/loopSgStage5.asset").WaitForCompletion();
        VoidTier1 = Addressables.LoadAssetAsync<ItemTierDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common.VoidTier1Def_asset).WaitForCompletion();
        VoidTier2 = Addressables.LoadAssetAsync<ItemTierDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common.VoidTier2Def_asset).WaitForCompletion();
        VoidTier3 = Addressables.LoadAssetAsync<ItemTierDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common.VoidTier3Def_asset).WaitForCompletion();
        Lunar = Addressables.LoadAssetAsync<ItemTierDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common.LunarTierDef_asset).WaitForCompletion();
        MainCamera = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Core/Camera/Main Camera.prefab").WaitForCompletion();
        TitanicPlains = Addressables.LoadAssetAsync<SceneDef>("RoR2/Base/golemplains/golemplains.asset").WaitForCompletion();
        MetalSurface = Addressables.LoadAssetAsync<SurfaceDef>("RoR2/Base/Common/sdMetal.asset").WaitForCompletion();
        MainMenuMusic = Addressables.LoadAssetAsync<MusicTrackDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_MusicTrackDefs.muMenu_asset).WaitForCompletion();
        CharaceterSelectScreenMusic = Addressables.LoadAssetAsync<MusicTrackDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_MusicTrackDefs.muLogbook_asset).WaitForCompletion();
        NestPP = Addressables.LoadAssetAsync<PostProcessProfile>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_nest.ppSceneNest_asset).WaitForCompletion();
        GlitchHUD = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Prefabs/GlitchHUD.prefab");
        VoiceMessage = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Prefabs/VoiceMessage.prefab");
        TitleController = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/CaeliImperiumTitleController.prefab");
        CaeliImperiumMainMenuMusic = assetBundle.LoadAsset<CIMusicTrackDef>("Assets/CaeliImperium/cmtdCIMainMenu.asset");
        CaeliImperiumLogo = assetBundle.LoadAsset<Sprite>("Assets/CaeliImperium/caeliLogo1.png");
        SuperSecretScreamEffect = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Effects/SuperSecretScreamEffect.prefab").RegisterEffect();
        DrawSpeedPath = assetBundle.LoadAsset<CIItemDef>("Assets/CaeliImperium/Items/DrawSpeedPath.asset").RegisterItemDef(DrawSpeedPathEvents.Init);
        HealReceivedDamage = assetBundle.LoadAsset<CIItemDef>("Assets/CaeliImperium/Items/HealReceivedDamage.asset").RegisterItemDef(HealReceivedDamageEvents.Init);
        InfiniteSecondarySkillCharges = assetBundle.LoadAsset<CIItemDef>("Assets/CaeliImperium/Items/InfiniteSecondarySkillCharges.asset").RegisterItemDef(InfiniteSecondarySkillChargesEvents.Init);
        //BribeEnemiesAndBuffMinions = assetBundle.LoadAsset<CIItemDef>("Assets/CaeliImperium/Items/BribeEnemiesAndBuffMinions.asset").RegisterItemDef(BribeEnemiesAndBuffMinionsEvents.Init);
        //InflictIrradiatedOnHit = assetBundle.LoadAsset<CIItemDef>("Assets/CaeliImperium/Items/InflictIrradiatedOnHit.asset").RegisterItemDef(InflictIrradiatedOnHitEvents.Init);
        BomberWisp2Events.BodyPrefab = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Bodies/BomberWisp2/CIBomberWisp2Body.prefab").RegisterBody(BomberWisp2Events.Init, Configs.BomberWispConfigs.sectionName);
        //ClaySwordsmanEvents.BodyPrefab = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Bodies/ClaySwordsman/CIClaySwordsmanBody.prefab").RegisterBody(ClaySwordsmanEvents.Init);
        //VictorEvents.BodyPrefab = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Bodies/Victor/Character/CIVictorBody.prefab").RegisterBody(VictorEvents.Init);
        if (CaeliImperiumConfigs.AlphaContent.Value)
        {
            try
            {
                DoomguyEvents.BodyPrefab = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Bodies/Doomguy/CIDoomguyBody.prefab").RegisterBody(DoomguyEvents.Init);
            }
            catch (Exception e)
            {
                CaeliImperiumPlugin.Log.LogError(e);
            }
        }
        
        CannotbeCraftedFromMonsterChest = ItemAPI.AddItemTag("CannotbeCraftedFromMonsterChest");
        MonsterChestEvents.MonsterChest = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Interactables/MonsterChest/MonsterChest.prefab").RegisterNetworkPrefab(MonsterChestEvents.Init, Configs.MonsterChestConfigs.sectionName);
        PipelineRefineryEvents.PipelineRefinery = assetBundle.LoadAsset<GameObject>("Assets/CaeliImperium/Interactables/PipelineRefinery/Refinery/PipelineRefinery.prefab").RegisterNetworkPrefab(PipelineRefineryEvents.Init);
        //GooseRunnerEvents.sceneDef = assetBundle.LoadAsset<SceneDef>("Assets/CaeliImperium/Stages/GooseRunner/ci_gooserunner.asset").RegisterSceneDef(GooseRunnerEvents.Init);
        CaeliImperiumPlugin.expansionDef = assetBundle.LoadAsset<ExpansionDef>("Assets/CaeliImperium/CaeliImperiumExpansion.asset").RegisterExpansionDef();
        CaeliImperiumPlugin.expansionDef.disabledIconSprite = Addressables.LoadAssetAsync<Sprite>("RoR2/Base/Common/MiscIcons/texUnlockIcon.png").WaitForCompletion();
        CaeliImperiumPlugin.expansionDef.runBehaviorPrefab = null;
        CannotHitstun = DamageAPI.ReserveDamageType();
        R2API.Networking.NetworkingAPI.RegisterMessageType<HealReceivedDamageHealRateReportMessage>();
        R2API.Networking.NetworkingAPI.RegisterMessageType<DestroyNetworkObjectNetMessage>();
        R2API.Networking.NetworkingAPI.RegisterMessageType<AddTimeBuffAndResetTimerForAllStacksNetMessage>();
        R2API.Networking.NetworkingAPI.RegisterMessageType<SetClientBuffCountNetMessage>();
        //R2API.Networking.NetworkingAPI.RegisterMessageType<VictorChargeMessage>();
        //R2API.Networking.NetworkingAPI.RegisterMessageType<VictorDamageDealtMessage>();
        foreach (Material material in assetBundle.LoadAllAssets<Material>())
        {
            onMaterialFound?.Invoke(material);
            if (material.name == "matDoesntPredict") DoesntPredict = material;
            if (material.name == "matPredict") Predict = material;
            if (material.name == "matParriable") Parriable = material;
            if (material.name == "matStaggered") Staggered = material;
            if (!material.shader.name.StartsWith("StubbedRoR2"))
            {
                continue;
            }
            string shaderName = material.shader.name.Replace("StubbedRoR2", "RoR2") + ".shader";
            if (shaderName == "Hopoo Games/Deferred/Standard-Non-Cel") continue;
            Shader replacementShader = Addressables.LoadAssetAsync<Shader>(shaderName).WaitForCompletion();
            if (replacementShader)
            {
                int renderPath = material.renderQueue;
                material.shader = replacementShader;
                material.renderQueue = renderPath;
            }
        }
        ContentManager.collectContentPackProviders += (addContentPackProvider) =>
        {
            addContentPackProvider(new CaeliImperiumContent());
        };
    }
}
public enum BaseFootstepDustType
{
    Generic,
    GenericHuge,
    GenericLarge
}
public enum BaseCCPType
{
    Standard,
    StandardHuge
}
public enum BaseCrosshairType
{
    SimpleDot
}
