using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4953

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class FinalSwarmSilverUi : MonoBehaviour
{
    public Transform coin; // 0x20
    public TextMeshProUGUI t_silverMultiplier; // 0x28
    public TextMeshProUGUI t_difficulty; // 0x30
    public RawImage progressBar; // 0x38
    public Image outlineGlow; // 0x40
    [global::System.NonSerialized] public Material outlineGlowMat; // 0x48
    [global::System.NonSerialized] public string modifierName; // 0x50
    public GameObject contentParent; // 0x58
    [global::System.NonSerialized] public float maxTime; // 0x60
    [global::System.NonSerialized] public float maxMultiplier; // 0x64
    [global::System.NonSerialized] public float lastMultiplier; // 0x68
    [global::System.NonSerialized] public float nextCheckTime; // 0x6c
    [global::System.NonSerialized] public float checkInterval; // 0x70
    public Gradient colorGradient; // 0x78
    public float testTime; // 0x80
    // RVA: 0x533FD0 VA: 0x180533FD0
    public void Start()
    {
        if (this.outlineGlow == null)
        {
            throw new NullReferenceException();
        }
        Material material1 = this.outlineGlow.material;
        this.outlineGlowMat = material1;
        this.RemoveSilverMultiplier();
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnPlayerInventoryInitialized);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<PlayerInventory> action13 = delegate1 as Action<PlayerInventory>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action13;
            Action<PlayerInventory> action14 = delegate1 as Action<PlayerInventory>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
        Action action1 = SummonerController.A_FinalSwarmStarted;
        Action action2 = new Action(this.OnFinalSwarmStarted);
        Delegate delegate2 = Delegate.Combine(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_FinalSwarmStarted = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_FinalSwarmStarted = null;
        }
        Action action4 = SummonerController.A_FinalSwarmStopped;
        Action action5 = new Action(this.OnFinalSwarmStopped);
        Delegate delegate3 = Delegate.Combine(action4, action5);
        if (delegate3 != null)
        {
            Action action6 = delegate3 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_FinalSwarmStopped = action6;
            Action action7 = delegate3 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_FinalSwarmStopped = null;
        }
    }
    // RVA: 0x533B20 VA: 0x180533B20
    public void OnDestroy()
    {
        this.RemoveSilverMultiplier();
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnPlayerInventoryInitialized);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<PlayerInventory> action13 = delegate1 as Action<PlayerInventory>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action13;
            Action<PlayerInventory> action14 = delegate1 as Action<PlayerInventory>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
        Action action1 = SummonerController.A_FinalSwarmStarted;
        Action action2 = new Action(this.OnFinalSwarmStarted);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_FinalSwarmStarted = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_FinalSwarmStarted = null;
        }
        Action action4 = SummonerController.A_FinalSwarmStopped;
        Action action5 = new Action(this.OnFinalSwarmStopped);
        Delegate delegate3 = Delegate.Remove(action4, action5);
        if (delegate3 != null)
        {
            Action action6 = delegate3 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SummonerController.A_FinalSwarmStopped = action6;
            Action action7 = delegate3 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SummonerController.A_FinalSwarmStopped = null;
        }
    }
    // RVA: 0x533F10 VA: 0x180533F10
    public void RemoveSilverMultiplier()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            return;
        }
        if (MyPlayer.Instance.inventory == null)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            object obj3;
            if (myPlayer2.inventory == null)
            {
                obj3 = myPlayer2.inventory;
            }
            else
            {
                StatInventory statInventory1 = myPlayer2.inventory.statInventory;
                if (statInventory1 == null)
                {
                    obj3 = myPlayer2.inventory;
                }
                else
                {
                    statInventory1.RemoveMovingStat(this.modifierName); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x533E40 VA: 0x180533E40
    public void OnFinalSwarmStarted()
    {
        GameObject gameObject1;
        if (this.contentParent == null)
        {
            gameObject1 = this.contentParent;
        }
        else
        {
            this.contentParent.SetActive(true);
            if (this.contentParent == null)
            {
                gameObject1 = this.contentParent;
            }
            else
            {
                Transform transform1 = this.contentParent.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = Vector3.zero;
                    float real1 = vector31.z;
                    float real2 = Vector3.zero.x;
                    float real3 = Vector3.zero.y;
                    Vector3 vector32 = Vector3.zero;
                    transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x533ED0 VA: 0x180533ED0
    public void OnFinalSwarmStopped()
    {
        if (this.contentParent == null)
        {
            throw new NullReferenceException();
        }
        this.contentParent.SetActive(false); return;
    }
    // RVA: 0x5348C0 VA: 0x1805348C0
    public void Update()
    {
        object obj19;
        if (this.contentParent == null)
        {
            obj19 = this.contentParent;
        }
        else
        {
            if (!(this.contentParent.activeInHierarchy))
            {
                return;
            }
            this.UpdateMultiplier();
            if (this.contentParent == null)
            {
                obj19 = this.contentParent;
            }
            else
            {
                Transform transform1 = this.contentParent.transform;
                if (this.contentParent == null)
                {
                    obj19 = this.contentParent;
                }
                else
                {
                    Transform transform2 = this.contentParent.transform;
                    if (transform2 != null)
                    {
                        Vector3 vector31 = transform2.localScale;
                        float real1 = vector31.z;
                        float real2 = vector31.y;
                        float real3 = vector31.x;
                        Vector3 vector32 = Vector3.one;
                        float real4 = Vector3.one.y;
                        float real5 = Vector3.one.z;
                        float real6 = Time.deltaTime;
                        float real7 = (0f > real6 * 10.0f) == true ? 0f : ((real6 * 10.0f) > (1.0f)) == false ? real6 * 10.0f : 1.0f;
                        if (transform1 != null)
                        {
                            float real11 = (vector32.x - real3) * real7 + real3;
                            transform1.localScale = new Vector3 { x = real11, y = (real4 - real2) * real7 + real2, z = (real5 - real1) * real7 + real1 };
                            if (this.coin == null)
                            {
                                obj19 = this.coin;
                            }
                            else
                            {
                                Transform transform3 = this.coin.transform;
                                if (this.coin == null)
                                {
                                    obj19 = this.coin;
                                }
                                else
                                {
                                    Transform transform4 = this.coin.transform;
                                    if (transform4 != null)
                                    {
                                        vector31 = transform4.localScale;
                                        float real12 = vector31.z;
                                        float real13 = vector31.y;
                                        float real14 = vector31.x;
                                        Vector3 vector33 = Vector3.one;
                                        float real15 = Vector3.one.y;
                                        float real16 = Vector3.one.z;
                                        float real17 = Time.deltaTime;
                                        float real18 = (0f > real17 * 8.0f) == true ? 0f : ((real17 * 8.0f) > (1.0f)) == false ? real17 * 8.0f : 1.0f;
                                        if (transform3 != null)
                                        {
                                            float real19 = (vector33.x - real14) * real18 + real14;
                                            transform3.localScale = new Vector3 { x = real19, y = (real15 - real13) * real18 + real13, z = (real16 - real12) * real18 + real12 };
                                            if (this.progressBar == null)
                                            {
                                                obj19 = this.progressBar;
                                            }
                                            else
                                            {
                                                Transform transform5 = this.progressBar.transform;
                                                float real20 = this.GetTimerLerp();
                                                if (transform5 != null)
                                                {
                                                    transform5.localScale = new Vector3 { x = real20, y = 1.0f, z = 1.0f };
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x534320 VA: 0x180534320
    public void UpdateMultiplier()
    {
        if (this.nextCheckTime > MyTime.time) return;
        this.nextCheckTime = MyTime.time + this.checkInterval;
        float timerLerp = this.GetTimerLerp();
        float clamped = Mathf.Clamp01(timerLerp);
        float multiplier = (this.maxMultiplier - 1f) * clamped + 1f;
        float rounded = (float)Math.Round((double)multiplier, 2, MidpointRounding.ToEven);
        if (rounded > this.lastMultiplier)
        {
            StatModifier statModifier = new StatModifier();
            statModifier.modification = rounded;
            statModifier.modifyType = EStatModifyType.Multiplication;
            statModifier.stat = EStat.SilverIncreaseMultiplier;
            MyPlayer.Instance.inventory.statInventory.ChangeMovingStat(this.modifierName, statModifier);

            this.coin.transform.localScale = Vector3.one * 1.5f;
            this.t_silverMultiplier.text = "x" + MyStringUtil.ShowOnlyDecimals(rounded);
            this.t_difficulty.text = LocalizationUtility.GetLocalizedString("Other", this.GetDifficultyText(timerLerp));
            Color color = this.colorGradient.Evaluate(timerLerp);
            this.outlineGlowMat.SetColor("_Color", new Color(
                (1f - color.r) * 0.5f + color.r,
                (1f - color.g) * 0.5f + color.g,
                (1f - color.b) * 0.5f + color.b,
                (1f - color.a) * 0.5f + color.a));
            this.t_difficulty.color = new Color(
                (1f - color.r) * 0.5f + color.r,
                (1f - color.g) * 0.5f + color.g,
                (1f - color.b) * 0.5f + color.b,
                (1f - color.a) * 0.5f + color.a);
            this.progressBar.color = this.colorGradient.Evaluate(timerLerp);
        }
        this.lastMultiplier = rounded;
    }
    // RVA: 0x533930 VA: 0x180533930
    public Color GetColor(float lerpValue)
    {
        if (this.colorGradient == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = this.colorGradient.Evaluate(lerpValue);
        return color1;
    }
    // RVA: 0x533A50 VA: 0x180533A50
    public float GetSwarmTime()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        return MyTime.finalSwarmTimer;
    }
    // RVA: 0x533AA0 VA: 0x180533AA0
    public float GetTimerLerp()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.finalSwarmTimer / this.maxTime;
        if ((0f > real1) == true)
        {
            float real2 = 0f;
            return real2;
        }
        if (((real1) > (1.0f)) == false)
        {
            return real1;
        }
        return 1.0f;
    }
    // RVA: 0x533970 VA: 0x180533970
    public string GetDifficultyText(float lerpValue)
    {
        if ((0.25f > lerpValue) == true)
        {
            return LocalizationUtility.GetLocalizedString("Other", "DIFFICULTY_EASY"); /* tail */
        }
        if ((0.5f > lerpValue) == true)
        {
            return LocalizationUtility.GetLocalizedString("Other", "DIFFICULTY_NORMAL"); /* tail */
        }
        if ((0.75f > lerpValue) == true)
        {
            return LocalizationUtility.GetLocalizedString("Other", "DIFFICULTY_HARD"); /* tail */
        }
        return LocalizationUtility.GetLocalizedString("Other", "DIFFICULTY_COOKED"); /* tail */
    }
    // RVA: 0x533F00 VA: 0x180533F00
    public void OnPlayerInventoryInitialized(PlayerInventory pInv)
    {
        this.RemoveSilverMultiplier(); return;
    }
    // RVA: 0x534BD0 VA: 0x180534BD0
    public FinalSwarmSilverUi() : base()
    {
        this.modifierName = "Swarm Silver Multiplier";
        this.maxTime = 240.0f;
        this.maxMultiplier = 8.0f;
        this.checkInterval = 1.0f;
        {} return;
    }
}
