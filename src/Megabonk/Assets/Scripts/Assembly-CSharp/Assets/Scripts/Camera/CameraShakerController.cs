// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5780

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using MilkShake;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Camera
{

    public partial class CameraShakerController : MonoBehaviour
    {
        public Shaker shaker; // 0x20
        public ShakePreset damageShake; // 0x28
        public ShakePreset objectImpactShake; // 0x30
        public ShakePreset grindShake; // 0x38
        public ShakePreset pylonSpawnShake; // 0x40
        [global::System.NonSerialized] public float damageShakeCooldown; // 0x48
        [global::System.NonSerialized] public float damageNextShakeReadyTime; // 0x4c
        [global::System.NonSerialized] public ShakeInstance grindShakeInstance; // 0x50
        // RVA: 0x4A5040 VA: 0x1804A5040
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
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
            Action<float> action11 = SmokeAndShakeObject.A_Impact;
            Action<float> action12 = new Action<float>(this.OnObjectImpact);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<float> action13 = delegate2 as Action<float>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                SmokeAndShakeObject.A_Impact = action13;
                Action<float> action14 = delegate2 as Action<float>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SmokeAndShakeObject.A_Impact = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action35 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action36 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate3 = Delegate.Combine(action35, action36);
            if (delegate3 != null)
            {
                Action<string, object, object> action37 = delegate3 as Action<string, object, object>;
                if (action37 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action37;
                Action<string, object, object> action38 = delegate3 as Action<string, object, object>;
                if (action38 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
            Action<bool> action15 = PlayerMovement.A_ToggleGrind;
            Action<bool> action16 = new Action<bool>(this.OnGrindToggle);
            Delegate delegate4 = Delegate.Combine(action15, action16);
            if (delegate4 != null)
            {
                Action<bool> action17 = delegate4 as Action<bool>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_ToggleGrind = action17;
                Action<bool> action18 = delegate4 as Action<bool>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_ToggleGrind = null;
            }
            Action action1 = FinalFightController.A_PylonsStarted;
            Action action2 = new Action(this.OnPylonsStarted);
            Delegate delegate5 = Delegate.Combine(action1, action2);
            if (delegate5 != null)
            {
                Action action = delegate5 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_PylonsStarted = action;
                Action action3 = delegate5 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_PylonsStarted = null;
            }
        }
        // RVA: 0x4A56E0 VA: 0x1804A56E0
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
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
            Action<float> action11 = SmokeAndShakeObject.A_Impact;
            Action<float> action12 = new Action<float>(this.OnObjectImpact);
            Delegate delegate2 = Delegate.Remove(action11, action12);
            if (delegate2 != null)
            {
                Action<float> action13 = delegate2 as Action<float>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                SmokeAndShakeObject.A_Impact = action13;
                Action<float> action14 = delegate2 as Action<float>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SmokeAndShakeObject.A_Impact = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action35 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action36 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate3 = Delegate.Remove(action35, action36);
            if (delegate3 != null)
            {
                Action<string, object, object> action37 = delegate3 as Action<string, object, object>;
                if (action37 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action37;
                Action<string, object, object> action38 = delegate3 as Action<string, object, object>;
                if (action38 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
            Action<bool> action15 = PlayerMovement.A_ToggleGrind;
            Action<bool> action16 = new Action<bool>(this.OnGrindToggle);
            Delegate delegate4 = Delegate.Remove(action15, action16);
            if (delegate4 != null)
            {
                Action<bool> action17 = delegate4 as Action<bool>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_ToggleGrind = action17;
                Action<bool> action18 = delegate4 as Action<bool>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_ToggleGrind = null;
            }
            Action action1 = FinalFightController.A_PylonsStarted;
            Action action2 = new Action(this.OnPylonsStarted);
            Delegate delegate5 = Delegate.Remove(action1, action2);
            if (delegate5 != null)
            {
                Action action = delegate5 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_PylonsStarted = action;
                Action action3 = delegate5 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_PylonsStarted = null;
            }
        }
        // RVA: 0x4A5DC0 VA: 0x1804A5DC0
        public void Start()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                return;
            }
            if ((SaveManager.__field_Instance).config == null)
            {
                return;
            }
            Shaker obj2;
            if (1 != 0)
            {
                obj2 = this.shaker;
            }
            else
            {
                Shaker shaker1 = this.shaker;
                obj2 = shaker1;
            }
            SaveManager saveManager2 = SaveManager.__field_Instance;
            if (saveManager2 != null)
            {
                object obj5;
                if (saveManager2.config == null)
                {
                    obj5 = saveManager2.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                    if (cfGameSettings1 == null)
                    {
                        obj5 = saveManager2.config;
                    }
                    else if (obj2 == null)
                    {
                        obj5 = saveManager2.config;
                    }
                    else
                    {
                        int num1 = saveManager2.config.cfGameSettings.camera_shake;
                        obj2.enabled = (num1 == 1); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A5D10 VA: 0x1804A5D10
        public void OnSettingUpdated(string setting, object oldValue, object newValue)
        {
            unsafe
            {
                if (setting != "camera_shake")
                {
                    return;
                }
                if (this.shaker != null)
                {
                    if (newValue != null)
                    {
                        if (!(newValue is int))
                        {
                            throw new InvalidCastException();
                        }
                        Shaker shaker1 = this.shaker;
                        int obj6 = (int)newValue;
                        int num1 = obj6;
                        shaker1.enabled = (num1 == 1);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4A5590 VA: 0x1804A5590
        public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
        {
            if (dc != null)
            {
                if ((1.0f >= dc.damage) == true)
                {
                    return;
                }
                string text1 = dc.damageSource;
                RuntimeHelpers.RunClassConstructor(typeof(ItemKevin).TypeHandle);
                if (text1 == ItemKevin.damageSource)
                {
                    return;
                }
                if (dc.damageSource == "HealthRegen")
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = this.damageNextShakeReadyTime;
                if ((real1 > MyTime.time) == true)
                {
                    return;
                }
                float real2 = MyTime.time + this.damageShakeCooldown;
                this.damageNextShakeReadyTime = real2;
                if (this.shaker == null)
                {
                    var obj6 = this.shaker;
                }
                else
                {
                    ShakeInstance shakeInstance1 = this.shaker.Shake(this.damageShake, 0);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A5CA0 VA: 0x1804A5CA0
        public void OnObjectImpact(float shakeMultiplier)
        {
            object obj1;
            if (this.objectImpactShake == null)
            {
                obj1 = this.objectImpactShake;
            }
            else
            {
                this.objectImpactShake.strength = shakeMultiplier + shakeMultiplier;
                if (this.shaker == null)
                {
                    obj1 = this.shaker;
                }
                else
                {
                    this.shaker.Shake(this.objectImpactShake, 0); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A5C30 VA: 0x1804A5C30
        public void OnGrindToggle(bool isGrinding)
        {
            if (isGrinding)
            {
                if (this.shaker == null)
                {
                    throw new NullReferenceException();
                }
                ShakeInstance shakeInstance1 = this.shaker.Shake(this.grindShake, 0);
                this.grindShakeInstance = shakeInstance1;
                return;
            }
            if (this.grindShakeInstance == null)
            {
                return;
            }
            this.grindShakeInstance.Stop(0.1f, true); return;
        }
        // RVA: 0x4A5CE0 VA: 0x1804A5CE0
        public void OnPylonsStarted()
        {
            if (this.shaker == null)
            {
                throw new NullReferenceException();
            }
            this.shaker.Shake(this.pylonSpawnShake, 0); return;
        }
        // RVA: 0x4A5EF0 VA: 0x1804A5EF0
        public CameraShakerController() : base()
        {
            this.damageShakeCooldown = 0.25f;
            {} return;
        }
    }
}
