// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5139

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ShopFooter : MonoBehaviour
{
    public TextMeshProUGUI t_title; // 0x20
    public TextMeshProUGUI t_description; // 0x28
    public ShopContainer shopContainer; // 0x30
    public RequirementsContainer requirementsContainer; // 0x38
    public GameObject buy; // 0x40
    public GameObject refund; // 0x48
    // RVA: 0x375E30 VA: 0x180375E30
    public void Set(ShopContainer shopContainerClicked)
    {
        string num1 = default;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (shopContainerClicked == null)
        {
            return;
        }
        if (shopContainerClicked != null)
        {
            object obj9;
            ShopItemData shopItemData1 = shopContainerClicked.__field_data;
            if (shopItemData1 == null)
            {
                return;
            }
            ShopItemData shopItemData2 = shopContainerClicked.__field_data;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag3 = MyAchievements.IsUnlocked(shopItemData2, out num1);
            if (this.t_description == null)
            {
                obj9 = this.t_description;
            }
            else
            {
                GameObject gameObject1 = this.t_description.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(flag3);
                    RequirementsContainer requirementsContainer1 = this.requirementsContainer;
                    if (requirementsContainer1 != null)
                    {
                        GameObject gameObject2 = requirementsContainer1.gameObject;
                        if (gameObject2 != null)
                        {
                            gameObject2.SetActive(!(flag3));
                            if (this.buy == null)
                            {
                                obj9 = this.buy;
                            }
                            else
                            {
                                this.buy.SetActive(flag3);
                                if (this.refund == null)
                                {
                                    obj9 = this.refund;
                                }
                                else
                                {
                                    this.refund.SetActive(flag3);
                                    ShopItemData shopItemData3 = shopContainerClicked.__field_data;
                                    if (shopItemData3 != null)
                                    {
                                        TextMeshProUGUI textMeshProUgui1 = this.t_title;
                                        string text1 = shopItemData3.GetName();
                                        if (textMeshProUgui1 != null)
                                        {
                                            textMeshProUgui1.text = text1;
                                            if (this.shopContainer == null)
                                            {
                                                obj9 = this.shopContainer;
                                            }
                                            else
                                            {
                                                ShopItemData shopItemData4 = shopContainerClicked.__field_data;
                                                this.shopContainer.Set(shopContainerClicked.__field_data);
                                                if (!(flag3))
                                                {
                                                    RequirementsContainer requirementsContainer2 = this.requirementsContainer;
                                                    if (requirementsContainer2 != null)
                                                    {
                                                        requirementsContainer2.Set(shopItemData4);
                                                        return;
                                                    }
                                                }
                                                else if (shopItemData4 == null)
                                                {
                                                }
                                                else
                                                {
                                                    TextMeshProUGUI textMeshProUgui2 = this.t_description;
                                                    string text2 = shopItemData4.GetDescription();
                                                    if (textMeshProUgui2 != null)
                                                    {
                                                        textMeshProUgui2.text = text2;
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
        }
        throw new NullReferenceException();
    }
    // RVA: 0x375D70 VA: 0x180375D70
    public void SetLocked(ShopItemData shopItem)
    {
        if (this.shopContainer == null)
        {
            var obj3 = this.shopContainer;
        }
        else
        {
            this.shopContainer.Set(shopItem);
            RequirementsContainer requirementsContainer1 = this.requirementsContainer;
            if (requirementsContainer1 != null)
            {
                requirementsContainer1.Set(shopItem); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x375DC0 VA: 0x180375DC0
    public void SetUnlocked(ShopItemData shopItem)
    {
        if (this.shopContainer == null)
        {
            ShopContainer shopContainer1 = this.shopContainer;
        }
        else
        {
            this.shopContainer.Set(shopItem);
            if (shopItem != null)
            {
                TextMeshProUGUI textMeshProUgui1 = this.t_description;
                string text1 = shopItem.GetDescription();
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShopFooter() : base()
    {
        {} return;
    }
}
