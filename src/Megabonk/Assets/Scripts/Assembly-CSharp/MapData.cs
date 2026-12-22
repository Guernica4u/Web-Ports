// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5198

using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.MapsAndStages;
using System;
using UnityEngine;

public partial class MapData : UnlockableBase
{
    public StageData[] stages; // 0x50
    public EMap eMap; // 0x58
    public Texture icon; // 0x60
    public Texture mapIconBig; // 0x68
    public EMapType mapType; // 0x70
    public MyAchievement achievementRequirement; // 0x78
    public int unlockOrder; // 0x80
    public GameObject[] shrines; // 0x88
    public RandomMapObject[] randomObjectsOverride; // 0x90
    public float numShrinesMultiplier; // 0x98
    public float numChestsMultiplier; // 0x9c
    public float numShrinesPotsAndOtherMultiplier; // 0xa0
    public float stageDuration; // 0xa4
    public AudioClip ambience; // 0xa8
    public MusicTrack[] musicTracks; // 0xb0
    public MusicTrack bossTrack; // 0xb8
    public bool isWaterDamaging; // 0xc0
    public Material finalStageMaterial; // 0xc8
    // RVA: 0x388410 VA: 0x180388410 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x38B470 VA: 0x18038B470 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.achievementRequirement;
    }
    // RVA: 0x384720 VA: 0x180384720 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        return null;
    }
    // RVA: 0x38B480 VA: 0x18038B480 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "MAP", "Map", true);
        return text1;
    }
    // RVA: 0x38B410 VA: 0x18038B410 Slot: 12
    public override string GetInternalName()
    {
        Type type1 = typeof(EMap);
        EMap eMap1 = this.eMap;
        string text1 = (eMap1).ToString();
        return text1;
    }
    // RVA: 0x38B4F0 VA: 0x18038B4F0
    public MapData() : base()
    {
        this.numShrinesMultiplier = 1.0f;
        this.numChestsMultiplier = 1.0f;
        this.numShrinesPotsAndOtherMultiplier = 1.0f;
        this.stageDuration = 600.0f;
    }
}
