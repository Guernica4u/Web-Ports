using System.Collections.Generic;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5492

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{

    public partial class DamageSource
    {
        public string damageSource; // 0x10
        public float addedAtTime; // 0x18
        public float damage; // 0x1c
        // RVA: 0x401450 VA: 0x180401450
        public DamageSource(string damageSource, float addedAtTime) : base()
        {
            this.damageSource = damageSource;
            this.addedAtTime = addedAtTime;
        }
        // RVA: 0x400D50 VA: 0x180400D50
        public void AddDamage(float d)
        {
            float real1 = d + this.damage;
            this.damage = real1;
        }
        // RVA: 0x4011E0 VA: 0x1804011E0
        public int GetLevel()
        {
            unsafe
            {
                object obj7;
                object num1 = default;
                object num2 = default;
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(EWeapon).TypeHandle);
                string obj4;
                if (1 != 0)
                {
                    obj4 = this.damageSource;
                }
                else
                {
                    string text1 = this.damageSource;
                    RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                    obj4 = text1;
                }
                if (Enum.TryParse(type1, obj4, true, out num1))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        if (myPlayer1.inventory == null)
                        {
                            obj7 = myPlayer1.inventory;
                        }
                        else
                        {
                            WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
                            if (weaponInventory1 == null)
                            {
                                obj7 = myPlayer1.inventory;
                            }
                            else if (num1 == null)
                            {
                                obj7 = myPlayer1.inventory;
                            }
                            else
                            {
                                if (!(num1 is EWeapon))
                                {
                                    throw new InvalidCastException();
                                }
                                WeaponInventory weaponInventory2 = myPlayer1.inventory.weaponInventory;
                                EWeapon obj10 = (EWeapon)num1;
                                int num4 = weaponInventory2.GetWeaponLevel((EWeapon)(((int)obj10)));
                                return num4;
                            }
                        }
                    }
                }
                else
                {
                    Type type2 = Type.GetTypeFromHandle(typeof(EItem).TypeHandle);
                    string obj12;
                    if (1 != 0)
                    {
                        obj12 = this.damageSource;
                    }
                    else
                    {
                        string text2 = this.damageSource;
                        RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                        obj12 = text2;
                    }
                    if (Enum.TryParse(type2, obj12, true, out num2))
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 != null)
                        {
                            if (myPlayer2.inventory == null)
                            {
                                obj7 = myPlayer2.inventory;
                            }
                            else
                            {
                                ItemInventory itemInventory1 = myPlayer2.inventory.itemInventory;
                                if (itemInventory1 == null)
                                {
                                    obj7 = myPlayer2.inventory;
                                }
                                else if (num2 == null)
                                {
                                    obj7 = myPlayer2.inventory;
                                }
                                else
                                {
                                    if (!(num2 is EItem))
                                    {
                                        throw new InvalidCastException();
                                    }
                                    ItemInventory itemInventory2 = myPlayer2.inventory.itemInventory;
                                    EItem obj17 = (EItem)num2;
                                    int num5 = itemInventory2.GetAmount((EItem)(((int)obj17)));
                                    return num5;
                                }
                            }
                        }
                    }
                    else
                    {
                        return 1;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x400D60 VA: 0x180400D60
        public Texture GetIcon()
        {
            if (Enum.TryParse(typeof(EWeapon), this.damageSource, true, out object weapon))
            {
                WeaponData weaponData = DataManager.Instance.GetWeapon((EWeapon)weapon);
                if (weaponData != null) return weaponData.GetIcon();
            }
            else if (Enum.TryParse(typeof(EItem), this.damageSource, true, out object item))
            {
                ItemData itemData = DataManager.Instance.GetItem((EItem)item);
                if (itemData != null) return itemData.GetIcon();
            }
            else if (Enum.TryParse(typeof(EDebuff), this.damageSource, true, out object debuff))
            {
                return IconManager.Instance.GetDebuffIcon((EDebuff)debuff);
            }
            else if (this.damageSource == "Thorns")
            {
                return IconManager.Instance.thornsIcon;
            }
            else if (this.damageSource == "Zap")
            {
                return IconManager.Instance.zapIcon;
            }
            else if (this.damageSource == "Shadowstep")
            {
                return IconManager.Instance.shadowStepIcon;
            }
            else if (this.damageSource == PassiveAbilityBullseye.damageSource)
            {
                return IconManager.Instance.bullseyeIcon;
            }
            else
            {
                return IconManager.Instance.questionMark;
            }
            throw new NullReferenceException();
        }
    }
}
