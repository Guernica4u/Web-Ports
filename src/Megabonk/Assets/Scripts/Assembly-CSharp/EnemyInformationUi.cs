using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4938

using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class EnemyInformationUi : MonoBehaviour
{
    public GameObject parent; // 0x20
    public TextMeshProUGUI t_enemies; // 0x28
    public RawImage i_enemies; // 0x30
    public ScalingEntry scalingEntryHp; // 0x38
    public ScalingEntry scalingEntryDmg; // 0x40
    public ScalingEntry scalingEntrySpeed; // 0x48
    [global::System.NonSerialized] public float updateInterval; // 0x50
    [global::System.NonSerialized] public float nextUpdateTime; // 0x54
    // RVA: 0x517E00 VA: 0x180517E00
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdate);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x518430 VA: 0x180518430
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdate);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x518750 VA: 0x180518750
    public void Start()
    {
        this.Refresh(); return;
    }
    // RVA: 0x518580 VA: 0x180518580
    public void OnSettingUpdate(string name, object oldVal, object newVal)
    {
        if ((name) == ("debug_enemy_scaling"))
        {
            this.Refresh();
        }
    }
    // RVA: 0x5185E0 VA: 0x1805185E0
    public void Refresh()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 == null)
        {
            return;
        }
        if (this.parent == null)
        {
            var obj4 = this.parent;
        }
        else
        {
            GameObject gameObject1 = this.parent.gameObject;
            SaveManager saveManager2 = SaveManager.__field_Instance;
            if (saveManager2 != null)
            {
                object obj7;
                if (saveManager2.config == null)
                {
                    obj7 = saveManager2.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                    if (cfGameSettings1 == null)
                    {
                        obj7 = saveManager2.config;
                    }
                    else if (gameObject1 == null)
                    {
                        obj7 = saveManager2.config;
                    }
                    else
                    {
                        int num1 = saveManager2.config.cfGameSettings.debug_enemy_scaling;
                        gameObject1.SetActive((num1 == 1));
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x517F50 VA: 0x180517F50
    public void FixedUpdate()
    {
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.isPlaying) return;
        if (!PlayerStats.HasStats()) return;
        if (!this.parent.gameObject.activeInHierarchy) return;
        if (this.nextUpdateTime > MyTime.time) return;
        EnemyManager enemyManager = EnemyManager.Instance;
        if (enemyManager == null) return;
        if (enemyManager.summonerController == null) return;
        if (enemyManager.summonerController.stageSummoner == null) return;
        this.nextUpdateTime = MyTime.time + this.updateInterval;

        EnemyManager manager = EnemyManager.Instance;
        SummonerController summonerController = manager.summonerController;
        int numEnemies = manager.numEnemies;
        int numTargetEnemies = summonerController.stageSummoner.GetNumTargetEnemies();
        this.t_enemies.text = string.Format("{0} / {1}", numEnemies, numTargetEnemies);
        this.i_enemies.transform.localScale = new Vector3(Mathf.Clamp01((float)numEnemies / (float)numTargetEnemies), 1f, 0f);

        float hpMultiplier = CombatScaling.GetHpMultiplierAddition(out float hpBase, out float hpSwarm, out float hpStage);
        this.scalingEntryHp.Set(string.Format("{0:N1}x", hpMultiplier), hpBase, hpStage, hpSwarm);
        float damageMultiplier = CombatScaling.GetDamageMultiplierAddition(out float dmgBase, out float dmgSwarm, out float dmgStage);
        this.scalingEntryDmg.Set(string.Format("{0:N1}x", damageMultiplier), dmgBase, dmgStage, dmgSwarm);
        float speedMultiplier = CombatScaling.GetSpeedMultiplierAddition(out float spdBase, out float spdSwarm, out float spdStage);
        this.scalingEntrySpeed.Set(string.Format("{0:N1}x", speedMultiplier), spdBase, spdStage, spdSwarm);
    }
    // RVA: 0x518760 VA: 0x180518760
    public EnemyInformationUi() : base()
    {
        this.updateInterval = 0.5f;
        {} return;
    }
}
