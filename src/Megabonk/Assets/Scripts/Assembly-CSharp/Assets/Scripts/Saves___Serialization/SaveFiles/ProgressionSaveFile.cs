using System.Linq;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5479

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.SaveFiles
{

    [Serializable]
    public partial class ProgressionSaveFile
    {
        public int gold; // 0x10
        public int silver; // 0x14
        public Dictionary<EShopItem, int> shopItems; // 0x18
        public Dictionary<ECharacter, CharacterProgression> characterProgression; // 0x20
        public HashSet<string> achievements; // 0x28
        public HashSet<string> claimedAchievements; // 0x30
        public HashSet<string> purchases; // 0x38
        public HashSet<string> inactivated; // 0x40
        public bool hasNewQuestDone; // 0x48
        public MenuMeta menuMeta; // 0x50
        public HashSet<string> newUnlockables; // 0x58
        public HashSet<string> newShopItems; // 0x60
        public HashSet<string> newMaps; // 0x68
        public static Action<int> A_SilverChanged; // static @0x0
        public static Action<MyAchievement> A_AchievementClaimed; // static @0x8
        public static Action<UnlockableBase> A_UnlockablePurchased; // static @0x10
        // RVA: 0x40FEF0 VA: 0x18040FEF0
        public void Init()
        {
            unsafe
            {
                ProgressionSaveFile progressionSaveFile2;
                ProgressionSaveFile progressionSaveFile1 = this;
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(EShopItem).TypeHandle);
                RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                Array array1 = Enum.GetValues(type1);
                if (array1 == null)
                {
                    throw new NullReferenceException();
                }
                IEnumerator enumerator1 = array1.GetEnumerator();
                IEnumerator enumerator2 = enumerator1;
                long num2 = 0;
                object obj6 = null;
                IEnumerator enumerator3 = enumerator1;
                try
                {
                    while (enumerator3 != null)
                    {
                        if (!(enumerator3.MoveNext()))
                        {
                            goto L_180410164;
                        }
                        if (enumerator3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        IEnumerator enumerator4 = enumerator3;
                        IEnumerator enumerator5 = enumerator3;
                        IEnumerator enumerator6 = enumerator4;
                        IEnumerator enumerator7 = enumerator5;
                        object obj24 = enumerator7.Current;
                        if (obj24 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!(obj24 is EShopItem))
                        {
                            throw new InvalidCastException();
                        }
                        EShopItem obj25 = (EShopItem)obj24;
                        if (this.shopItems == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num9 = ((int)obj25);
                        if ((bool)(this.shopItems.ContainsKey((global::Assets.Scripts._Data.ShopItems.EShopItem)(((int)obj25)))))
                        {
                            enumerator3 = enumerator6;
                        }
                        else
                        {
                            if (this.shopItems == null)
                            {
                                throw new NullReferenceException();
                            }
                            this.shopItems.Add(((global::Assets.Scripts._Data.ShopItems.EShopItem)((int)(num9))), 0);
                            enumerator3 = enumerator6;
                        }
                    }
                    throw new NullReferenceException();
                }
                catch (System.Exception __ex)
                {
                    (enumerator2 as System.IDisposable)?.Dispose();
                    throw;
                    progressionSaveFile2 = progressionSaveFile1;
                }
                L_180410164:
                IDisposable disposable = enumerator3 as IDisposable;
                disposable?.Dispose();
                progressionSaveFile2 = this;
                if (progressionSaveFile2.claimedAchievements == null)
                {
                    HashSet<string> hashSet11 = new HashSet<string>();
                    progressionSaveFile2.claimedAchievements = hashSet11;
                }
                if (progressionSaveFile2.purchases == null)
                {
                    HashSet<string> hashSet12 = new HashSet<string>();
                    progressionSaveFile2.purchases = hashSet12;
                }
                if (progressionSaveFile2.achievements == null)
                {
                    HashSet<string> hashSet13 = new HashSet<string>();
                    progressionSaveFile2.achievements = hashSet13;
                }
                if (progressionSaveFile2.claimedAchievements == null)
                {
                    HashSet<string> hashSet14 = new HashSet<string>();
                    progressionSaveFile2.claimedAchievements = hashSet14;
                }
                if (progressionSaveFile2.inactivated == null)
                {
                    HashSet<string> hashSet15 = new HashSet<string>();
                    progressionSaveFile2.inactivated = hashSet15;
                }
                if (progressionSaveFile2.characterProgression == null)
                {
                    Dictionary<ECharacter, CharacterProgression> dictionary21 = new Dictionary<ECharacter, CharacterProgression>();
                    progressionSaveFile2.characterProgression = dictionary21;
                }
                if (!(progressionSaveFile2.gold >= 0))
                {
                    progressionSaveFile2.gold = 0;
                }
                Action action1 = GameManager.A_GameOver;
                Action action2 = new Action(progressionSaveFile2.OnGameOver);
                Delegate delegate1 = Delegate.Combine(action1, action2);
                if (delegate1 != null)
                {
                    Action action = delegate1 as Action;
                    if (action == null)
                    {
                        throw new InvalidCastException();
                    }
                    GameManager.A_GameOver = action;
                    Action action3 = delegate1 as Action;
                    if (action3 == null)
                    {
                        throw new InvalidCastException();
                    }
                    return;
                }
                GameManager.A_GameOver = null;
                return;
                L_1804103c1:
                throw new NullReferenceException();
                L_1804103c7:
                throw new NullReferenceException();
                L_1804103cc:
                throw new InvalidCastException();
                L_1804103d4:
                throw new NullReferenceException();
                L_1804103d9:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x410400 VA: 0x180410400
        public void OnDestroy()
        {
            Action action1 = GameManager.A_GameOver;
            Action action2 = new Action(this.OnGameOver);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
        }
        // RVA: 0x40FA80 VA: 0x18040FA80
        public void CompleteAchievement(MyAchievement achievement)
        {
            UnlockableBase unlockable = achievement.__field_unlockable;
            if (unlockable != null)
            {
                if (unlockable is ShopItemData) this.newShopItems.Add(unlockable.GetInternalName());
                else if (unlockable is MapData) this.newMaps.Add(unlockable.GetInternalName());
                else if (unlockable is CharacterData || unlockable is WeaponData || unlockable is TomeData || unlockable is ItemData || unlockable is HatData) this.newUnlockables.Add(unlockable.GetInternalName());
            }
            this.hasNewQuestDone = true;
            this.achievements.Add(achievement.internalName);
        }
        // RVA: 0x410850 VA: 0x180410850
        public bool PurchaseUnlockable(UnlockableBase unlockable)
        {
            if (SaveManager.__field_Instance.progression.silver < unlockable.GetPrice()) return false;
            if (this.purchases.Contains(unlockable.GetInternalName())) return false;
            this.RemoveSilver(unlockable.GetPrice());
            this.purchases.Add(unlockable.GetInternalName());
            ProgressionSaveFile.A_UnlockablePurchased?.Invoke(unlockable);
            return true;
        }
        // RVA: 0x40FEA0 VA: 0x18040FEA0
        public bool HasUnclaimedQuests()
        {
            if (this.claimedAchievements != null)
            {
                if (this.achievements == null)
                {
                    HashSet<string> hashSet11 = this.achievements;
                }
                else
                {
                    int num1 = this.achievements.Count;
                    int num2 = this.claimedAchievements.Count;
                    return num2 != num1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x410740 VA: 0x180410740
        public bool PurchaseShopItem(ShopItemData shopItemData)
        {
            if (!shopItemData.CanBuy()) return false;
            int price = shopItemData.GetPrice();
            this.silver -= price;
            ProgressionSaveFile.A_SilverChanged?.Invoke(-price);
            this.shopItems[shopItemData.eShopItem] = this.shopItems[shopItemData.eShopItem] + 1;
            return true;
        }
        // RVA: 0x410A30 VA: 0x180410A30
        public bool RefundShopItem(ShopItemData shopItemData)
        {
            if (!shopItemData.CanRefund()) return false;
            this.AddSilver(shopItemData.GetRefundPrice());
            this.shopItems[shopItemData.eShopItem] = this.shopItems[shopItemData.eShopItem] - 1;
            return true;
        }
        // RVA: 0x40F8D0 VA: 0x18040F8D0
        public void AddSilver(int change)
        {
            unsafe
            {
                this.silver = this.silver > 2147483647 - change ? 2147483647 : this.silver + change;
                Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
                if (action11 != null)
                {
                    action11.Invoke(change);
                }
                Type type1 = typeof(EMyStat);
                string text1 = (EMyStat.silver).ToString();
                int num3 = this.silver;
                RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                MyStats.SetValueForce(text1, (float)(num3));
                return;
            }
        }
        // RVA: 0x410AF0 VA: 0x180410AF0
        public void RemoveSilver(int change)
        {
            unsafe
            {
                this.silver = this.silver - change;
                Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
                if (action11 != null)
                {
                    action11.Invoke(-change);
                }
                return;
            }
        }
        // RVA: 0x40F9B0 VA: 0x18040F9B0
        public void ClaimAchievement(MyAchievement achievement)
        {
            unsafe
            {
                if (achievement != null)
                {
                    HashSet<string> hashSet11 = this.claimedAchievements;
                    if (hashSet11 != null)
                    {
                        int num1;
                        bool flag1 = hashSet11.Add(achievement.internalName);
                        if (unchecked((int)(achievement.difficulty)) == 0)
                        {
                            var obj4 = achievement.difficulty;
                            num1 = 1;
                        }
                        else
                        {
                            int num2 = unchecked((int)(achievement.difficulty)) - 1;
                            num1 = num2 == 0 ? 2 : num2 - 1 == 0 ? 4 : num2 - 1 != 1 ? 1 : 8;
                        }
                        this.AddSilver(num1);
                        Action<MyAchievement> action11 = ProgressionSaveFile.A_AchievementClaimed;
                        if (action11 != null)
                        {
                            action11.Invoke(achievement);
                        }
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x40FE40 VA: 0x18040FE40
        public bool HasShopItem(EShopItem eShopItem) { return this.shopItems[eShopItem] > 0; }
        // RVA: 0x40FDE0 VA: 0x18040FDE0
        public int GetShopItemLevel(EShopItem eShopItem)
        {
            if (this.shopItems == null)
            {
                throw new NullReferenceException();
            }
            return this.shopItems[eShopItem];
        }
        // RVA: 0x410530 VA: 0x180410530
        public void OnGameOver()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj8;
                if (myPlayer1.inventory == null)
                {
                    obj8 = myPlayer1.inventory;
                }
                else
                {
                    PlayerXp playerXp1 = myPlayer1.inventory.playerXp;
                    if (playerXp1 == null)
                    {
                        obj8 = myPlayer1.inventory;
                    }
                    else
                    {
                        int num1 = playerXp1.xp;
                        CharacterProgression characterProgression1 = this.GetCharacterProgression(MyPlayer.Instance.character);
                        if (characterProgression1 != null)
                        {
                            int num2 = characterProgression1.xp;
                            int num3 = Mathf.RoundToInt((float)(num1) * characterProgression1.xpModifier);
                            characterProgression1.numRuns += 1;
                            characterProgression1.xp = num3 + num2;
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                Type type1 = typeof(ECharacter);
                                ECharacter eCharacter1 = myPlayer2.character;
                                string text1 = (eCharacter1).ToString();
                                if (text1 != null)
                                {
                                    string text2 = text1.ToLower();
                                    string text3 = string.Concat(text2, "Rank");
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 != null)
                                    {
                                        CharacterProgression characterProgression2 = this.GetCharacterProgression(myPlayer3.character);
                                        if (characterProgression2 != null)
                                        {
                                            int num5 = characterProgression2.xp;
                                            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
                                            int num6 = XpUtility.XpToLevel(num5);
                                            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                                            MyStats.SetValueForce(text3, (float)((num6 + 0x1)));
                                            return;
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
        // RVA: 0x40FCF0 VA: 0x18040FCF0
        public CharacterProgression GetCharacterProgression(ECharacter character)
        {
            if (!this.characterProgression.ContainsKey(character)) this.characterProgression.Add(character, new CharacterProgression());
            return this.characterProgression[character];
        }
        // RVA: 0x410B50 VA: 0x180410B50
        public ProgressionSaveFile() : base()
        {
            this.shopItems = new Dictionary<EShopItem, int>();
            this.characterProgression = new Dictionary<ECharacter, CharacterProgression>();
            this.achievements = new HashSet<string>();
            this.claimedAchievements = new HashSet<string>();
            this.purchases = new HashSet<string>();
            this.inactivated = new HashSet<string>();
            this.menuMeta = new MenuMeta();
            this.newUnlockables = new HashSet<string>();
            this.newShopItems = new HashSet<string>();
            this.newMaps = new HashSet<string>();
        }
    }
}
