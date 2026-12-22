// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5140

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.ShopItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ShopWindow : MonoBehaviour
{
    public GameObject shopContainerPrefab; // 0x20
    public Transform contentParent; // 0x28
    public TabGridNavigation navigation; // 0x30
    public Button btnBack; // 0x38
    public ShopFooter shopFooter; // 0x40
    public MyButtonNormal btnBuy; // 0x48
    public MyButtonNormal btnRefund; // 0x50
    public TextMeshProUGUI t_buy; // 0x58
    public TextMeshProUGUI t_refund; // 0x60
    [global::System.NonSerialized] public ShopContainer __field_currentContainer; // 0x68
    [global::System.NonSerialized] public List<ShopContainer> shopContainers; // 0x70
    public static Action<ShopContainer> A_LevelChanged; // static @0x0
    public ShopContainer currentContainer
    {
        // RVA: 0x3771D0 VA: 0x1803771D0
        get
        {
            return this.__field_currentContainer;
        }
        // RVA: 0x3771E0 VA: 0x1803771E0
        set
        {
            this.__field_currentContainer = value;
        }
    }
    // RVA: 0x376060 VA: 0x180376060
    public void Awake()
    {
        Action<ShopContainer> action11 = MyButtonShop.A_Select;
        Action<ShopContainer> action12 = new Action<ShopContainer>(this.OnShopSelect);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<ShopContainer> action13 = delegate1 as Action<ShopContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonShop.A_Select = action13;
            Action<ShopContainer> action14 = delegate1 as Action<ShopContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonShop.A_Select = null;
        }
        Action<ShopContainer> action15 = MyButtonShop.A_Clicked;
        Action<ShopContainer> action16 = new Action<ShopContainer>(this.OnShopClicked);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<ShopContainer> action17 = delegate2 as Action<ShopContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonShop.A_Clicked = action17;
            Action<ShopContainer> action18 = delegate2 as Action<ShopContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonShop.A_Clicked = null;
        }
    }
    // RVA: 0x376510 VA: 0x180376510
    public void OnDestroy()
    {
        Action<ShopContainer> action11 = MyButtonShop.A_Clicked;
        Action<ShopContainer> action12 = new Action<ShopContainer>(this.OnShopClicked);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<ShopContainer> action13 = delegate1 as Action<ShopContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonShop.A_Clicked = action13;
            Action<ShopContainer> action14 = delegate1 as Action<ShopContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonShop.A_Clicked = null;
        }
        Action<ShopContainer> action15 = MyButtonShop.A_Select;
        Action<ShopContainer> action16 = new Action<ShopContainer>(this.OnShopSelect);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<ShopContainer> action17 = delegate2 as Action<ShopContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonShop.A_Select = action17;
            Action<ShopContainer> action18 = delegate2 as Action<ShopContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonShop.A_Select = null;
        }
    }
    // RVA: 0x376D60 VA: 0x180376D60
    public void Start()
    {
        object obj12;
        ShopWindow shopWindow2;
        ShopWindow shopWindow1 = this;
        List<ShopItemData>.Enumerator list11 = default;
        long num1 = 0;
        if (DataManager.Instance != null)
        {
            goto L_1803771cb;
        }
        var obj3 = DataManager.Instance;
        L_1803771b2:
        throw new NullReferenceException();
        L_1803771cb:
        Dictionary<EShopItem, ShopItemData> dictionary21 = DataManager.Instance.__field_shopItems;
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        var enumerable11 = dictionary21.Values;
        List<ShopItemData> list12 = Enumerable.ToList(enumerable11);
        if (list12 == null)
        {
            throw new NullReferenceException();
        }
        list12.Sort();
        List<ShopContainer> list13 = new List<ShopContainer>();
        this.shopContainers = list13;
        GameObject gameObject1 = this.shopContainerPrefab;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        List<ShopContainer> list14 = this.shopContainers;
        ShopContainer shopContainer1 = gameObject1.GetComponent<ShopContainer>();
        if (list14 == null)
        {
            throw new NullReferenceException();
        }
        object obj11 = null;
        global::WebPort.Raw.L(list14)._version += 1;
        if (global::WebPort.Raw.L(list14)._items == null)
        {
            throw new NullReferenceException();
        }
        int num2 = global::WebPort.Raw.L(list14)._size;
        long num3 = unchecked((long)(int)(num2));
        if (!(unchecked((uint)(unchecked((int)(num3)))) < unchecked((uint)(global::WebPort.Raw.L(list14)._items.Length))))
        {
            goto L_1803771cd;
        }
        int num4 = unchecked((int)(unchecked((long)(int)(num2)))) + 0x1;
        global::WebPort.Raw.L(list14)._size = unchecked((int)(num3)) + 0x1;
        if (!(unchecked((uint)(unchecked((int)(num3)))) >= unchecked((uint)(global::WebPort.Raw.L(list14)._items.Length))))
        {
            goto L_1803771cf;
        }
        object[] objectArray1 = global::WebPort.Raw.L(list14)._items;
        L_1803771ca:
        throw new IndexOutOfRangeException();
        L_1803771cf:
        global::WebPort.Raw.L(list14)._items[num3] = shopContainer1;
        L_180376f7c:
        List<ShopItemData> list15 = list12;
        int num5 = 0;
        while (true)
        {
            int num6 = global::WebPort.Raw.L(list15)._size;
            if (num5 >= num6 - 1)
            {
                break;
            }
            GameObject gameObject2 = this.shopContainerPrefab;
            Transform transform1 = this.contentParent;
            List<ShopContainer> list16 = this.shopContainers;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, transform1);
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            ShopContainer shopContainer2 = gameObject3.GetComponent<ShopContainer>();
            if (list16 == null)
            {
                throw new NullReferenceException();
            }
            object obj20 = null;
            global::WebPort.Raw.L(list16)._version += 1;
            if (global::WebPort.Raw.L(list16)._items == null)
            {
                throw new NullReferenceException();
            }
            int num7 = global::WebPort.Raw.L(list16)._size;
            long num8 = unchecked((long)(int)(num7));
            if (unchecked((uint)(unchecked((int)(num8)))) < unchecked((uint)(global::WebPort.Raw.L(list16)._items.Length)))
            {
                int num9 = unchecked((int)(unchecked((long)(int)(num7)))) + 0x1;
                global::WebPort.Raw.L(list16)._size = unchecked((int)(num8)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num8)))) >= unchecked((uint)(global::WebPort.Raw.L(list16)._items.Length)))
                {
                    objectArray1 = global::WebPort.Raw.L(list16)._items;
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list16)._items[num8] = shopContainer2;
                num5 += 1;
            }
            else
            {
                list16.Add(shopContainer2);
                num5 += 1;
            }
        }
        List<ShopItemData>.Enumerator list17 = list15.GetEnumerator();
        list11 = list17;
        ;
        long num10 = 0;
        object obj22 = null;
        int num11 = 0;
        try
        {
            while (true)
            {
                if (!(list11.MoveNext()))
                {
                    break;
                }
                if (this.shopContainers == null)
                {
                    throw new NullReferenceException();
                }
                ShopContainer shopContainer3 = this.shopContainers[num11];
                if (shopContainer3 == null)
                {
                    throw new NullReferenceException();
                }
                shopContainer3.Set(list11.Current);
                num11 += 1;
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
            shopWindow2 = shopWindow1;
        }
        list11.Dispose();
        shopWindow2 = this;
        if (shopWindow2.navigation == null)
        {
            throw new NullReferenceException();
        }
        shopWindow2.navigation.Set(shopWindow2.btnBack);
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager1.progression == null)
        {
            throw new NullReferenceException();
        }
        MenuMeta menuMeta1 = saveManager1.progression.menuMeta;
        if (menuMeta1 == null)
        {
            throw new NullReferenceException();
        }
        menuMeta1.hasVisitedShop = true;
        return;
        throw new NullReferenceException();
        L_1803771cd:
        list14.Add(shopContainer1);
        goto L_180376f7c;
        L_1803771ce:
        L_1803771b8:
        throw new NullReferenceException();
        L_1803771be:
        throw new NullReferenceException();
    }
    // RVA: 0x376270 VA: 0x180376270
    public void Buy()
    {
        unsafe
        {
            object obj7;
            AlwaysUi alwaysUi1;
            string text1;
            object obj11;
            ShopContainer shopContainer1 = this.__field_currentContainer;
            if (shopContainer1 != null)
            {
                goto L_1803764fc;
            }
            L_1803764fb:
            throw new NullReferenceException();
            L_1803764fc:
            ShopItemData shopItemData1 = shopContainer1.__field_data;
            if (shopItemData1 == null)
            {
                throw new NullReferenceException();
            }
            if (shopItemData1.IsMaxLevel())
            {
                if (AlwaysUi.Instance == null)
                {
                    throw new NullReferenceException();
                }
                alwaysUi1 = AlwaysUi.Instance;
                text1 = "SHOP_ITEM_MAX_LEVEL";
            }
            else if (!(shopItemData1.CanBuy()))
            {
                if (AlwaysUi.Instance == null)
                {
                    throw new NullReferenceException();
                }
                alwaysUi1 = AlwaysUi.Instance;
                text1 = "CANT_AFFORD_SILVER";
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.progression == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.progression.PurchaseShopItem(shopItemData1))
                {
                    if (AudioManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    RandomSfx randomSfx1 = AudioManager.Instance.purchaseSfx;
                    if (randomSfx1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    randomSfx1.Play(0f, 1.0f);
                }
                this.RefreshPrices();
                Action<ShopContainer> action11 = ShopWindow.A_LevelChanged;
                if (action11 != null)
                {
                    action11.Invoke(this.__field_currentContainer);
                }
                return;
            }
            UiTextPopup uiTextPopup1 = alwaysUi1.UiTextPopup;
            string text2 = LocalizationUtility.GetLocalizedString("PopupText", text1);
            if (this.btnBuy == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = this.btnBuy.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            if (uiTextPopup1 == null)
            {
                throw new NullReferenceException();
            }
            Color color1 = Color.red;
            float real10 = 1.0f;
            float real4 = vector31.z;
            float real5 = vector31.z;
            float real6 = vector31.y;
            float real7 = vector31.x;
            float real8 = vector31.x;
            float real9 = vector31.y;
            uiTextPopup1.SetText(text2, new Vector3 { x = real7, y = real6, z = real5 }, color1, real10);
            return;
        }
    }
    // RVA: 0x376B10 VA: 0x180376B10
    public void Refund()
    {
        unsafe
        {
            object obj7;
            object obj10;
            ShopContainer shopContainer1 = this.__field_currentContainer;
            if (shopContainer1 != null)
            {
                goto L_180376d5b;
            }
            L_180376d5a:
            throw new NullReferenceException();
            L_180376d5b:
            ShopItemData shopItemData1 = shopContainer1.__field_data;
            if (shopItemData1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(shopItemData1.CanRefund()))
            {
                if (AlwaysUi.Instance == null)
                {
                    throw new NullReferenceException();
                }
                UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
                string text1 = LocalizationUtility.GetLocalizedString("PopupText", "SHOP_CANT_REFUND");
                if (this.btnRefund == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = this.btnRefund.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                if (uiTextPopup1 == null)
                {
                    throw new NullReferenceException();
                }
                Color color1 = Color.red;
                float real10 = 1.0f;
                float real4 = vector31.z;
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
                float real8 = vector31.x;
                float real9 = vector31.y;
                uiTextPopup1.SetText(text1, new Vector3 { x = real7, y = real6, z = real5 }, color1, real10);
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.progression == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.progression.RefundShopItem(shopItemData1))
            {
                if (AudioManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                RandomSfx randomSfx1 = AudioManager.Instance.purchaseSfx;
                if (randomSfx1 == null)
                {
                    throw new NullReferenceException();
                }
                randomSfx1.Play(0f, 1.0f);
            }
            this.RefreshPrices();
            Action<ShopContainer> action11 = ShopWindow.A_LevelChanged;
            if (action11 != null)
            {
                action11.Invoke(this.__field_currentContainer);
            }
            return;
        }
    }
    // RVA: 0x3768F0 VA: 0x1803768F0
    public void RefreshPrices()
    {
        ShopContainer shopContainer1 = this.__field_currentContainer;
        if (shopContainer1 != null)
        {
            ShopItemData shopItemData1 = shopContainer1.__field_data;
            if (shopItemData1 != null)
            {
                int num3;
                TextMeshProUGUI textMeshProUgui5;
                object obj23;
                if (!(shopItemData1.IsMaxLevel()))
                {
                    TextMeshProUGUI textMeshProUgui1;
                    ShopContainer shopContainer2 = this.__field_currentContainer;
                    if (shopContainer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    ShopItemData shopItemData2 = shopContainer2.__field_data;
                    if (shopItemData2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    TextMeshProUGUI textMeshProUgui2 = this.t_buy;
                    int num1 = shopItemData2.GetPrice();
                    object obj9 = (object)(num1);
                    string text1 = string.Format("<sprite name=silver> {0}", obj9);
                    if (textMeshProUgui2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    textMeshProUgui2.text = text1;
                    if (this.btnBuy == null)
                    {
                        throw new NullReferenceException();
                    }
                    num3 = 0;
                    this.btnBuy.SetDisabledOverlayButKeepInteractable(((num3) != 0));
                    ShopContainer shopContainer3 = this.__field_currentContainer;
                    if (shopContainer3 != null)
                    {
                        ShopItemData shopItemData3 = shopContainer3.__field_data;
                        if (shopItemData3 != null)
                        {
                            if (shopItemData3.CanRefund())
                            {
                                TextMeshProUGUI textMeshProUgui3;
                                ShopContainer shopContainer4 = this.__field_currentContainer;
                                if (shopContainer4 == null)
                                {
                                    textMeshProUgui3 = this.t_refund;
                                }
                                else
                                {
                                    ShopItemData shopItemData4 = shopContainer4.__field_data;
                                    if (shopItemData4 == null)
                                    {
                                        textMeshProUgui3 = this.t_refund;
                                    }
                                    else
                                    {
                                        TextMeshProUGUI textMeshProUgui4 = this.t_refund;
                                        int num4 = shopItemData4.GetRefundPrice();
                                        object obj18 = (object)(num4);
                                        string text2 = string.Format("<sprite name=silver> {0}", obj18);
                                        if (textMeshProUgui4 != null)
                                        {
                                            textMeshProUgui4.text = text2;
                                            if (this.btnRefund == null)
                                            {
                                                var obj20 = this.btnRefund;
                                            }
                                            else
                                            {
                                                this.btnRefund.SetDisabledOverlayButKeepInteractable(false);
                                                return;
                                            }
                                        }
                                    }
                                }
                                throw new NullReferenceException();
                            }
                            if (this.t_refund == null)
                            {
                                textMeshProUgui5 = this.t_refund;
                            }
                            else
                            {
                                TextMeshProUGUI textMeshProUgui6 = this.t_refund;
                                this.t_refund.text = "";
                                if (this.btnRefund == null)
                                {
                                    obj23 = this.btnRefund;
                                }
                                else
                                {
                                    this.btnRefund.SetDisabledOverlayButKeepInteractable(true);
                                    return;
                                }
                            }
                        }
                    }
                }
                else if (this.t_buy == null)
                {
                    textMeshProUgui5 = this.t_buy;
                }
                else
                {
                    TextMeshProUGUI textMeshProUgui7 = this.t_buy;
                    this.t_buy.text = "";
                    if (this.btnBuy == null)
                    {
                        obj23 = this.btnBuy;
                    }
                    else
                    {
                        num3 = 1;
                        this.btnBuy.SetDisabledOverlayButKeepInteractable(((num3) != 0));
                        ShopContainer shopContainer5 = this.__field_currentContainer;
                        if (shopContainer5 != null)
                        {
                            ShopItemData shopItemData5 = shopContainer5.__field_data;
                            if (shopItemData5 != null)
                            {
                                if (shopItemData5.CanRefund())
                                {
                                    TextMeshProUGUI textMeshProUgui8;
                                    ShopContainer shopContainer6 = this.__field_currentContainer;
                                    if (shopContainer6 == null)
                                    {
                                        textMeshProUgui8 = this.t_refund;
                                    }
                                    else
                                    {
                                        ShopItemData shopItemData6 = shopContainer6.__field_data;
                                        if (shopItemData6 == null)
                                        {
                                            textMeshProUgui8 = this.t_refund;
                                        }
                                        else
                                        {
                                            var obj30 = this.t_refund;
                                            int num5 = shopItemData6.GetRefundPrice();
                                            object obj31 = (object)(num5);
                                            string text3 = string.Format("<sprite name=silver> {0}", obj31);
                                            if (obj30 != null)
                                            {
                                                obj30.text = text3;
                                                if (this.btnRefund == null)
                                                {
                                                    var obj33 = this.btnRefund;
                                                }
                                                else
                                                {
                                                    this.btnRefund.SetDisabledOverlayButKeepInteractable(false);
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                    throw new NullReferenceException();
                                }
                                if (this.t_refund == null)
                                {
                                    textMeshProUgui5 = this.t_refund;
                                }
                                else
                                {
                                    TextMeshProUGUI textMeshProUgui9 = this.t_refund;
                                    this.t_refund.text = "";
                                    if (this.btnRefund == null)
                                    {
                                        obj23 = this.btnRefund;
                                    }
                                    else
                                    {
                                        this.btnRefund.SetDisabledOverlayButKeepInteractable(true);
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
    // RVA: 0x376720 VA: 0x180376720
    public void OnShopClicked(ShopContainer shopContainerClicked)
    {
        MyButtonNormal myButtonNormal1;
        string num1 = default;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (shopContainerClicked == null)
        {
            return;
        }
        if (shopContainerClicked != null)
        {
            goto L_18037685e;
        }
        L_18037685d:
        throw new NullReferenceException();
        L_18037685e:
        ShopItemData shopItemData1 = shopContainerClicked.__field_data;
        if (shopItemData1 == null)
        {
            return;
        }
        ShopItemData shopItemData2 = shopContainerClicked.__field_data;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (!(MyAchievements.IsUnlocked(shopItemData2, out num1)))
        {
            return;
        }
        ShopItemData shopItemData3 = shopContainerClicked.__field_data;
        if (shopItemData3 == null)
        {
            throw new NullReferenceException();
        }
        if (!(shopItemData3.IsMaxLevel()))
        {
            myButtonNormal1 = this.btnBuy;
        }
        else
        {
            ShopItemData shopItemData4 = shopContainerClicked.__field_data;
            if (shopItemData4 == null)
            {
                throw new NullReferenceException();
            }
            if (!(shopItemData4.CanRefund()))
            {
                return;
            }
            myButtonNormal1 = this.btnRefund;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.ForceHoverButton(myButtonNormal1);
    }
    // RVA: 0x376870 VA: 0x180376870
    public void OnShopSelect(ShopContainer shopContainerClicked)
    {
        object obj3;
        if (this.shopFooter == null)
        {
            obj3 = this.shopFooter;
        }
        else
        {
            this.shopFooter.Set(shopContainerClicked);
            this.__field_currentContainer = shopContainerClicked;
            this.RefreshPrices();
            if (this.btnRefund == null)
            {
                obj3 = this.btnRefund;
            }
            else
            {
                GameObject gameObject1 = this.btnRefund.gameObject;
                if (shopContainerClicked != null)
                {
                    ShopItemData shopItemData1 = shopContainerClicked.__field_data;
                    if (shopItemData1 != null)
                    {
                        if (gameObject1 != null)
                        {
                            bool flag1 = shopItemData1.canRefund;
                            gameObject1.SetActive(flag1); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShopWindow() : base()
    {
        {} return;
    }
}
