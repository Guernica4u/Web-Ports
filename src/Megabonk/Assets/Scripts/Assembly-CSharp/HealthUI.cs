using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5179

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class HealthUI : MonoBehaviour
{
    public Transform healthBar; // 0x20
    public Transform shieldBar; // 0x28
    public Transform overhealBar; // 0x30
    public CanvasGroup canvasGroup; // 0x38
    [global::System.NonSerialized] public Vector3 defaultPosition; // 0x40
    public TextMeshProUGUI t_hp; // 0x50
    public TextMeshProUGUI t_shield; // 0x58
    public bool followPlayer; // 0x60
    // RVA: 0x3884A0 VA: 0x1803884A0
    public void Awake()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            goto L_180388d2e;
        }
        L_180388d2d:
        throw new NullReferenceException();
        L_180388d2e:
        Vector3 vector31 = transform1.localPosition;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.defaultPosition.x = real2;
        this.defaultPosition.y = real4;
        float real5 = vector31.z;
        this.defaultPosition.z = real5;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if ((SaveManager.__field_Instance).config != null)
            {
                object obj5;
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager2.config == null)
                {
                    throw new NullReferenceException();
                }
                CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = cfGameSettings1.hp_bar_color;
                this.SetHealthBarColor((EHpBarColor)(num1));
            }
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamageTaken);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<PlayerHealth> action11 = PlayerHealth.A_MaxValuesChanged;
        Action<PlayerHealth> action12 = new Action<PlayerHealth>(this.OnMaxValuesChanged);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<PlayerHealth> action13 = delegate2 as Action<PlayerHealth>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_MaxValuesChanged = action13;
            Action<PlayerHealth> action14 = delegate2 as Action<PlayerHealth>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_MaxValuesChanged = null;
        }
        Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
        Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
        Delegate delegate3 = Delegate.Combine(action35, action36);
        if (delegate3 != null)
        {
            Action<PlayerHealth, float, bool> action37 = delegate3 as Action<PlayerHealth, float, bool>;
            if (action37 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Heal = action37;
            Action<PlayerHealth, float, bool> action38 = delegate3 as Action<PlayerHealth, float, bool>;
            if (action38 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Heal = null;
        }
        Action<PlayerHealth> action15 = PlayerHealth.A_OverhealUpdate;
        Action<PlayerHealth> action16 = new Action<PlayerHealth>(this.OnOverhealChanged);
        Delegate delegate4 = Delegate.Combine(action15, action16);
        if (delegate4 != null)
        {
            Action<PlayerHealth> action17 = delegate4 as Action<PlayerHealth>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_OverhealUpdate = action17;
            Action<PlayerHealth> action18 = delegate4 as Action<PlayerHealth>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_OverhealUpdate = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action19 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action110 = new Action<PlayerInventory>(this.OnPlayerInventoryInit);
        Delegate delegate5 = Delegate.Combine(action19, action110);
        if (delegate5 != null)
        {
            Action<PlayerInventory> action111 = delegate5 as Action<PlayerInventory>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action111;
            Action<PlayerInventory> action112 = delegate5 as Action<PlayerInventory>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
        Action action1 = SpawnPlayerPortal.A_PortalOpen;
        Action action2 = new Action(this.OnPortalOpen);
        Delegate delegate6 = Delegate.Combine(action1, action2);
        if (delegate6 != null)
        {
            Action action = delegate6 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalOpen = action;
            Action action3 = delegate6 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalOpen = null;
        }
        Action action4 = SpawnPlayerPortal.A_PortalClosed;
        Action action5 = new Action(this.OnPortalClose);
        Delegate delegate7 = Delegate.Combine(action4, action5);
        if (delegate7 != null)
        {
            Action action6 = delegate7 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalClosed = action6;
            Action action7 = delegate7 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalClosed = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action39 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action310 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate8 = Delegate.Combine(action39, action310);
        if (delegate8 != null)
        {
            Action<string, object, object> action311 = delegate8 as Action<string, object, object>;
            if (action311 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action311;
            Action<string, object, object> action312 = delegate8 as Action<string, object, object>;
            if (action312 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x388E10 VA: 0x180388E10
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamageTaken);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<PlayerHealth> action11 = PlayerHealth.A_MaxValuesChanged;
        Action<PlayerHealth> action12 = new Action<PlayerHealth>(this.OnMaxValuesChanged);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<PlayerHealth> action13 = delegate2 as Action<PlayerHealth>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_MaxValuesChanged = action13;
            Action<PlayerHealth> action14 = delegate2 as Action<PlayerHealth>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_MaxValuesChanged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnPlayerInventoryInit);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<PlayerInventory> action17 = delegate3 as Action<PlayerInventory>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action17;
            Action<PlayerInventory> action18 = delegate3 as Action<PlayerInventory>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
        Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
        Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
        Delegate delegate4 = Delegate.Remove(action35, action36);
        if (delegate4 != null)
        {
            Action<PlayerHealth, float, bool> action37 = delegate4 as Action<PlayerHealth, float, bool>;
            if (action37 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Heal = action37;
            Action<PlayerHealth, float, bool> action38 = delegate4 as Action<PlayerHealth, float, bool>;
            if (action38 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Heal = null;
        }
        Action<PlayerHealth> action19 = PlayerHealth.A_OverhealUpdate;
        Action<PlayerHealth> action110 = new Action<PlayerHealth>(this.OnOverhealChanged);
        Delegate delegate5 = Delegate.Remove(action19, action110);
        if (delegate5 != null)
        {
            Action<PlayerHealth> action111 = delegate5 as Action<PlayerHealth>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_OverhealUpdate = action111;
            Action<PlayerHealth> action112 = delegate5 as Action<PlayerHealth>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_OverhealUpdate = null;
        }
        Action action1 = SpawnPlayerPortal.A_PortalOpen;
        Action action2 = new Action(this.OnPortalOpen);
        Delegate delegate6 = Delegate.Remove(action1, action2);
        if (delegate6 != null)
        {
            Action action = delegate6 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalOpen = action;
            Action action3 = delegate6 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalOpen = null;
        }
        Action action4 = SpawnPlayerPortal.A_PortalClosed;
        Action action5 = new Action(this.OnPortalClose);
        Delegate delegate7 = Delegate.Remove(action4, action5);
        if (delegate7 != null)
        {
            Action action6 = delegate7 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            SpawnPlayerPortal.A_PortalClosed = action6;
            Action action7 = delegate7 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SpawnPlayerPortal.A_PortalClosed = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action39 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action310 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate8 = Delegate.Remove(action39, action310);
        if (delegate8 != null)
        {
            Action<string, object, object> action311 = delegate8 as Action<string, object, object>;
            if (action311 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action311;
            Action<string, object, object> action312 = delegate8 as Action<string, object, object>;
            if (action312 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x389620 VA: 0x180389620
    public void OnPlayerInventoryInit(PlayerInventory inventory)
    {
        if (inventory == null)
        {
            throw new NullReferenceException();
        }
        this.UpdateBars(inventory.playerHealth); return;
    }
    // RVA: 0x389A20 VA: 0x180389A20
    public void Start()
    {
        if (GameManager.Instance != null)
        {
            goto L_180389aa8;
        }
        GameManager gameManager1 = GameManager.Instance;
        L_180389aa7:
        throw new NullReferenceException();
        L_180389aa8:
        PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
        if (playerInventory1 != null)
        {
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            PlayerInventory playerInventory2 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory2 == null)
            {
                throw new NullReferenceException();
            }
            this.UpdateBars(playerInventory2.playerHealth);
        }
        this.RefreshHud(); return;
    }
    // RVA: 0x389E90 VA: 0x180389E90
    public void Update()
    {
        if (!this.followPlayer) return;
        Transform playerTransform = GameManager.Instance.GetPlayer().transform;
        Transform cameraTransform = PlayerCamera.Instance.transform;
        Vector3 forward = cameraTransform.forward;
        float angle = Vector3.Angle(forward, Vector3.up);
        if (!(0f > forward.y)) return;
        float t = (180f - angle) / 90f;
        Vector3 direction = VectorExtensions.XZVector(cameraTransform.position - playerTransform.position).normalized;
        this.transform.localPosition = direction * (1f - t) * 2f + this.defaultPosition;
    }
    // RVA: 0x389AB0 VA: 0x180389AB0
    public void UpdateBars(PlayerHealth ph)
    {
        object obj7;
        float real2;
        float num4;
        float num6;
        if (ph != null)
        {
            goto L_180389e03;
        }
        L_180389e02:
        throw new NullReferenceException();
        L_180389e03:
        float real1 = (float)(ph.maxHp);
        if (this.healthBar == null)
        {
            obj7 = this.healthBar;
            real2 = (float)(ph.hp) / (float)(ph.maxHp);
            throw new NullReferenceException();
        }
        float real3 = (float)(ph.hp) / (float)(ph.maxHp);
        Transform transform1 = this.healthBar.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.localScale = new Vector3 { x = real3, y = 1.0f, z = 1.0f };
        TextMeshProUGUI textMeshProUgui1 = this.t_hp;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (textMeshProUgui1 != null)
        {
            TextMeshProUGUI textMeshProUgui2 = this.t_hp;
            int num3 = ph.GetCombinedHp();
            num4 = num3;
            object obj11 = (object)(num3);
            int num5 = ph.GetCombinedMaxHp();
            num6 = num5;
            object obj12 = (object)(num5);
            string text1 = string.Format("{0:N0}/{1:N0}", obj11, obj12);
            if (textMeshProUgui2 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui2.text = text1;
        }
        if (this.shieldBar == null)
        {
            throw new NullReferenceException();
        }
        if ((0f >= ph.maxShield) == true)
        {
            Transform transform2 = (Transform)(((Transform)(object)(this.shieldBar)).parent);
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = transform2.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
        }
        else
        {
            Transform transform3 = (Transform)(((Transform)(object)(this.shieldBar)).parent);
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = transform3.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            if (!(gameObject2.activeInHierarchy))
            {
                if (this.shieldBar == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform4 = (Transform)(((Transform)(object)(this.shieldBar)).parent);
                if (transform4 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject3 = transform4.gameObject;
                if (gameObject3 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject3.SetActive(true);
            }
            if (this.shieldBar == null)
            {
                obj7 = this.shieldBar;
                real2 = ph.shield / ph.maxShield;
                throw new NullReferenceException();
            }
            float real5 = ph.shield / ph.maxShield;
            Transform transform5 = this.shieldBar.transform;
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            transform5.localScale = new Vector3 { x = real5, y = 1.0f, z = 1.0f };
            TextMeshProUGUI textMeshProUgui3 = this.t_shield;
            if (textMeshProUgui3 != null)
            {
                num4 = ph.shield;
                TextMeshProUGUI textMeshProUgui4 = this.t_shield;
                object obj23 = (object)(num4);
                num6 = ph.maxShield;
                object obj24 = (object)(num6);
                string text2 = string.Format("{0:N0}/{1:N0}", obj23, obj24);
                if (textMeshProUgui4 == null)
                {
                    throw new NullReferenceException();
                }
                textMeshProUgui4.text = text2;
            }
        }
        float real6 = (float)(ph.maxHp) + ph.maxOverheal;
        if (this.overhealBar == null)
        {
            obj7 = this.overhealBar;
            real2 = ph.overheal / ((float)(ph.maxHp) + ph.maxOverheal);
            throw new NullReferenceException();
        }
        float real7 = ph.overheal / ((float)(ph.maxHp) + ph.maxOverheal);
        Transform transform6 = this.overhealBar.transform;
        if (transform6 == null)
        {
            throw new NullReferenceException();
        }
        transform6.localScale = new Vector3 { x = real7, y = 1.0f, z = 1.0f };
    }
    // RVA: 0x389E20 VA: 0x180389E20
    public void UpdateHealthBar(Transform bar, float value, float max)
    {
        if (bar != null)
        {
            Transform transform1 = bar.transform;
            if (transform1 == null)
            {
                float real1 = value / max;
            }
            else
            {
                float real2 = value / max;
                transform1.localScale = new Vector3 { x = value / max, y = 1.0f, z = 1.0f };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x389680 VA: 0x180389680
    public void OnPortalOpen()
    {
        if (!this.followPlayer)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x389640 VA: 0x180389640
    public void OnPortalClose()
    {
        if (!this.followPlayer)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(true); return;
    }
    // RVA: 0x388E00 VA: 0x180388E00
    public void OnHeal(PlayerHealth ph, float amount, bool isShield)
    {
        this.UpdateBars(ph); return;
    }
    // RVA: 0x388E00 VA: 0x180388E00
    public void OnDamageTaken(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
    {
        this.UpdateBars(ph); return;
    }
    // RVA: 0x388E00 VA: 0x180388E00
    public void OnMaxValuesChanged(PlayerHealth ph)
    {
        this.UpdateBars(ph); return;
    }
    // RVA: 0x388E00 VA: 0x180388E00
    public void OnOverhealChanged(PlayerHealth ph)
    {
        this.UpdateBars(ph); return;
    }
    // RVA: 0x3896C0 VA: 0x1803896C0
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        unsafe
        {
            if (settingName == "hp_bar_color")
            {
                if (newValue == null)
                {
                    throw new NullReferenceException();
                }
                if (!(newValue is EHpBarColor))
                {
                    throw new InvalidCastException();
                }
                EHpBarColor obj5 = (EHpBarColor)newValue;
                this.SetHealthBarColor((EHpBarColor)(((int)obj5)));
            }
            if (settingName == "show_hud")
            {
                this.RefreshHud();
            }
            return;
        }
    }
    // RVA: 0x389790 VA: 0x180389790
    public void RefreshHud()
    {
        object obj2;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            return;
        }
        if (saveManager1.config == null)
        {
            obj2 = saveManager1.config;
            return;
        }
        if (saveManager1.config.cfGameSettings == null)
        {
            obj2 = saveManager1.config;
            return;
        }
        CanvasGroup canvasGroup1 = this.canvasGroup;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(canvasGroup1 != null))
        {
            return;
        }
        CanvasGroup canvasGroup2 = this.canvasGroup;
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            if (saveManager2.config == null)
            {
                var obj8 = saveManager2.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    float real1 = saveManager2.config.cfGameSettings.show_hud != 1 ? 0f : 1.0f;
                    if (canvasGroup2 != null)
                    {
                        canvasGroup2.alpha = real1; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x389920 VA: 0x180389920
    public void SetHealthBarColor(EHpBarColor color)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = MyColorUtility.GetHealthBarColor(color);
        if (this.healthBar == null)
        {
            float real1 = color1.a;
            float real2 = color1.b;
            float real3 = color1.g;
            float real4 = color1.r;
            Transform transform1 = this.healthBar;
        }
        else
        {
            float real5 = color1.a;
            float real6 = color1.b;
            float real7 = color1.g;
            float real8 = color1.r;
            RawImage rawImage1 = this.healthBar.GetComponent<RawImage>();
            if (rawImage1 != null)
            {
                rawImage1.color = new Color { r = real8, g = real7, b = real6, a = 0.75f };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x38A1F0 VA: 0x18038A1F0
    public HealthUI() : base()
    {
        this.followPlayer = true;
        {} return;
    }
}
