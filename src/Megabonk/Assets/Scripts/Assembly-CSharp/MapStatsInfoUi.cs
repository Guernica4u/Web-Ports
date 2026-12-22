// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5095

using Assets.Scripts.Game.Other;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MapStatsInfoUi : MonoBehaviour
{
    public TextMeshProUGUI t_mapName; // 0x20
    public TextMeshProUGUI t_mapRuns; // 0x28
    public TextMeshProUGUI t_tier; // 0x30
    public TextMeshProUGUI t_highscore; // 0x38
    public TextMeshProUGUI t_fastestTime; // 0x40
    public RawImage characterIconPrefab; // 0x48
    public RawImage mapIcon; // 0x50
    [global::System.NonSerialized] public List<RawImage> characterIcons; // 0x58
    [global::System.NonSerialized] public EMap currentMap; // 0x60
    [global::System.NonSerialized] public int currentTier; // 0x64
    // RVA: 0x5713B0 VA: 0x1805713B0
    public void Awake()
    {
        Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
        Action<RunConfig> action12 = new Action<RunConfig>(this.OnRunConfigChanged);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<RunConfig> action13 = delegate1 as Action<RunConfig>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_RunConfigChanged = action13;
            Action<RunConfig> action14 = delegate1 as Action<RunConfig>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_RunConfigChanged = null;
        }
    }
    // RVA: 0x5714E0 VA: 0x1805714E0
    public void OnDestroy()
    {
        Action<RunConfig> action11 = MapSelectionUi.A_RunConfigChanged;
        Action<RunConfig> action12 = new Action<RunConfig>(this.OnRunConfigChanged);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<RunConfig> action13 = delegate1 as Action<RunConfig>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_RunConfigChanged = action13;
            Action<RunConfig> action14 = delegate1 as Action<RunConfig>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_RunConfigChanged = null;
        }
    }
    // RVA: 0x571610 VA: 0x180571610
    public void OnRunConfigChanged(RunConfig runConfig)
    {
        this.SetConfig(runConfig); return;
    }
    // RVA: 0x571620 VA: 0x180571620
    public void SetConfig(RunConfig runConfig)
    {
        object obj7;
        object obj32;
        RunConfig runConfig3;
        MapStatsInfoUi mapStatsInfoUi3;
        RunConfig runConfig1 = runConfig;
        MapStatsInfoUi mapStatsInfoUi1 = this;
        if (runConfig != null)
        {
            goto L_180571eb0;
        }
        L_180571ea3:
        throw new NullReferenceException();
        L_180571eb0:
        if (runConfig.mapData == null)
        {
            throw new NullReferenceException();
        }
        RawImage rawImage1 = this.mapIcon;
        Texture texture1 = runConfig.mapData.GetIcon();
        if (rawImage1 == null)
        {
            throw new NullReferenceException();
        }
        rawImage1.texture = texture1;
        if (runConfig.mapData == null)
        {
            throw new NullReferenceException();
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_mapName;
        string text1 = runConfig.mapData.GetName();
        string text2 = ((text1 != null) ? text1 : "");
        if (textMeshProUgui1 != null)
        {
            textMeshProUgui1.text = text2;
            TextMeshProUGUI textMeshProUgui2 = this.t_tier;
            string text3 = LocalizationUtility.GetLocalizedString("Other", "TIER", "Tier", false);
            int num2 = runConfig.mapTierIndex;
            int num3 = num2 + 1;
            object obj15 = (object)(num3);
            string text4 = string.Format("{0} {1}", text3, obj15);
            if (textMeshProUgui2 != null)
            {
                textMeshProUgui2.text = text4;
                int num4 = runConfig.mapTierIndex;
                TextMeshProUGUI textMeshProUgui3 = this.t_tier;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                Color color1 = MyColorUtility.GetTierColor(num4);
                float real1 = (1.0f - color1.b) * 0.25f + color1.b;
                float real2 = (1.0f - color1.g) * 0.25f + color1.g;
                float real3 = (1.0f - color1.r) * 0.25f + color1.r;
                float real4 = (1.0f - color1.a) * 0.25f + color1.a;
                if (textMeshProUgui3 == null)
                {
                    float real5 = color1.a;
                    float real6 = color1.b;
                    float real7 = color1.g;
                    float real8 = color1.r;
                }
                else
                {
                    float real9 = real3;
                    float real11 = real1;
                    float real13 = (1.0f - color1.a) * 0.25f + color1.a;
                    textMeshProUgui3.color = new Color { r = real3, g = real2, b = real1, a = real4 };
                    TextMeshProUGUI obj19;
                    if (1 != 0)
                    {
                        obj19 = this.t_mapRuns;
                    }
                    else
                    {
                        TextMeshProUGUI textMeshProUgui4 = this.t_mapRuns;
                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                        obj19 = textMeshProUgui4;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                    SaveManager saveManager1 = SaveManager.__field_Instance;
                    if (saveManager1 != null)
                    {
                        object obj22;
                        object obj23;
                        if (saveManager1.progression == null)
                        {
                            obj22 = saveManager1.progression;
                        }
                        else if (runConfig.mapData == null)
                        {
                            obj22 = saveManager1.progression;
                            obj23 = runConfig.mapData;
                        }
                        else
                        {
                            MenuMeta menuMeta1 = saveManager1.progression.menuMeta;
                            if (menuMeta1 == null)
                            {
                                obj22 = saveManager1.progression;
                                obj23 = runConfig.mapData;
                            }
                            else
                            {
                                MapProgress mapProgress1 = menuMeta1.GetMapProgress(runConfig.mapData.eMap);
                                if (mapProgress1 != null)
                                {
                                    int num5 = runConfig.mapTierIndex;
                                    int num6 = mapProgress1.GetNumTierRuns(num5);
                                    object obj26 = (object)(num6);
                                    string text5 = LocalizationUtility.GetLocalizedString("Other", "RUNS", "Runs", false);
                                    string text6 = string.Format("{0} {1}", obj26, text5);
                                    if (obj19 != null)
                                    {
                                        object obj33;
                                        RunConfig runConfig2;
                                        MapStatsInfoUi mapStatsInfoUi2;
                                        obj19.text = text6;
                                        if (this.characterIcons == null)
                                        {
                                            List<RawImage> list11 = new List<RawImage>();
                                            this.characterIcons = list11;
                                            if (this.characterIcons == null)
                                            {
                                                throw new NullReferenceException();
                                            }
                                            object obj30 = (global::WebPort.Raw.Add(this.characterIcons, this.characterIconPrefab));
                                        }
                                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                        SaveManager saveManager2 = SaveManager.__field_Instance;
                                        if (saveManager2 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        if (saveManager2.progression == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        if (runConfig.mapData == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        MenuMeta menuMeta2 = saveManager2.progression.menuMeta;
                                        if (menuMeta2 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        MapProgress mapProgress2 = menuMeta2.GetMapProgress(runConfig.mapData.eMap);
                                        if (mapProgress2 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        int num8 = runConfig.mapTierIndex;
                                        TextMeshProUGUI textMeshProUgui5 = this.t_highscore;
                                        string text7 = mapProgress2.GetTierHighscoreString(num8);
                                        if (textMeshProUgui5 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        textMeshProUgui5.text = text7;
                                        int num9 = runConfig.mapTierIndex;
                                        TextMeshProUGUI textMeshProUgui6 = this.t_fastestTime;
                                        string text8 = mapProgress2.GetTierFastestTimeString(num9);
                                        if (textMeshProUgui6 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        textMeshProUgui6.text = text8;
                                        if (this.characterIcons == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        List<RawImage>.Enumerator list12 = this.characterIcons.GetEnumerator();
                                        List<RawImage>.Enumerator list13 = list12;
                                        ;
                                        real9 = 0;
                                        ;
                                        try
                                        {
                                            while (true)
                                            {
                                                if (!(list13.MoveNext()))
                                                {
                                                    break;
                                                }
                                                if (list13.Current == null)
                                                {
                                                    throw new NullReferenceException();
                                                }
                                                GameObject gameObject1 = list13.Current.gameObject;
                                                if (gameObject1 == null)
                                                {
                                                    throw new NullReferenceException();
                                                }
                                                gameObject1.SetActive(false);
                                            }
                                        }
                                        catch (System.Exception __ex)
                                        {
                                            ;
                                            if (real9 != 0)
                                            {
                                                throw;
                                            }
                                            runConfig2 = runConfig1;
                                            mapStatsInfoUi2 = mapStatsInfoUi1;
                                        }
                                        list13.Dispose();
                                        runConfig2 = runConfig;
                                        mapStatsInfoUi2 = this;
                                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                        SaveManager saveManager3 = SaveManager.__field_Instance;
                                        if (saveManager3 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        if (saveManager3.progression == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        MenuMeta menuMeta3 = saveManager3.progression.menuMeta;
                                        if (menuMeta3 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        MapProgress mapProgress3 = menuMeta3.GetMapProgress(mapStatsInfoUi2.currentMap);
                                        if (mapProgress3 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        int num10 = runConfig2.mapTierIndex;
                                        List<ECharacter> list14 = mapProgress3.GetTierCompletionCharacters(num10);
                                        if (list14 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        List<ECharacter> list15 = list14;
                                        runConfig3 = runConfig2;
                                        int num11 = 0;
                                        mapStatsInfoUi3 = mapStatsInfoUi2;
                                        while (true)
                                        {
                                            if (num11 >= global::WebPort.Raw.L(list15)._size)
                                            {
                                                goto L_180571e6d;
                                            }
                                            if (mapStatsInfoUi3.characterIcons == null)
                                            {
                                                obj32 = mapStatsInfoUi3.characterIcons;
                                                break;
                                            }
                                            if (num11 < global::WebPort.Raw.L(mapStatsInfoUi3.characterIcons)._size)
                                            {
                                                List<RawImage> list16 = mapStatsInfoUi3.characterIcons;
                                            }
                                            else
                                            {
                                                RawImage rawImage2 = mapStatsInfoUi3.characterIconPrefab;
                                                if (rawImage2 == null)
                                                {
                                                    obj32 = mapStatsInfoUi3.characterIcons;
                                                    break;
                                                }
                                                Transform transform1 = rawImage2.transform;
                                                if (transform1 == null)
                                                {
                                                    break;
                                                }
                                                Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                                RawImage rawImage3 = UnityEngine.Object.Instantiate<RawImage>(rawImage2, transform2);
                                                if (mapStatsInfoUi3.characterIcons == null)
                                                {
                                                    obj7 = mapStatsInfoUi3.characterIcons;
                                                    break;
                                                }
                                                object obj58 = (global::WebPort.Raw.Add(mapStatsInfoUi3.characterIcons, rawImage3));
                                            }
                                            if (mapStatsInfoUi3.characterIcons == null)
                                            {
                                                obj7 = mapStatsInfoUi3.characterIcons;
                                                break;
                                            }
                                            RawImage rawImage4 = mapStatsInfoUi3.characterIcons[num11];
                                            if (rawImage4 == null)
                                            {
                                                break;
                                            }
                                            GameObject gameObject2 = rawImage4.gameObject;
                                            if (gameObject2 == null)
                                            {
                                                break;
                                            }
                                            gameObject2.SetActive(true);
                                            if (mapStatsInfoUi3.characterIcons == null)
                                            {
                                                obj7 = mapStatsInfoUi3.characterIcons;
                                                break;
                                            }
                                            RawImage rawImage5 = mapStatsInfoUi3.characterIcons[num11];
                                            DataManager dataManager1 = DataManager.Instance;
                                            ECharacter eCharacter1 = (ECharacter)(list15[num11]);
                                            if (dataManager1 == null)
                                            {
                                                break;
                                            }
                                            CharacterData characterData1 = dataManager1.GetCharacterData(eCharacter1);
                                            if (characterData1 == null)
                                            {
                                                break;
                                            }
                                            Texture texture2 = characterData1.GetIcon();
                                            if (rawImage5 == null)
                                            {
                                                break;
                                            }
                                            rawImage5.texture = texture2;
                                            num11 += 1;
                                        }
                                        throw new NullReferenceException();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_180571e6d:
        if (runConfig3.mapData == null)
        {
            throw new NullReferenceException();
        }
        mapStatsInfoUi3.currentMap = runConfig3.mapData.eMap;
        int num12 = runConfig3.mapTierIndex;
        mapStatsInfoUi3.currentTier = num12;
        return;
        L_180571ea9:
        throw new NullReferenceException();
        L_180571eaf:
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapStatsInfoUi() : base()
    {
        {} return;
    }
}
