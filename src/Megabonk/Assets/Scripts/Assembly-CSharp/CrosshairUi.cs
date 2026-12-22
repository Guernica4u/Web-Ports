using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4978

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class CrosshairUi : MonoBehaviour
{
    public Image crosshairOuter; // 0x20
    public RawImage crosshairInner; // 0x28
    public RectTransform parentCrosshair; // 0x30
    public CanvasGroup group; // 0x38
    public Color hoveringEnemyColor; // 0x40
    public Color hoveringMarkedEnemyColor; // 0x50
    public float movingSize; // 0x60
    public float airborneSize; // 0x64
    [global::System.NonSerialized] public float globalSizeMultiplier; // 0x68
    [global::System.NonSerialized] public float defaultSize; // 0x6c
    [global::System.NonSerialized] public float desiredSize; // 0x70
    [global::System.NonSerialized] public bool hoveringEnemy; // 0x74
    [global::System.NonSerialized] public bool isVisible; // 0x75
    public static float yMin; // static @0x0
    public static float yMax; // static @0x4
    // RVA: 0x52FB10 VA: 0x18052FB10
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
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
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<WeaponBase> action13 = delegate2 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate2 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action<WeaponBase> action15 = WeaponInventory.A_WeaponRemoved;
        Action<WeaponBase> action16 = new Action<WeaponBase>(this.OnWeaponRemoved);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<WeaponBase> action17 = delegate3 as Action<WeaponBase>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponRemoved = action17;
            Action<WeaponBase> action18 = delegate3 as Action<WeaponBase>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponRemoved = null;
        }
    }
    // RVA: 0x5305F0 VA: 0x1805305F0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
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
        Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
        Action<WeaponBase> action12 = new Action<WeaponBase>(this.OnWeaponAdded);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<WeaponBase> action13 = delegate2 as Action<WeaponBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponAdded = action13;
            Action<WeaponBase> action14 = delegate2 as Action<WeaponBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponAdded = null;
        }
        Action<WeaponBase> action15 = WeaponInventory.A_WeaponRemoved;
        Action<WeaponBase> action16 = new Action<WeaponBase>(this.OnWeaponRemoved);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<WeaponBase> action17 = delegate3 as Action<WeaponBase>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            WeaponInventory.A_WeaponRemoved = action17;
            Action<WeaponBase> action18 = delegate3 as Action<WeaponBase>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            WeaponInventory.A_WeaponRemoved = null;
        }
    }
    // RVA: 0x530BD0 VA: 0x180530BD0
    public void Start()
    {
        this.desiredSize = this.defaultSize;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 != null)
        {
            this.RefreshAlpha();
            this.RefreshSize();
        }
        this.CheckVisible(); return;
    }
    // RVA: 0x52FE40 VA: 0x18052FE40
    public void CheckVisible()
    {
        object obj7;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            return;
        }
        if (myPlayer1.inventory == null)
        {
            var obj2 = myPlayer1.inventory;
            return;
        }
        WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
        if (weaponInventory1 == null)
        {
            return;
        }
        if (myPlayer1.inventory.weaponInventory.weapons == null)
        {
            return;
        }
        bool flag1 = this.isVisible;
        this.isVisible = false;
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            goto L_18052ffaf;
        }
        L_18052ffae:
        throw new NullReferenceException();
        L_18052ffaf:
        if (myPlayer2.inventory == null)
        {
            throw new NullReferenceException();
        }
        WeaponInventory weaponInventory2 = myPlayer2.inventory.weaponInventory;
        if (weaponInventory2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory.weaponInventory.hasAimableWeapon)
        {
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer3.playerInput == null)
            {
                throw new NullReferenceException();
            }
            bool flag2 = myPlayer3.playerInput.aiming;
            this.isVisible = flag2;
        }
        if (this.isVisible != flag1)
        {
            object obj10;
            if (this.crosshairInner == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.crosshairInner.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            bool flag3 = this.isVisible;
            gameObject1.SetActive(flag3);
            if (this.crosshairOuter == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.crosshairOuter.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            bool flag4 = this.isVisible;
            gameObject2.SetActive(flag4);
        }
    }
    // RVA: 0x530CC0 VA: 0x180530CC0
    public void Update()
    {
        this.CheckVisible();
        if (MyTime.paused) return;
        if (!this.isVisible) return;
        this.parentCrosshair.position = CrosshairUi.GetCrosshairRaycastPosition();
        if (MyPlayer.Instance.playerMovement.GetMovementState() == EMovementState.Airborne)
        {
            this.desiredSize = this.airborneSize;
        }
        else
        {
            this.desiredSize = MyPlayer.Instance.playerMovement.GetSpeed() > 5f ? this.movingSize : this.defaultSize;
        }
        RectTransform rect = this.crosshairOuter.rectTransform;
        Vector2 size = rect.sizeDelta;
        float v = Mathf.Lerp(size.x, this.desiredSize * this.globalSizeMultiplier, Mathf.Clamp01(Time.deltaTime * 6f));
        rect.sizeDelta = new Vector2(v, v);
    }
    // RVA: 0x5300A0 VA: 0x1805300A0
    public void FixedUpdate()
    {
        RaycastHit hit = default;
        if (UnityEngine.Camera.main == null) return;
        Ray ray = UnityEngine.Camera.main.ScreenPointToRay(CrosshairUi.GetCrosshairRaycastPosition());
        bool didHit = Physics.Raycast(ray, out hit, 999f, GameManager.Instance.whatIsEnemy);
        bool wasHovering = this.hoveringEnemy;
        if (didHit)
        {
            if (wasHovering) return;
            this.hoveringEnemy = true;
            this.crosshairOuter.color = this.hoveringEnemyColor;
            this.crosshairInner.color = this.hoveringEnemyColor;
            EnemyManager.Instance.GetEnemy(hit.collider, out Enemy enemy);
            if (enemy == null) return;
            if (!PassiveAbilityBullseye.IsMarkedEnemy(enemy)) return;
            this.crosshairOuter.color = this.hoveringMarkedEnemyColor;
            this.crosshairInner.color = this.hoveringMarkedEnemyColor;
        }
        else
        {
            if (!wasHovering) return;
            this.hoveringEnemy = false;
            this.crosshairOuter.color = Color.white;
            this.crosshairInner.color = Color.white;
        }
    }
    // RVA: 0x52FFC0 VA: 0x18052FFC0
    public void FindDesiredSize()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj2;
            if (myPlayer1.playerMovement == null)
            {
                obj2 = myPlayer1.playerMovement;
            }
            else
            {
                EMovementState eMovementState1 = myPlayer1.playerMovement.GetMovementState();
                if (eMovementState1 == EMovementState.Airborne)
                {
                    this.desiredSize = this.airborneSize;
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.playerMovement == null)
                    {
                        obj2 = myPlayer2.playerMovement;
                    }
                    else
                    {
                        float real1 = myPlayer2.playerMovement.GetSpeed();
                        if ((real1 > 5.0f) == true)
                        {
                            this.desiredSize = this.movingSize;
                            return;
                        }
                        this.desiredSize = this.defaultSize;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x530400 VA: 0x180530400
    public static Vector3 GetCrosshairRaycastPosition()
    {
        Vector3 __ret = default;
        int num1 = Screen.height;
        float real1 = (float)(num1) * 0.5f;
        RuntimeHelpers.RunClassConstructor(typeof(CrosshairUi).TypeHandle);
        float real2 = CrosshairUi.yMin;
        float real3 = CrosshairUi.yMax;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj8;
            if (saveManager1.config == null)
            {
                obj8 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    obj8 = saveManager1.config;
                }
                else
                {
                    float real4 = (0f > cfGameSettings1.crosshair_height) == true ? 0f : ((cfGameSettings1.crosshair_height) > (1.0f)) == false ? cfGameSettings1.crosshair_height : 1.0f;
                    int num2 = Screen.width;
                    __ret.z = 0.0f;
                    __ret.x = (float)(num2) * 0.5f;
                    __ret.y = ((real3 - real2) * real4 + real2) * ((float)(num1) * 0.5f) + real1;
                    return __ret;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x530590 VA: 0x180530590
    public static Vector3 GetCrosshairUiPosition()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CrosshairUi).TypeHandle);
        Vector3 vector31 = CrosshairUi.GetCrosshairRaycastPosition();
        return vector31;
    }
    // RVA: 0x530920 VA: 0x180530920
    public void OnSettingUpdated(string settingName, object oldValue, object newValue)
    {
        if (settingName == "crosshair_size")
        {
            this.RefreshSize();
            return;
        }
        if (settingName != "crosshair_alpha")
        {
            return;
        }
        this.RefreshAlpha(); return;
    }
    // RVA: 0x5309B0 VA: 0x1805309B0
    public void OnWeaponAdded(WeaponBase weapon)
    {
        if (weapon == null)
        {
            return;
        }
        this.CheckVisible(); return;
    }
    // RVA: 0x5309B0 VA: 0x1805309B0
    public void OnWeaponRemoved(WeaponBase weapon)
    {
        if (weapon == null)
        {
            return;
        }
        this.CheckVisible(); return;
    }
    // RVA: 0x530A80 VA: 0x180530A80
    public void RefreshSize()
    {
        if (this.parentCrosshair == null)
        {
            var obj5 = this.parentCrosshair;
        }
        else
        {
            Transform transform1 = this.parentCrosshair.transform;
            float real1 = Vector3.one.x;
            float real2 = Vector3.one.y;
            float real3 = Vector3.one.x;
            float real4 = Vector3.one.z;
            Vector3 vector31 = Vector3.one;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj9;
                if (saveManager1.config == null)
                {
                    obj9 = saveManager1.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                    if (cfGameSettings1 == null)
                    {
                        obj9 = saveManager1.config;
                    }
                    else
                    {
                        float real5 = cfGameSettings1.crosshair_size * real4;
                        float real6 = (cfGameSettings1.crosshair_size * vector31).x;
                        float real7 = cfGameSettings1.crosshair_size * real2;
                        if (transform1 == null)
                        {
                            obj9 = saveManager1.config;
                        }
                        else
                        {
                            transform1.localScale = new Vector3 { x = real6, y = real7, z = real5 };
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5309C0 VA: 0x1805309C0
    public void RefreshAlpha()
    {
        CanvasGroup canvasGroup1 = this.group;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj3;
            if (saveManager1.config == null)
            {
                obj3 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    obj3 = saveManager1.config;
                }
                else if (canvasGroup1 == null)
                {
                    obj3 = saveManager1.config;
                }
                else
                {
                    canvasGroup1.alpha = cfGameSettings1.crosshair_alpha; return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x530FA0 VA: 0x180530FA0
    public CrosshairUi() : base()
    {
        this.movingSize = 50.0f;
        this.airborneSize = 65.0f;
        this.globalSizeMultiplier = 1.0f;
        this.defaultSize = 40.0f;
        {} return;
    }
    // RVA: 0x530F50 VA: 0x180530F50
    static CrosshairUi()
    {
        CrosshairUi.yMin = 0.05f;
        CrosshairUi.yMax = 0.5f;
    }
}
