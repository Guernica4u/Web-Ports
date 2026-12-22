using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using System.Diagnostics;
using Assets.Scripts.Actors.Enemies;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5059

using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Animation;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class NewRecordUI : MonoBehaviour
{
    public GameObject content; // 0x20
    public RawImage background; // 0x28
    public RawImage itemDisplay; // 0x30
    public TextMeshProUGUI itemNameText; // 0x38
    public TextMeshProUGUI extraText; // 0x40
    public TextMeshProUGUI t_score; // 0x48
    public ParticleSystem ps; // 0x50
    public UiAnimation buttonAnimation; // 0x58
    [global::System.NonSerialized] public float fadeInTime; // 0x60
    [global::System.NonSerialized] public float fadeOutTime; // 0x64
    [global::System.NonSerialized] public float cardDesiredScale; // 0x68
    [global::System.NonSerialized] public float textDesiredScale; // 0x6c
    [global::System.NonSerialized] public float desiredAlpha; // 0x70
    [global::System.NonSerialized] public float yRotation; // 0x74
    [global::System.NonSerialized] public float animatorTime; // 0x78
    [global::System.NonSerialized] public float animatorSpeed; // 0x7c
    public AudioSource sfx; // 0x80
    // RVA: 0x556310 VA: 0x180556310
    public void Start()
    {
        object obj3;
        if (this.background == null)
        {
            obj3 = this.background;
        }
        else
        {
            this.background.CrossFadeAlpha(0f, 0f, true);
            if (this.background == null)
            {
                obj3 = this.background;
            }
            else
            {
                this.background.CrossFadeAlpha(this.desiredAlpha, this.fadeInTime, false);
                if (this.itemNameText == null)
                {
                    obj3 = this.itemNameText;
                }
                else
                {
                    Transform transform1 = this.itemNameText.transform;
                    if (transform1 != null)
                    {
                        Vector3 vector31 = Vector3.zero;
                        float real1 = vector31.z;
                        float real2 = Vector3.zero.x;
                        float real3 = Vector3.zero.y;
                        Vector3 vector32 = Vector3.zero;
                        transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                        if (this.buttonAnimation == null)
                        {
                            obj3 = this.buttonAnimation;
                        }
                        else
                        {
                            this.buttonAnimation.CrossFadeAndScaleIn(1.0f, EEasing.InOutCirc);
                            NewRecordUI._ShowNewItem_d__20 obj8 = (global::NewRecordUI._ShowNewItem_d__20)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::NewRecordUI._ShowNewItem_d__20));
                            obj8.__1__state = 0;
                            obj8.__4__this = this;
                            ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj8)); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x556470 VA: 0x180556470
    public void Update()
    {
        this.Animate(); return;
    }
    // RVA: 0x555E60 VA: 0x180555E60
    public void Animate()
    {
        float real2 = Mathf.Clamp01(this.animatorTime * 0.85f);
        float real4 = Mathf.Clamp01(this.animatorTime * 0.5f);
        float real5 = (this.animatorTime - 0.1f) * 0.5f;
        float real6 = Mathf.Clamp01(real5);
        float real9 = Mathf.Clamp01(this.animatorTime - 0.5f);

        float real10 = Easing.OutElastic(real2);
        float real11 = Easing.OutElastic(real4);

        this.itemDisplay.transform.localScale = real10 * Vector3.one;
        this.itemDisplay.transform.localRotation = Quaternion.Euler(0f, 0f, (real11 - 1f) * 10f);
        this.yRotation = (0f - this.yRotation) * Mathf.Clamp01(Time.deltaTime * 3f) + this.yRotation;

        float real34 = Easing.OutPower(Mathf.Clamp01(real5), 20);
        float real35 = Easing.OutElastic(real6);
        this.itemNameText.transform.localScale = real34 * Vector3.one;
        this.itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (real35 - 1f) * 5f);

        float real48 = Easing.OutPower(real9, 10);
        this.extraText.transform.localScale = real48 * Vector3.one;
        this.animatorTime += Time.deltaTime * this.animatorSpeed;
    }
    // RVA: 0x5562A0 VA: 0x1805562A0
    public IEnumerator ShowNewItem()
    {
        NewRecordUI._ShowNewItem_d__20 obj3 = (global::NewRecordUI._ShowNewItem_d__20)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::NewRecordUI._ShowNewItem_d__20));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x556480 VA: 0x180556480
    public NewRecordUI() : base()
    {
        this.fadeInTime = 0.6f;
        this.fadeOutTime = 0.2f;
        this.desiredAlpha = 0.99f;
        this.yRotation = 1000.0f;
        this.animatorSpeed = 0.8f;
        {} return;
    }

    // iterator state machine for ShowNewItem (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowNewItem_d__20 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public NewRecordUI __4__this; // 0x20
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
        public _ShowNewItem_d__20(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x55DE20 VA: 0x18055DE20 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state != 0) return false;
            this.__1__state = -1;

            NewRecordUI ui = this.__4__this;
            ui.content.SetActive(true);
            ui.sfx.Play();
            ui.ps.Play();

            Dictionary<string, string> recordArgs = new Dictionary<string, string>();
            int kills = RunStats.GetStat(EMyStat.kills);
            recordArgs.Add("", string.Format("{0:N0}", kills));
            string recordText = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_NEW", recordArgs);
            ui.t_score.text = string.Concat("<size=115%><sprite name=skull></size> ", recordText);
            ui.extraText.text = "";

            DeathScreen deathScreen = UiManager.Instance.deathScreen;
            int rank = deathScreen.__field_newRecordRank;
            string lbName = UiManager.Instance.deathScreen.__field_newRecordLbName;
            SteamLeaderboardNew leaderboard = SteamLeaderboardsManagerNew.GetLeaderboard(lbName);
            int totalEntries = leaderboard == null ? rank + 1 : leaderboard.GetTotalEntries(lbName);

            Dictionary<string, string> rankArgs = new Dictionary<string, string>();
            rankArgs.Add("rank", string.Format("{0:N0}", rank));
            string rankText = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_RANKING", rankArgs);
            Dictionary<string, string> percentileArgs = new Dictionary<string, string>();
            float percentile = (float)rank / (float)totalEntries * 100f;
            percentileArgs.Add("percentile", string.Format("{0:F1}", percentile));
            string percentileText = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_PERCENTILE", percentileArgs);
            ui.extraText.text = rankText + "<size=75%>\n" + percentileText;

            // the native 8-byte store at 0x74 sets yRotation = 720f and animatorTime = 0f
            ui.yRotation = 720f;
            ui.animatorTime = 0f;
            return false;
        }
        // RVA: 0x55E280 VA: 0x18055E280 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
