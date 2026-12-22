using UnityEngine.Pool;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5079

using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class LogsDisplayEnemy : MonoBehaviour
{
    public TextMeshProUGUI t_enemyName; // 0x20
    public TextMeshProUGUI t_enemyDescription; // 0x28
    public TextMeshProUGUI t_enemyStats; // 0x30
    public TextMeshProUGUI t_enemyMaps; // 0x38
    public TextMeshProUGUI t_killsCounter; // 0x40
    public TextMeshProUGUI t_challengeCounter; // 0x48
    public TextMeshProUGUI t_reward; // 0x50
    public RawImage enemyRenderer; // 0x58
    public RawImage barProgress; // 0x60
    public RawImage i_rewardCoin; // 0x68
    public List<RawImage> challengeProgress; // 0x70
    public Color dotColorIncomplete; // 0x78
    public Color dotColorComplete; // 0x88
    public Material rainbow; // 0x98
    public Texture unknownTexture; // 0xa0
    public Texture renderTexture; // 0xa8
    [global::System.NonSerialized] public EEnemy eEnemy; // 0xb0
    // RVA: 0x56CD40 VA: 0x18056CD40
    public void Awake()
    {
        Action<EEnemy> action11 = MyButtonLog.A_EnemySelected;
        Action<EEnemy> action12 = new Action<EEnemy>(this.SetEnemy);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<EEnemy> action13 = delegate1 as Action<EEnemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonLog.A_EnemySelected = action13;
            Action<EEnemy> action14 = delegate1 as Action<EEnemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonLog.A_EnemySelected = null;
        }
        Action action1 = MyButtonLog.A_ClaimedReward;
        Action action2 = new Action(this.OnClaimedReward);
        Delegate delegate2 = Delegate.Combine(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MyButtonLog.A_ClaimedReward = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonLog.A_ClaimedReward = null;
        }
    }
    // RVA: 0x56CF60 VA: 0x18056CF60
    public void OnDestroy()
    {
        Action<EEnemy> action11 = MyButtonLog.A_EnemySelected;
        Action<EEnemy> action12 = new Action<EEnemy>(this.SetEnemy);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<EEnemy> action13 = delegate1 as Action<EEnemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonLog.A_EnemySelected = action13;
            Action<EEnemy> action14 = delegate1 as Action<EEnemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonLog.A_EnemySelected = null;
        }
        Action action1 = MyButtonLog.A_ClaimedReward;
        Action action2 = new Action(this.OnClaimedReward);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MyButtonLog.A_ClaimedReward = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonLog.A_ClaimedReward = null;
        }
    }
    // RVA: 0x56CF50 VA: 0x18056CF50
    public void OnClaimedReward()
    {
        this.SetEnemy(this.eEnemy); return;
    }
    // RVA: 0x56D170 VA: 0x18056D170
    public void SetEnemy(EEnemy eEnemy)
    {
        this.eEnemy = eEnemy;
        bool unlocked = LogUtility.IsEntryUnlocked(eEnemy);
        bool claimedAll = LogUtility.HasClaimedAllRewards(eEnemy);
        if (!unlocked)
        {
            this.t_enemyName.text = "------";
            this.t_enemyDescription.text = "------";
            this.t_enemyStats.text = "------";
            this.t_enemyMaps.text = "------";
            this.enemyRenderer.texture = this.unknownTexture;
            this.barProgress.transform.localScale = new Vector3(0f, 1f, 1f);
            this.t_challengeCounter.text = "";
            this.t_killsCounter.text = "Kills: 0";
            this.t_reward.text = "";
            this.i_rewardCoin.gameObject.SetActive(false);
            foreach (RawImage rawImage in this.challengeProgress)
            {
                rawImage.color = this.dotColorIncomplete;
            }
            return;
        }
        EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
        if (enemyData == null)
        {
            this.t_enemyName.text = "ERROR: Enemy data not found for: " + eEnemy.ToString();
            return;
        }
        this.t_enemyName.text = enemyData.GetName();
        this.enemyRenderer.texture = this.renderTexture;
        if (claimedAll)
        {
            this.t_reward.text = "";
            this.i_rewardCoin.gameObject.SetActive(false);
        }
        else
        {
            this.t_reward.text = string.Format("{0}", LogUtility.GetReward(eEnemy));
            this.i_rewardCoin.gameObject.SetActive(true);
        }
        LogUtility.GetChallengeProgress(eEnemy, out float progress, out int numChallengesClaimed, out int numKills, out int numKillsForNextChallengeTier);
        for (int i = 0; i < this.challengeProgress.Count; i++)
        {
            this.challengeProgress[i].color = i >= numChallengesClaimed ? this.dotColorIncomplete : this.dotColorComplete;
        }
        this.barProgress.transform.localScale = new Vector3(progress, 1f, 1f);
        this.barProgress.material = progress >= 1f && !claimedAll ? this.rainbow : null;
        this.t_challengeCounter.text = string.Format("{0}/{1}", numKills >= numKillsForNextChallengeTier ? numKillsForNextChallengeTier : numKills, numKillsForNextChallengeTier);
        this.t_killsCounter.text = string.Format("Kills: {0}", numKills);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LogsDisplayEnemy() : base()
    {
        {} return;
    }
}
