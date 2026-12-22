using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4981

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Animation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class DeathScreen : MonoBehaviour
{
    public DeathScreenBlocksUI blocksUi; // 0x20
    public GameObject deadUiWindow; // 0x28
    public GameObject statsWindow; // 0x30
    public GameObject background; // 0x38
    public GameObject leaderboardsWindow; // 0x40
    public GameObject victoryScreen; // 0x48
    public UiAnimation t_dead; // 0x50
    public UiAnimation b_continue; // 0x58
    public AudioSource audio; // 0x60
    public RawImage playerOnlyRender; // 0x68
    public CanvasGroup canvasGroup; // 0x70
    [global::System.NonSerialized] public float fadeInTime; // 0x78
    [global::System.NonSerialized] public float fadeTimer; // 0x7c
    [global::System.NonSerialized] public bool hasNewRecord; // 0x80
    [global::System.NonSerialized] public int __field_newRecordRank; // 0x84
    [global::System.NonSerialized] public string __field_newRecordLbName; // 0x88
    [global::System.NonSerialized] public bool tierVictory; // 0x90
    public GameObject restartBtn; // 0x98
    public int newRecordRank
    {
        // RVA: 0x495800 VA: 0x180495800
        get
        {
            return this.__field_newRecordRank;
        }
        // RVA: 0x495860 VA: 0x180495860
        set
        {
            this.__field_newRecordRank = value;
        }
    }
    public string newRecordLbName
    {
        // RVA: 0x4FAA70 VA: 0x1804FAA70
        get
        {
            return this.__field_newRecordLbName;
        }
        // RVA: 0x532710 VA: 0x180532710
        set
        {
            this.__field_newRecordLbName = value;
        }
    }
    // RVA: 0x531A00 VA: 0x180531A00
    public void Awake()
    {
        this.__field_newRecordRank = 2147483647;
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        Action<string, int> action21 = SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded;
        Action<string, int> action22 = new Action<string, int>(this.OnLeaderboardScoreUploaded);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<string, int> action23 = delegate1 as Action<string, int>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded = action23;
            Action<string, int> action24 = delegate1 as Action<string, int>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded = null;
        }
        Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
        Action<bool> action12 = new Action<bool>(this.OnBossDefeated);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<bool> action13 = delegate2 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            InteractableBossSpawner.A_BossDefeated = action13;
            Action<bool> action14 = delegate2 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableBossSpawner.A_BossDefeated = null;
        }
    }
    // RVA: 0x531F00 VA: 0x180531F00
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        Action<string, int> action21 = SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded;
        Action<string, int> action22 = new Action<string, int>(this.OnLeaderboardScoreUploaded);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<string, int> action23 = delegate1 as Action<string, int>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded = action23;
            Action<string, int> action24 = delegate1 as Action<string, int>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded = null;
        }
        Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
        Action<bool> action12 = new Action<bool>(this.OnBossDefeated);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<bool> action13 = delegate2 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            InteractableBossSpawner.A_BossDefeated = action13;
            Action<bool> action14 = delegate2 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableBossSpawner.A_BossDefeated = null;
        }
    }
    // RVA: 0x532150 VA: 0x180532150
    public void OnLeaderboardScoreUploaded(string lbName, int rank)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamLeaderboardsManagerNew).TypeHandle);
        SteamLeaderboardNew steamLeaderboardNew1 = SteamLeaderboardsManagerNew.leaderboardKillsWeekly;
        if (steamLeaderboardNew1 != null)
        {
            goto L_180532248;
        }
        L_180532247:
        throw new NullReferenceException();
        L_180532248:
        if ((lbName) != (steamLeaderboardNew1.lbName))
        {
            SteamLeaderboardNew steamLeaderboardNew2 = SteamLeaderboardsManagerNew.leaderboardKillsWeekly;
            if (steamLeaderboardNew2 == null)
            {
                throw new NullReferenceException();
            }
            if ((lbName) != (steamLeaderboardNew2.lbNameFriends))
            {
                return;
            }
        }
        this.hasNewRecord = true;
        if (!(rank >= this.__field_newRecordRank))
        {
            this.__field_newRecordLbName = lbName;
            this.__field_newRecordRank = rank;
        }
    }
    // RVA: 0x531EA0 VA: 0x180531EA0
    public void OnBossDefeated(bool canSpawnPortal)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (MapController.IsTierFinalStage())
        {
            this.tierVictory = true;
        }
    }
    // RVA: 0x532250 VA: 0x180532250
    public void PlayAudio()
    {
        if (this.audio == null)
        {
            throw new NullReferenceException();
        }
        this.audio.Play(); return;
    }
    // RVA: 0x532450 VA: 0x180532450
    public void StartDeathScreen()
    {
        DeathScreen._DoTransition_d__29 obj3 = (global::DeathScreen._DoTransition_d__29)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::DeathScreen._DoTransition_d__29));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)); return;
    }
    // RVA: 0x531C60 VA: 0x180531C60
    public IEnumerator DoTransition()
    {
        DeathScreen._DoTransition_d__29 obj3 = (global::DeathScreen._DoTransition_d__29)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::DeathScreen._DoTransition_d__29));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x5324D0 VA: 0x1805324D0
    public void Update()
    {
        CanvasGroup canvasGroup1;
        if (this.canvasGroup == null)
        {
            canvasGroup1 = this.canvasGroup;
        }
        else
        {
            GameObject gameObject1 = this.canvasGroup.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                float real1 = this.fadeTimer;
                float real2 = Time.deltaTime;
                float real3 = real2 / this.fadeInTime + real1;
                this.fadeTimer = real3;
                float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                float real5 = (0f > real4) == true ? 0f : (real4 > 1.0f) == true ? 1.0f : real4;
                if (this.canvasGroup == null)
                {
                    canvasGroup1 = this.canvasGroup;
                }
                else
                {
                    this.canvasGroup.alpha = real5 + 0f;
                    if (this.canvasGroup == null)
                    {
                        canvasGroup1 = this.canvasGroup;
                    }
                    else
                    {
                        Transform transform1 = this.canvasGroup.transform;
                        object obj20 = Vector3.zero;
                        float real6 = Vector3.zero.y;
                        float real7 = Vector3.zero.x;
                        float real8 = Vector3.one.y;
                        float real9 = Vector3.one.z;
                        Vector3 vector31 = Vector3.zero;
                        float real10 = Vector3.zero.z;
                        Vector3 vector32 = Vector3.one;
                        float real11 = Easing.OutCirc(real4);
                        float real12 = (0f > real11) == true ? 0f : ((real11) > (1.0f)) == false ? real11 : 1.0f;
                        if (transform1 != null)
                        {
                            float real15 = ((vector32 - vector31) * real12).x + vector31.x;
                            transform1.localScale = new Vector3 { x = real15, y = (real8 - real6) * real12 + real6, z = (real9 - real10) * real12 + real10 };
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5322B0 VA: 0x1805322B0
    public void ShowLeaderboard()
    {
        if (this.leaderboardsWindow == null)
        {
            throw new NullReferenceException();
        }
        this.leaderboardsWindow.SetActive(true); return;
    }
    // RVA: 0x531D20 VA: 0x180531D20
    public void HideVictoryScreen()
    {
        object obj1;
        if (this.victoryScreen == null)
        {
            obj1 = this.victoryScreen;
        }
        else
        {
            this.victoryScreen.SetActive(false);
            if (this.tierVictory)
            {
                if (this.victoryScreen == null)
                {
                    obj1 = this.victoryScreen;
                }
                else
                {
                    this.victoryScreen.SetActive(true);
                    this.tierVictory = false;
                    return;
                }
            }
            else
            {
                if (this.leaderboardsWindow == null)
                {
                    obj1 = this.leaderboardsWindow;
                }
                else
                {
                    if (this.hasNewRecord)
                    {
                        this.leaderboardsWindow.SetActive(true);
                        this.hasNewRecord = false;
                        return;
                    }
                    this.leaderboardsWindow.SetActive(false);
                    if (PlayerCamera.Instance == null)
                    {
                        obj1 = PlayerCamera.Instance;
                    }
                    else
                    {
                        PlayerCamera.Instance.HideDeathCamera();
                        if (this.canvasGroup == null)
                        {
                            obj1 = this.canvasGroup;
                        }
                        else
                        {
                            GameObject gameObject1 = this.canvasGroup.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(true);
                                if (this.b_continue == null)
                                {
                                    obj1 = this.b_continue;
                                }
                                else
                                {
                                    GameObject gameObject2 = this.b_continue.gameObject;
                                    if (gameObject2 != null)
                                    {
                                        gameObject2.SetActive(false);
                                        if (this.statsWindow == null)
                                        {
                                            obj1 = this.statsWindow;
                                        }
                                        else
                                        {
                                            this.statsWindow.SetActive(true);
                                            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                                            if (!(ChallengesTracker.HasChallenge()))
                                            {
                                                return;
                                            }
                                            if (this.restartBtn == null)
                                            {
                                                obj1 = this.restartBtn;
                                            }
                                            else
                                            {
                                                this.restartBtn.SetActive(true); return;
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
    // RVA: 0x5322E0 VA: 0x1805322E0
    public void ShowStats()
    {
        object obj1;
        if (this.tierVictory)
        {
            if (this.victoryScreen == null)
            {
                obj1 = this.victoryScreen;
            }
            else
            {
                this.victoryScreen.SetActive(true);
                this.tierVictory = false;
                return;
            }
        }
        else
        {
            if (this.leaderboardsWindow == null)
            {
                obj1 = this.leaderboardsWindow;
            }
            else
            {
                if (this.hasNewRecord)
                {
                    this.leaderboardsWindow.SetActive(true);
                    this.hasNewRecord = false;
                    return;
                }
                this.leaderboardsWindow.SetActive(false);
                if (PlayerCamera.Instance == null)
                {
                    obj1 = PlayerCamera.Instance;
                }
                else
                {
                    PlayerCamera.Instance.HideDeathCamera();
                    if (this.canvasGroup == null)
                    {
                        obj1 = this.canvasGroup;
                    }
                    else
                    {
                        GameObject gameObject1 = this.canvasGroup.gameObject;
                        if (gameObject1 != null)
                        {
                            gameObject1.SetActive(true);
                            if (this.b_continue == null)
                            {
                                obj1 = this.b_continue;
                            }
                            else
                            {
                                GameObject gameObject2 = this.b_continue.gameObject;
                                if (gameObject2 != null)
                                {
                                    gameObject2.SetActive(false);
                                    if (this.statsWindow == null)
                                    {
                                        obj1 = this.statsWindow;
                                    }
                                    else
                                    {
                                        this.statsWindow.SetActive(true);
                                        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                                        if (!(ChallengesTracker.HasChallenge()))
                                        {
                                            return;
                                        }
                                        if (this.restartBtn == null)
                                        {
                                            obj1 = this.restartBtn;
                                        }
                                        else
                                        {
                                            this.restartBtn.SetActive(true); return;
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
    // RVA: 0x531CD0 VA: 0x180531CD0
    public void GoToMenu()
    {
        if (TransitionUI.Instance == null)
        {
            throw new NullReferenceException();
        }
        TransitionUI.Instance.LoadMenu(); return;
    }
    // RVA: 0x532270 VA: 0x180532270
    public void Restart()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapController.RestartRun(); return;
    }
    // RVA: 0x5326F0 VA: 0x1805326F0
    public DeathScreen() : base()
    {
        this.fadeInTime = 3.0f;
        this.fadeTimer = -0.2f;
        {} return;
    }

    // iterator state machine for DoTransition (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoTransition_d__29 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public DeathScreen __4__this; // 0x20
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoTransition_d__29(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x5454D0 VA: 0x1805454D0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                DeathScreenBlocksUI blocksUi = this.__4__this.blocksUi;
                blocksUi.transitionTime = 2f;
                blocksUi.started = true;
                blocksUi.gameObject.SetActive(true);
                blocksUi.material.SetFloat("_Progress", 0f);
                blocksUi.audio.Play();
                this.__4__this.playerOnlyRender.gameObject.SetActive(true);
                this.__4__this.playerOnlyRender.texture = PlayerCamera.Instance.deathRenderTexture;
                this.__2__current = new WaitForSeconds(2f);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                this.__4__this.blocksUi.gameObject.SetActive(false);
                this.__4__this.deadUiWindow.SetActive(true);
                this.__4__this.background.SetActive(true);
                this.__4__this.canvasGroup.gameObject.SetActive(true);
                this.__4__this.canvasGroup.transform.localScale = Vector3.zero;
                this.__2__current = new WaitForSeconds(1.2f);
                this.__1__state = 2;
                return true;
            }
            if (state != 2) return false;

            this.__1__state = -1;
            this.__4__this.b_continue.gameObject.SetActive(true);
            this.__4__this.b_continue.ScaleIn(2f, EEasing.OutCirc);
            ButtonManager.ForceHoverButton(this.__4__this.b_continue.GetComponent<MyButton>());
            return false;
        }
        // RVA: 0x545880 VA: 0x180545880 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
