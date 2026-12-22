using System.Text.RegularExpressions;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5342

using Rewired;
using Rewired.Glyphs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Glyphs.UnityUI
{
[RequireComponent(typeof(TextMeshProUGUI))] 
    public partial class UnityUITextMeshProGlyphHelper : MonoBehaviour
    {
        public string _text; // 0x20
        public ControllerElementGlyphSelectorOptionsSOBase _options; // 0x28
        public UnityUITextMeshProGlyphHelper.TMProSpriteOptions _spriteOptions; // 0x30
        public Material _baseSpriteMaterial; // 0x50
        public bool _overrideSpriteMaterialProperties; // 0x58
        public UnityUITextMeshProGlyphHelper.SpriteMaterialProperties _spriteMaterialProperties; // 0x5c
        [global::System.NonSerialized] public TextMeshProUGUI _tmProText; // 0x70
        [global::System.NonSerialized] public string _textPrev; // 0x78
        [global::System.NonSerialized] public StringBuilder _processTagSb; // 0x80
        [global::System.NonSerialized] public StringBuilder _tempSb; // 0x88
        [global::System.NonSerialized] public StringBuilder _tempSb2; // 0x90
        [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.Asset _primaryAsset; // 0x98
        [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.Asset> _assignedAssets; // 0xa0
        [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.Asset> _assetsPool; // 0xa8
        [global::System.NonSerialized] public List<ActionElementMap> _tempAems; // 0xb0
        [global::System.NonSerialized] public List<Sprite> _tempGlyphs; // 0xb8
        [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.Asset> _dirtyAssets; // 0xc0
        [global::System.NonSerialized] public List<string> _tempKeys; // 0xc8
        [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.GlyphOrText> _glyphsOrTextTemp; // 0xd0
        [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.Asset> _currentlyUsedAssets; // 0xd8
        [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.Tag> _currentTags; // 0xe0
        [global::System.NonSerialized] public Dictionary<string, string> _tempStringDictionary; // 0xe8
        [global::System.NonSerialized] public bool _initialized; // 0xf0
        [global::System.NonSerialized] public bool _rebuildRequired; // 0xf1
        [global::System.NonSerialized] public Texture2D _stubTexture; // 0xf8
        [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> __controllerElementTagPool; // 0x100
        [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> __actionTagPool; // 0x108
        [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> __playerTagPool; // 0x110
        [global::System.NonSerialized] public Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> __tagHandlers; // 0x118
        public static string[] __s_displayTypeNames; // static @0x0
        public static UnityUITextMeshProGlyphHelper.DisplayType[] __s_displayTypeValues; // static @0x8
        public static string[] __s_axisRangeNames; // static @0x10
        public static AxisRange[] __s_axisRangeValues; // static @0x18
        public UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> controllerElementTagPool
        {
            // RVA: 0x3D28D0 VA: 0x1803D28D0
            get
            {
                if (this.__controllerElementTagPool == null)
                {
                    UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> pool11 = new UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag>();
                    this.__controllerElementTagPool = pool11;
                    return pool11;
                }
                return this.__controllerElementTagPool;
            }
        }
        public UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> actionTagPool
        {
            // RVA: 0x3D2840 VA: 0x1803D2840
            get
            {
                if (this.__actionTagPool == null)
                {
                    UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> pool11 = new UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag>();
                    this.__actionTagPool = pool11;
                    return pool11;
                }
                return this.__actionTagPool;
            }
        }
        public UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> playerTagPool
        {
            // RVA: 0x3D2970 VA: 0x1803D2970
            get
            {
                if (this.__playerTagPool == null)
                {
                    UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> pool11 = new UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag>();
                    this.__playerTagPool = pool11;
                    return pool11;
                }
                return this.__playerTagPool;
            }
        }
        public Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> tagHandlers
        {
            // RVA: 0x3D2E80 VA: 0x1803D2E80
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.get_tagHandlers"); return default; }
        }
        public virtual string text
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this._text;
            }
            // RVA: 0x3D37E0 VA: 0x1803D37E0
            set
            {
                this._text = value;
                this._rebuildRequired = true;
            }
        }
        public virtual ControllerElementGlyphSelectorOptionsSOBase options
        {
            // RVA: 0x375D50 VA: 0x180375D50
            get
            {
                return this._options;
            }
            // RVA: 0x3D32A0 VA: 0x1803D32A0
            set
            {
                this._options = value;
                this._rebuildRequired = true;
            }
        }
        public virtual UnityUITextMeshProGlyphHelper.TMProSpriteOptions spriteOptions
        {
            // RVA: 0x3D2E60 VA: 0x1803D2E60
            get
            {
                UnityUITextMeshProGlyphHelper.TMProSpriteOptions __ret = default;
                float real1 = this._spriteOptions._scale;
                float real2 = this._spriteOptions._offsetSizeMultiplier.x;
                float real3 = this._spriteOptions._extraOffset.x;
                float real4 = this._spriteOptions._offsetSizeMultiplier.y;
                float real5 = this._spriteOptions._extraOffset.y;
                __ret._scale = real1;
                __ret._offsetSizeMultiplier.x = real2;
                __ret._offsetSizeMultiplier.y = real4;
                __ret._extraOffset.x = real3;
                float real6 = this._spriteOptions._xAdvanceWidthMultiplier;
                float real7 = this._spriteOptions._extraXAdvance;
                __ret._extraOffset.x = real3;
                __ret._extraOffset.y = real5;
                __ret._xAdvanceWidthMultiplier = real6;
                __ret._extraXAdvance = real7;
                return __ret;
            }
            // RVA: 0x3D34D0 VA: 0x1803D34D0
            set
            {
                unsafe
                {
                    float real1 = value._scale;
                    float real2 = value._offsetSizeMultiplier.x;
                    float real3 = value._extraOffset.x;
                    float real4 = value._offsetSizeMultiplier.y;
                    float real5 = value._extraOffset.y;
                    this._spriteOptions._scale = real1;
                    this._spriteOptions._offsetSizeMultiplier.x = real2;
                    this._spriteOptions._offsetSizeMultiplier.y = real4;
                    this._spriteOptions._extraOffset.x = real3;
                    float real6 = value._xAdvanceWidthMultiplier;
                    float real7 = value._extraXAdvance;
                    this._spriteOptions._extraOffset.x = real3;
                    this._spriteOptions._extraOffset.y = real5;
                    this._spriteOptions._xAdvanceWidthMultiplier = real6;
                    this._spriteOptions._extraXAdvance = real7;
                    if (this._assignedAssets != null)
                    {
                        goto L_1803d37d4;
                    }
                    var obj15 = this._assignedAssets;
                    var obj16 = ((byte*)__addr(value) + 0x0)[0];
                    var obj17 = ((byte*)__addr(value) + 0xc)[0];
                    L_1803d37d3:
                    throw new NullReferenceException();
                    L_1803d37d4:
                    int num1 = global::WebPort.Raw.L(this._assignedAssets)._size;
                    if (num1 <= 0)
                    {
                        List<UnityUITextMeshProGlyphHelper.Asset> list11 = this._assignedAssets;
                        var obj19 = ((byte*)__addr(value) + 0x0)[0];
                        var obj20 = ((byte*)__addr(value) + 0xc)[0];
                        return;
                    }
                    int num2 = 0;
                    List<UnityUITextMeshProGlyphHelper.Asset> list12 = this._assignedAssets;
                    var obj22 = ((byte*)__addr(value) + 0x0)[0];
                    var obj23 = ((byte*)__addr(value) + 0xc)[0];
                    while (true)
                    {
                        object obj24;
                        UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset1;
                        if (this._assignedAssets == null)
                        {
                            obj24 = this._assignedAssets;
                            break;
                        }
                        UnityUITextMeshProGlyphHelper.Asset asset1 = this._assignedAssets[num2];
                        if (asset1 == null)
                        {
                            break;
                        }
                        if (asset1._spriteAsset == null)
                        {
                            tmProSpriteAsset1 = asset1._spriteAsset;
                            break;
                        }
                        int num3 = asset1._spriteAsset.spriteCount;
                        if (!(num3 <= 0))
                        {
                            goto L_1803d37d6;
                        }
                        int num4 = num2;
                        L_1803d3734:
                        if (this._assignedAssets == null)
                        {
                            obj24 = this._assignedAssets;
                            break;
                        }
                        UnityUITextMeshProGlyphHelper.Asset asset2 = this._assignedAssets[num4];
                        if (asset2 == null)
                        {
                            break;
                        }
                        if (asset2._spriteAsset == null)
                        {
                            tmProSpriteAsset1 = asset2._spriteAsset;
                            break;
                        }
                        TMP_SpriteAsset tmpSpriteAsset1 = asset2._spriteAsset.GetSpriteAsset();
                        RuntimeHelpers.RunClassConstructor(typeof(TMPro_EventManager).TypeHandle);
                        TMPro_EventManager.ON_SPRITE_ASSET_PROPERTY_CHANGED(true, tmpSpriteAsset1);
                        if (!(num4 + 1 < num1))
                        {
                            return;
                        }
                        num2 = num4 + 1;
                        goto L_1803d37d7;
                        L_1803d37d6:
                        int num5 = num2;
                        int num6 = num3;
                        int num7 = 0;
                        while (true)
                        {
                            if (this._assignedAssets == null)
                            {
                                obj24 = this._assignedAssets;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.Asset asset3 = this._assignedAssets[num5];
                            if (asset3 == null)
                            {
                                break;
                            }
                            if (asset3._spriteAsset == null)
                            {
                                tmProSpriteAsset1 = asset3._spriteAsset;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.ITMProSprite tmProSprite1 = asset3._spriteAsset.GetSprite(num7);
                            if (tmProSprite1 != null)
                            {
                                Sprite sprite1 = tmProSprite1.sprite;
                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                if (!(sprite1 == null))
                                {
                                    Sprite sprite2 = tmProSprite1.sprite;
                                    if (sprite2 == null)
                                    {
                                        break;
                                    }
                                    Rect rect1 = sprite2.rect;
                                    float real8 = rect1.height;
                                    float real9 = rect1.width;
                                    float real10 = rect1.xMin;
                                    float real11 = rect1.yMin;
                                    object obj34 = sub_180003b00(7, typeof(UnityUITextMeshProGlyphHelper.ITMProSprite), tmProSprite1);
                                    float real12 = real8 * this._spriteOptions._offsetSizeMultiplier.y + this._spriteOptions._extraOffset.y;
                                    object obj35 = sub_180003b00(9, typeof(UnityUITextMeshProGlyphHelper.ITMProSprite), tmProSprite1);
                                    float real13 = real9 * this._spriteOptions._xAdvanceWidthMultiplier + this._spriteOptions._extraXAdvance;
                                    object obj36 = sub_180003b00(11, typeof(UnityUITextMeshProGlyphHelper.ITMProSprite), tmProSprite1);
                                    object obj37 = sub_180003b00(17, typeof(UnityUITextMeshProGlyphHelper.ITMProSprite), tmProSprite1);
                                }
                            }
                            if (!(num7 + 1 < num6))
                            {
                                num4 = num5;
                                goto L_1803d3734;
                            }
                            num7 += 1;
                        }
                        throw new NullReferenceException();
                        L_1803d37d7: ;
                    }
                    throw new NullReferenceException();
                }
            }
        }
        public virtual Material baseSpriteMaterial
        {
            // RVA: 0x390370 VA: 0x180390370
            get
            {
                return this._baseSpriteMaterial;
            }
            // RVA: 0x3D3170 VA: 0x1803D3170
            set
            {
                Material material2;
                UnityUITextMeshProGlyphHelper.__c__DisplayClass48_0 obj5 = new UnityUITextMeshProGlyphHelper.__c__DisplayClass48_0();
                if (obj5 != null)
                {
                    goto L_1803d3296;
                }
                L_1803d3295:
                throw new NullReferenceException();
                L_1803d3296:
                obj5.__4__this = this;
                this._baseSpriteMaterial = value;
                Material material1 = this._baseSpriteMaterial;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(material1 != null))
                {
                    if (this._primaryAsset == null)
                    {
                        throw new NullReferenceException();
                    }
                    var obj8 = this._primaryAsset;
                    material2 = obj8._material;
                }
                else
                {
                    material2 = this._baseSpriteMaterial;
                }
                obj5.sourceMaterial = material2;
                Action<UnityUITextMeshProGlyphHelper.Asset> action11 = new Action<UnityUITextMeshProGlyphHelper.Asset>(obj5._set_baseSpriteMaterial_b__0);
                this.ForEachAsset(action11); return;
            }
        }
        public virtual bool overrideSpriteMaterialProperties
        {
            // RVA: 0x3D2960 VA: 0x1803D2960
            get
            {
                return this._overrideSpriteMaterialProperties;
            }
            // RVA: 0x3D32D0 VA: 0x1803D32D0
            set
            {
                bool flag1 = value;
                this._overrideSpriteMaterialProperties = value;
                if (flag1)
                {
                    Action<UnityUITextMeshProGlyphHelper.Asset> action11 = new Action<UnityUITextMeshProGlyphHelper.Asset>(this._set_overrideSpriteMaterialProperties_b__51_0);
                    this.ForEachAsset(action11); return;
                }
                else
                {
                    UnityUITextMeshProGlyphHelper.__c__DisplayClass51_0 obj6 = new UnityUITextMeshProGlyphHelper.__c__DisplayClass51_0();
                    Material material1 = this._baseSpriteMaterial;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (material1 != null)
                    {
                        goto L_1803d339a;
                    }
                    if (this._primaryAsset != null)
                    {
                        goto L_1803d339c;
                    }
                    UnityUITextMeshProGlyphHelper.Asset asset1 = this._primaryAsset;
                    throw new NullReferenceException();
                    L_1803d339c:
                    var obj9 = this._primaryAsset;
                    Material material2 = obj9._material;
                    L_1803d3399:
                    if (obj6 != null)
                    {
                        obj6.sourceMaterial = material2;
                        Action<UnityUITextMeshProGlyphHelper.Asset> action12 = new Action<UnityUITextMeshProGlyphHelper.Asset>(obj6._set_overrideSpriteMaterialProperties_b__1);
                        this.ForEachAsset(action12); return;
                    }
                    L_1803d339d:
                    throw new NullReferenceException();
                    L_1803d339a:
                    material2 = this._baseSpriteMaterial;
                    goto L_1803d3399;
                }
            }
        }
        public virtual UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties
        {
            // RVA: 0x3D2E50 VA: 0x1803D2E50
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.get_spriteMaterialProperties"); return default; }
            // RVA: 0x3D3440 VA: 0x1803D3440
            set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.set_spriteMaterialProperties"); }
        }
        public static int shaderPropertyId_color
        {
            // RVA: 0x3D2E10 VA: 0x1803D2E10
            get
            {
                return Shader.PropertyToID("_Color"); /* tail */
            }
        }
        public static string[] s_displayTypeNames
        {
            // RVA: 0x3D2C10 VA: 0x1803D2C10
            get
            {
                if (UnityUITextMeshProGlyphHelper.__s_displayTypeNames == null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                    Type type1 = Type.GetTypeFromHandle(typeof(UnityUITextMeshProGlyphHelper.DisplayType).TypeHandle);
                    RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                    string[] textArray1 = Enum.GetNames(type1);
                    UnityUITextMeshProGlyphHelper.__s_displayTypeNames = textArray1;
                    return textArray1;
                }
                return UnityUITextMeshProGlyphHelper.__s_displayTypeNames;
            }
        }
        public static UnityUITextMeshProGlyphHelper.DisplayType[] s_displayTypeValues
        {
            // RVA: 0x3D2CE0 VA: 0x1803D2CE0
            get
            {
                if (UnityUITextMeshProGlyphHelper.__s_displayTypeValues == null)
                {
                    UnityUITextMeshProGlyphHelper.DisplayType[] displayTypeArray2;
                    RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                    Type type1 = Type.GetTypeFromHandle(typeof(UnityUITextMeshProGlyphHelper.DisplayType).TypeHandle);
                    RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                    Array array1 = Enum.GetValues(type1);
                    if (array1 != null)
                    {
                        UnityUITextMeshProGlyphHelper.DisplayType[] displayTypeArray1 = array1 as UnityUITextMeshProGlyphHelper.DisplayType[];
                        if (displayTypeArray1 == null)
                        {
                            throw new InvalidCastException();
                        }
                        displayTypeArray2 = displayTypeArray1;
                    }
                    else
                    {
                        displayTypeArray2 = null;
                    }
                    UnityUITextMeshProGlyphHelper.__s_displayTypeValues = displayTypeArray2;
                    return displayTypeArray2;
                }
                return UnityUITextMeshProGlyphHelper.__s_displayTypeValues;
            }
        }
        public static string[] s_axisRangeNames
        {
            // RVA: 0x3D2A00 VA: 0x1803D2A00
            get
            {
                if (UnityUITextMeshProGlyphHelper.__s_axisRangeNames == null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                    Type type1 = Type.GetTypeFromHandle(typeof(AxisRange).TypeHandle);
                    RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                    string[] textArray1 = Enum.GetNames(type1);
                    UnityUITextMeshProGlyphHelper.__s_axisRangeNames = textArray1;
                    return textArray1;
                }
                return UnityUITextMeshProGlyphHelper.__s_axisRangeNames;
            }
        }
        public static AxisRange[] s_axisRangeValues
        {
            // RVA: 0x3D2AE0 VA: 0x1803D2AE0
            get
            {
                if (UnityUITextMeshProGlyphHelper.__s_axisRangeValues == null)
                {
                    AxisRange[] axisRangeArray2;
                    RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                    Type type1 = Type.GetTypeFromHandle(typeof(AxisRange).TypeHandle);
                    RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                    Array array1 = Enum.GetValues(type1);
                    if (array1 != null)
                    {
                        AxisRange[] axisRangeArray1 = array1 as AxisRange[];
                        if (axisRangeArray1 == null)
                        {
                            throw new InvalidCastException();
                        }
                        axisRangeArray2 = axisRangeArray1;
                    }
                    else
                    {
                        axisRangeArray2 = null;
                    }
                    UnityUITextMeshProGlyphHelper.__s_axisRangeValues = axisRangeArray2;
                    return axisRangeArray2;
                }
                return UnityUITextMeshProGlyphHelper.__s_axisRangeValues;
            }
        }
        // RVA: 0x3CF460 VA: 0x1803CF460 Slot: 16
        public virtual void OnEnable() { this.Initialize(); }
        // RVA: 0x3D0A90 VA: 0x1803D0A90 Slot: 17
        public virtual void Start()
        {
            this.MainUpdate(); return;
        }
        // RVA: 0x3D2340 VA: 0x1803D2340 Slot: 18
        public virtual void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            this.MainUpdate(); return;
        }
        // RVA: 0x3CF0B0 VA: 0x1803CF0B0 Slot: 19
        public virtual void OnDestroy() { }
        // RVA: 0x3CE060 VA: 0x1803CE060 Slot: 20
        public virtual void ForceUpdate()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            this._rebuildRequired = true;
            this.Update();
        }
        // RVA: 0x3CE110 VA: 0x1803CE110 Slot: 21
        public virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
        {
            if (this._options != null && this._options.options != null) return this._options.options;
            if (webDefaults == null) webDefaults = new ControllerElementGlyphSelectorOptions();
            return webDefaults;
        }
        // RVA: 0x3CE850 VA: 0x1803CE850
        public bool Initialize()
        {
            if (this._initialized) return true;
            this._tmProText = this.GetComponent<TextMeshProUGUI>();
            this._initialized = true;
            this._rebuildRequired = true;
            return true;
        }
        // RVA: 0x3CEC20 VA: 0x1803CEC20
        public void MainUpdate()
        {
            if (this._tmProText == null) return;
            // bindings and the active device change rarely: look them up a few times a second
            if (!this._rebuildRequired && this._text == this._textPrev && Time.frameCount % 15 != 0) return;
            this._textPrev = this._text;
            this._rebuildRequired = false;
            string result = TagRx.Replace(this._text ?? "", new MatchEvaluator(this.ReplaceTag));
            if (this._tmProText.text != result) this._tmProText.text = result;
        }
        // RVA: 0x3CFA90 VA: 0x1803CFA90
        public bool ParseText(string text, out string newText)
{ newText = default; global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.ParseText(string,string)"); return default; }
        // RVA: 0x3CFC70 VA: 0x1803CFC70
        public bool ProcessNextTag(ref string text, StringBuilder sb)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.ProcessNextTag(string,StringBuilder)"); return default; }
        // RVA: 0x3D02C0 VA: 0x1803D02C0
        public bool ProcessTag_ControllerElement(string text, int startIndex, int count, out string replacement)
{ replacement = default; global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.ProcessTag_ControllerElement(string,int,int,string)"); return default; }
        // RVA: 0x3D0060 VA: 0x1803D0060
        public bool ProcessTag_Action(string text, int startIndex, int count, out string replacement)
{ replacement = default; global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.ProcessTag_Action(string,int,int,string)"); return default; }
        // RVA: 0x3D0520 VA: 0x1803D0520
        public bool ProcessTag_Player(string text, int startIndex, int count, out string replacement)
{ replacement = default; global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.ProcessTag_Player(string,int,int,string)"); return default; }
        // RVA: 0x3D11E0 VA: 0x1803D11E0
        public bool TryCreateTMProString(List<UnityUITextMeshProGlyphHelper.GlyphOrText> glyphs, out string result)
        {
            if (this._tempSb == null)
            {
                StringBuilder stringBuilder1 = this._tempSb;
            }
            else
            {
                StringBuilder stringBuilder2 = this._tempSb;
                this._tempSb.Length = 0;
                if (glyphs != null)
                {
                    int num1 = global::WebPort.Raw.L(glyphs)._size;
                    if (!(num1 <= 0))
                    {
                        int num2 = 0;
                        while (true)
                        {
                            string text5;
                            Sprite sprite3;
                            string text6;
                            StringBuilder stringBuilder3;
                            UnityUITextMeshProGlyphHelper.GlyphOrText glyphOrText1 = glyphs[num2];
                            string text1 = glyphOrText1.glyphKey;
                            Sprite sprite1 = glyphOrText1.sprite;
                            string text2 = glyphOrText1.name;
                            UnityUITextMeshProGlyphHelper.GlyphOrText glyphOrText2 = glyphs[num2];
                            string text3 = glyphOrText2.name;
                            Sprite sprite2 = glyphOrText2.sprite;
                            string text4 = glyphOrText2.glyphKey;
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            if (!(sprite2 != null))
                            {
                                glyphOrText1 = glyphs[num2];
                                text5 = glyphOrText1.glyphKey;
                                sprite3 = glyphOrText1.sprite;
                                text6 = glyphOrText1.name;
                                stringBuilder3 = stringBuilder2.Append(glyphOrText1.name);
                            }
                            else if (string.IsNullOrEmpty(text1))
                            {
                                glyphOrText1 = glyphs[num2];
                                text5 = glyphOrText1.glyphKey;
                                sprite3 = glyphOrText1.sprite;
                                text6 = glyphOrText1.name;
                                stringBuilder3 = stringBuilder2.Append(glyphOrText1.name);
                            }
                            else
                            {
                                glyphOrText2 = glyphs[num2];
                                string text7 = glyphOrText2.glyphKey;
                                Sprite sprite4 = glyphOrText2.sprite;
                                string text8 = glyphOrText2.name;
                                if (!(this.TryAssignSprite(glyphOrText2.sprite, text1)))
                                {
                                    glyphOrText1 = glyphs[num2];
                                    text5 = glyphOrText1.glyphKey;
                                    sprite3 = glyphOrText1.sprite;
                                    text6 = glyphOrText1.name;
                                    stringBuilder3 = stringBuilder2.Append(glyphOrText1.name);
                                }
                                else
                                {
                                    UnityUITextMeshProGlyphHelper.WriteSpriteKey(stringBuilder2, text1);
                                }
                            }
                            if (!(num2 >= (num1 - 0x1)))
                            {
                                StringBuilder stringBuilder4 = stringBuilder2.Append(" ");
                            }
                            if (!(num2 + 1 < num1))
                            {
                                break;
                            }
                            num2 += 1;
                        }
                    }
                    string text9 = stringBuilder2.ToString();
                    result = text9;
                    bool flag4 = string.IsNullOrEmpty(result);
                    return !(flag4);
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3D14B0 VA: 0x1803D14B0
        public bool TryGetControllerElementGlyphsOrText(UnityUITextMeshProGlyphHelper.ControllerElementTag tag, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TryGetControllerElementGlyphsOrText(UnityUITextMeshProGlyphHelper.ControllerElementTag,List<UnityUITextMeshProGlyphHelper.GlyphOrText>)"); return default; }
        // RVA: 0x3D13E0 VA: 0x1803D13E0
        public bool TryGetActionDisplayName(UnityUITextMeshProGlyphHelper.ActionTag tag, out string result)
        {
            if (tag != null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = tag.actionId;
                InputAction inputAction1 = mappingHelper1.GetAction(num1);
                if (inputAction1 != null)
                {
                    string text1 = inputAction1.GetDisplayName(tag.actionRange);
                    result = text1;
                    string text2 = result;
                    tag._displayName = text2;
                    return true;
                }
            }
            result = null;
            return false;
        }
        // RVA: 0x3D2040 VA: 0x1803D2040
        public bool TryGetPlayerDisplayName(UnityUITextMeshProGlyphHelper.PlayerTag tag, out string result)
        {
            if (tag != null)
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = tag.playerId;
                Player player1 = playerHelper1.GetPlayer(num1);
                if (player1 != null)
                {
                    string text1 = player1.descriptiveName;
                    result = text1;
                    string text2 = result;
                    tag._displayName = text2;
                    return true;
                }
            }
            result = null;
            return false;
        }
        // RVA: 0x3D0AA0 VA: 0x1803D0AA0
        public bool TryAssignSprite(Sprite sprite, string key)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TryAssignSprite(Sprite,string)"); return default; }
        // RVA: 0x3D09F0 VA: 0x1803D09F0
        public void RequireRebuild()
        {
            this._rebuildRequired = true;
        }
        // RVA: 0x3CDE50 VA: 0x1803CDE50
        public void CreatePrimaryAsset()
        {
            if (this._primaryAsset != null)
            {
                return;
            }
            UnityUITextMeshProGlyphHelper.Asset asset1 = new UnityUITextMeshProGlyphHelper.Asset((Material)null);
            this._primaryAsset = asset1;
            if (this._primaryAsset == null)
            {
                var obj4 = this._primaryAsset;
            }
            else
            {
                UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset1 = this._primaryAsset._spriteAsset;
                if (tmProSpriteAsset1 != null)
                {
                    TextMeshProUGUI textMeshProUgui1 = this._tmProText;
                    TMP_SpriteAsset tmpSpriteAsset1 = tmProSpriteAsset1.GetSpriteAsset();
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.spriteAsset = tmpSpriteAsset1;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3CE2A0 VA: 0x1803CE2A0
        public UnityUITextMeshProGlyphHelper.Asset GetOrCreateAsset(Sprite sprite)
        {
            object obj22;
            List<TMP_SpriteAsset> list13;
            List<UnityUITextMeshProGlyphHelper.Asset> list15;
            UnityUITextMeshProGlyphHelper.Asset asset3;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (sprite == null)
            {
                goto L_1803ce83f;
            }
            if (sprite != null)
            {
                goto L_1803ce840;
            }
            L_1803ce83e:
            throw new NullReferenceException();
            L_1803ce840:
            Texture2D texture2D1 = sprite.texture;
            if (!(texture2D1 == null))
            {
                goto L_1803ce842;
            }
            goto L_1803ce843;
            L_1803ce842:
            if (this._assignedAssets != null)
            {
                goto L_1803ce844;
            }
            var obj12 = this._assignedAssets;
            throw new NullReferenceException();
            L_1803ce844:
            int num1 = global::WebPort.Raw.L(this._assignedAssets)._size;
            if (!(num1 <= 0))
            {
                goto L_1803ce846;
            }
            List<UnityUITextMeshProGlyphHelper.Asset> list11 = this._assignedAssets;
            L_1803ce48a:
            if (this._assetsPool != null)
            {
                goto L_1803ce848;
            }
            var obj14 = this._assetsPool;
            throw new NullReferenceException();
            L_1803ce848:
            int num2 = global::WebPort.Raw.L(this._assetsPool)._size;
            if (!(num2 <= 0))
            {
                goto L_1803ce84a;
            }
            L_1803ce562:
            Material material1 = this._baseSpriteMaterial;
            UnityUITextMeshProGlyphHelper.Asset asset1 = new UnityUITextMeshProGlyphHelper.Asset(material1);
            if (this._overrideSpriteMaterialProperties)
            {
                goto L_1803ce84c;
            }
            if (asset1 != null)
            {
                goto L_1803ce84e;
            }
            throw new NullReferenceException();
            L_1803ce84e:
            UnityUITextMeshProGlyphHelper.Asset asset2 = asset1;
            L_1803ce644:
            UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset1 = asset2._spriteAsset;
            Texture2D texture2D2 = sprite.texture;
            if (tmProSpriteAsset1 == null)
            {
                throw new NullReferenceException();
            }
            tmProSpriteAsset1.spriteSheet = texture2D2;
            Material material2 = asset2._material;
            RuntimeHelpers.RunClassConstructor(typeof(ShaderUtilities).TypeHandle);
            int num3 = ShaderUtilities.ID_MainTex;
            Texture2D texture2D3 = sprite.texture;
            if (material2 == null)
            {
                throw new NullReferenceException();
            }
            sub_18227bb70(material2, num3, texture2D3);
            if (this._primaryAsset == null)
            {
                throw new NullReferenceException();
            }
            UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset2 = this._primaryAsset._spriteAsset;
            if (tmProSpriteAsset2 == null)
            {
                throw new NullReferenceException();
            }
            TMP_SpriteAsset tmpSpriteAsset1 = tmProSpriteAsset2.GetSpriteAsset();
            if (tmpSpriteAsset1 == null)
            {
                throw new NullReferenceException();
            }
            List<TMP_SpriteAsset> list12 = tmpSpriteAsset1.fallbackSpriteAssets;
            if (list12 != null)
            {
                list13 = list12;
            }
            else
            {
                List<TMP_SpriteAsset> list14 = new List<TMP_SpriteAsset>();
                if (this._primaryAsset == null)
                {
                    throw new NullReferenceException();
                }
                UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset3 = this._primaryAsset._spriteAsset;
                if (tmProSpriteAsset3 == null)
                {
                    throw new NullReferenceException();
                }
                TMP_SpriteAsset tmpSpriteAsset2 = tmProSpriteAsset3.GetSpriteAsset();
                if (tmpSpriteAsset2 == null)
                {
                    throw new NullReferenceException();
                }
                tmpSpriteAsset2.fallbackSpriteAssets = list14;
                list13 = list14;
            }
            if (asset2._spriteAsset == null)
            {
                throw new NullReferenceException();
            }
            TMP_SpriteAsset tmpSpriteAsset3 = asset2._spriteAsset.GetSpriteAsset();
            if (list13 == null)
            {
                throw new NullReferenceException();
            }
            object obj31 = null;
            global::WebPort.Raw.L(list13)._version += 1;
            if (global::WebPort.Raw.L(list13)._items == null)
            {
                throw new NullReferenceException();
            }
            int num4 = global::WebPort.Raw.L(list13)._size;
            long num5 = unchecked((long)(int)(num4));
            if (unchecked((uint)(unchecked((int)(num5)))) < unchecked((uint)(global::WebPort.Raw.L(list13)._items.Length)))
            {
                global::WebPort.Raw.L(list13)._size = unchecked((int)(num5)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num5)))) >= unchecked((uint)(global::WebPort.Raw.L(list13)._items.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list13)._items[num5] = tmpSpriteAsset3;
            }
            else
            {
                list13.Add(tmpSpriteAsset3);
            }
            if (this._assignedAssets == null)
            {
                throw new NullReferenceException();
            }
            object obj34 = (global::WebPort.Raw.Add(this._assignedAssets, asset2));
            asset3 = asset2;
            return asset2;
            goto L_1803ce84d;
            L_1803ce84c:
            if (asset1 == null)
            {
                throw new NullReferenceException();
            }
            Material material3 = asset1._material;
            UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties1 = this._spriteMaterialProperties;
            bool flag3 = (material3 == null);
            if (flag3)
            {
                asset2 = asset1;
                goto L_1803ce644;
            }
            if (true == flag3)
            {

            }
            int num6 = Shader.PropertyToID("_Color");
            if (material3 == null)
            {
                throw new NullReferenceException();
            }
            if (!(material3.HasProperty(num6)))
            {
                asset2 = asset1;
                goto L_1803ce644;
            }
            UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties2 = spriteMaterialProperties1;
            material3.color = spriteMaterialProperties2._color;
            asset2 = asset1;
            goto L_1803ce644;
            L_1803ce84d:
            goto L_1803ce84b;
            L_1803ce84a:
            int num7 = 0;
            int num8 = num2;
            while (this._assetsPool != null)
            {
                UnityUITextMeshProGlyphHelper.Asset asset4 = this._assetsPool[num7];
                if (asset4 != null)
                {
                    goto L_1803ce4fe;
                }
                if (!(num7 + 1 < num8))
                {
                    goto L_1803ce562;
                }
                num7 += 1;
            }
            list15 = this._assetsPool;
            throw new NullReferenceException();
            L_1803ce84b:
            goto L_1803ce847;
            L_1803ce846:
            int num9 = num1;
            List<UnityUITextMeshProGlyphHelper.Asset> list16 = this._assignedAssets;
            int num10 = 0;
            while (true)
            {
                if (this._assignedAssets == null)
                {
                    list15 = this._assignedAssets;
                    break;
                }
                UnityUITextMeshProGlyphHelper.Asset asset5 = this._assignedAssets[num10];
                if (asset5 != null)
                {
                    if (this._assignedAssets == null)
                    {
                        list15 = this._assignedAssets;
                        break;
                    }
                    UnityUITextMeshProGlyphHelper.Asset asset6 = this._assignedAssets[num10];
                    if (asset6 == null)
                    {
                        break;
                    }
                    if (asset6._spriteAsset == null)
                    {
                        obj22 = asset6._spriteAsset;
                        break;
                    }
                    Texture texture1 = asset6._spriteAsset.spriteSheet;
                    Texture2D texture2D4 = sprite.texture;
                    if (texture1 == texture2D4)
                    {
                        goto L_1803ce4db;
                    }
                }
                if (!(num10 + 1 < num9))
                {
                    goto L_1803ce48a;
                }
                num10 += 1;
            }
            throw new NullReferenceException();
            L_1803ce847:
            L_1803ce843:
            L_1803ce83f:
            asset3 = null;
            return asset3;
            L_1803ce4db:
            if (this._assignedAssets == null)
            {
                throw new NullReferenceException();
            }
            UnityUITextMeshProGlyphHelper.Asset asset7 = this._assignedAssets[num10];
            asset3 = asset7;
            return asset7;
            L_1803ce4fe:
            if (this._assetsPool == null)
            {
                throw new NullReferenceException();
            }
            UnityUITextMeshProGlyphHelper.Asset asset8 = this._assetsPool[num7];
            if (this._assetsPool == null)
            {
                throw new NullReferenceException();
            }
            this._assetsPool.RemoveAt(num7);
            if (asset8 != null)
            {
                asset2 = asset8;
                goto L_1803ce644;
            }
            goto L_1803ce562;
        }
        // RVA: 0x3CDD20 VA: 0x1803CDD20
        public UnityUITextMeshProGlyphHelper.Asset CreateAsset()
        {
            Material material1 = this._baseSpriteMaterial;
            UnityUITextMeshProGlyphHelper.Asset asset1 = new UnityUITextMeshProGlyphHelper.Asset(material1);
            if (!this._overrideSpriteMaterialProperties)
            {
                return asset1;
            }
            if (asset1 != null)
            {
                Material material2 = asset1._material;
                UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties1 = this._spriteMaterialProperties;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                bool flag1 = (material2 == null);
                if (flag1)
                {
                    return asset1;
                }
                if (true == flag1)
                {

                }
                int num1 = Shader.PropertyToID("_Color");
                if (material2 != null)
                {
                    if (!(material2.HasProperty(num1)))
                    {
                        return asset1;
                    }
                    UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties2 = spriteMaterialProperties1;
                    material2.color = spriteMaterialProperties2._color;
                    return asset1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3D0780 VA: 0x1803D0780
        public void RemoveUnusedAssets()
        {
            if (this._assignedAssets == null)
            {
                var obj9 = this._assignedAssets;
            }
            else
            {
                int num1 = global::WebPort.Raw.L(this._assignedAssets)._size;
                if ((num1 - 1) < 0)
                {
                    return;
                }
                int num2 = 0;
                int num3 = num1 - 1;
                while (true)
                {
                    object obj10;
                    int num4;
                    if (this._assignedAssets == null)
                    {
                        obj10 = this._assignedAssets;
                        break;
                    }
                    UnityUITextMeshProGlyphHelper.Asset asset1 = this._assignedAssets[num3];
                    if (asset1 == null)
                    {
                        num4 = num2;
                    }
                    else
                    {
                        List<UnityUITextMeshProGlyphHelper.Asset> list11 = this._currentlyUsedAssets;
                        if (list11 == null)
                        {
                            break;
                        }
                        if (list11.Contains(asset1))
                        {
                            num4 = num2;
                        }
                        else if (num2 >= 2)
                        {
                            object obj13;
                            UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset2;
                            if (this._primaryAsset == null)
                            {
                                obj13 = this._primaryAsset;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset1 = this._primaryAsset._spriteAsset;
                            if (tmProSpriteAsset1 == null)
                            {
                                obj13 = this._primaryAsset;
                                break;
                            }
                            TMP_SpriteAsset tmpSpriteAsset1 = tmProSpriteAsset1.GetSpriteAsset();
                            if (tmpSpriteAsset1 == null)
                            {
                                break;
                            }
                            if (asset1._spriteAsset == null)
                            {
                                tmProSpriteAsset2 = asset1._spriteAsset;
                                break;
                            }
                            List<TMP_SpriteAsset> list12 = tmpSpriteAsset1.fallbackSpriteAssets;
                            TMP_SpriteAsset tmpSpriteAsset2 = asset1._spriteAsset.GetSpriteAsset();
                            if (list12 == null)
                            {
                                break;
                            }
                            bool flag2 = list12.Remove(tmpSpriteAsset2);
                            if (asset1._spriteAsset == null)
                            {
                                tmProSpriteAsset2 = asset1._spriteAsset;
                                break;
                            }
                            asset1._spriteAsset.spriteSheet = null;
                            if (asset1._spriteAsset == null)
                            {
                                tmProSpriteAsset2 = asset1._spriteAsset;
                                break;
                            }
                            asset1._spriteAsset.Clear();
                            Material material1 = asset1._material;
                            RuntimeHelpers.RunClassConstructor(typeof(ShaderUtilities).TypeHandle);
                            if (material1 == null)
                            {
                                break;
                            }
                            sub_18227bb70(material1, ShaderUtilities.ID_MainTex, this._stubTexture);
                            if (this._assetsPool == null)
                            {
                                obj10 = this._assetsPool;
                                break;
                            }
                            object obj20 = (global::WebPort.Raw.Add(this._assetsPool, asset1));
                            if (this._assignedAssets == null)
                            {
                                obj10 = this._assignedAssets;
                                break;
                            }
                            this._assignedAssets.RemoveAt(num3);
                            num4 = num2;
                        }
                        else
                        {
                            num4 = num2 + 1;
                        }
                    }
                    if (!((num3 - 1) >= 0))
                    {
                        return;
                    }
                    num2 = num4;
                    num3 -= 1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3D0A00 VA: 0x1803D0A00
        public void SetDirty(UnityUITextMeshProGlyphHelper.Asset asset)
        {
            List<UnityUITextMeshProGlyphHelper.Asset> list11;
            if (this._dirtyAssets == null)
            {
                list11 = this._dirtyAssets;
            }
            else
            {
                if (this._dirtyAssets.Contains(asset))
                {
                    return;
                }
                if (this._dirtyAssets == null)
                {
                    list11 = this._dirtyAssets;
                }
                else
                {
                    object obj4 = (global::WebPort.Raw.Add(this._dirtyAssets, asset));
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3CDF10 VA: 0x1803CDF10
        public void ForEachAsset(Action<UnityUITextMeshProGlyphHelper.Asset> callback)
        {
            unsafe
            {
                object obj7;
                if (callback == null)
                {
                    return;
                }
                if (this._assignedAssets == null)
                {
                    obj7 = this._assignedAssets;
                }
                else
                {
                    object obj8;
                    int num1 = global::WebPort.Raw.L(this._assignedAssets)._size;
                    if (!(num1 <= 0))
                    {
                        goto L_1803cdfd6;
                    }
                    L_1803cdfd5:
                    if (this._assetsPool == null)
                    {
                        obj7 = this._assetsPool;
                    }
                    else
                    {
                        int num2 = global::WebPort.Raw.L(this._assetsPool)._size;
                        if (num2 <= 0)
                        {
                            return;
                        }
                        int num3 = num2;
                        int num4 = 0;
                        while (true)
                        {
                            if (this._assetsPool == null)
                            {
                                obj8 = this._assetsPool;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.Asset asset1 = this._assetsPool[num4];
                            if (asset1 != null)
                            {
                                if (this._assetsPool == null)
                                {
                                    obj8 = this._assetsPool;
                                    break;
                                }
                                UnityUITextMeshProGlyphHelper.Asset asset2 = this._assetsPool[num4];
                                callback.Invoke(asset2);
                            }
                            if (!(num4 + 1 < num3))
                            {
                                return;
                            }
                            num4 += 1;
                        }
                    }
                    goto L_1803cdfd7;
                    L_1803cdfd6:
                    int num5 = 0;
                    while (true)
                    {
                        if (this._assignedAssets == null)
                        {
                            obj8 = this._assignedAssets;
                            break;
                        }
                        UnityUITextMeshProGlyphHelper.Asset asset3 = this._assignedAssets[num5];
                        if (asset3 != null)
                        {
                            if (this._assignedAssets == null)
                            {
                                obj8 = this._assignedAssets;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.Asset asset4 = this._assignedAssets[num5];
                            callback.Invoke(asset4);
                        }
                        if (!(num5 + 1 < num1))
                        {
                            goto L_1803cdfd5;
                        }
                        num5 += 1;
                    }
                    L_1803cdfd7: ;
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3CF5C0 VA: 0x1803CF5C0
        public static void ParseAttributes(string text, int startIndex, int count, StringBuilder sbKey, StringBuilder sbValue, Dictionary<string, string> results)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.ParseAttributes(string,int,int,StringBuilder,StringBuilder,Dictionary<string, string>)"); }
        // RVA: 0x3CEBA0 VA: 0x1803CEBA0
        public static bool IsValidKeyChar(char c)
        {
            RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
            if (!(char.IsLetterOrDigit(unchecked((char)(unchecked((ushort)(unchecked((ushort)(c)))))))))
            {
                return unchecked((short)(unchecked((ushort)(c)))) == 95;
            }
            return true;
        }
        // RVA: 0x3CEBA0 VA: 0x1803CEBA0
        public static bool IsValidTagNameChar(char c)
        {
            RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
            if (!(char.IsLetterOrDigit(unchecked((char)(unchecked((ushort)(unchecked((ushort)(c)))))))))
            {
                return unchecked((short)(unchecked((ushort)(c)))) == 95;
            }
            return true;
        }
        // RVA: 0x3CEBF0 VA: 0x1803CEBF0
        public static bool IsValidNonQuotedValueChar(char c)
        {
            RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
            return char.IsDigit(unchecked((char)(unchecked((ushort)(unchecked((ushort)(c))))))); /* tail */
        }
        // RVA: 0x3CE9B0 VA: 0x1803CE9B0
        public static bool IsEqual(List<UnityUITextMeshProGlyphHelper.GlyphOrText> a, List<UnityUITextMeshProGlyphHelper.GlyphOrText> b)
        {
            if (a == null || b == null) throw new NullReferenceException();
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
            {
                UnityUITextMeshProGlyphHelper.GlyphOrText ga = a[i];
                UnityUITextMeshProGlyphHelper.GlyphOrText gb = b[i];
                if (!string.Equals(ga.glyphKey, gb.glyphKey, StringComparison.Ordinal)) return false;
                if (!(ga.sprite == gb.sprite)) return false;
                if (!string.Equals(ga.name, gb.name, StringComparison.Ordinal)) return false;
            }
            return true;
        }
        // RVA: 0x3D23E0 VA: 0x1803D23E0
        public static void WriteSpriteKey(StringBuilder sb, string key)
        {
            if (sb == null)
            {
                throw new NullReferenceException();
            }
            StringBuilder stringBuilder1 = sb.Append("<sprite name=\"");
            StringBuilder stringBuilder2 = sb.Append(key);
            sb.Append("\">"); return;
        }
        // RVA: 0x3D1D60 VA: 0x1803D1D60
        public static bool TryGetGlyphsOrText(ActionElementMap aem, UnityUITextMeshProGlyphHelper.DisplayType displayType, List<Sprite> glyphs, List<string> keys, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TryGetGlyphsOrText(ActionElementMap,UnityUITextMeshProGlyphHelper.DisplayType,List<Sprite>,List<string>,List<UnityUITextMeshProGlyphHelper.GlyphOrText>)"); return default; }
        // RVA: 0x3CEB80 VA: 0x1803CEB80
        public static bool IsGlyphAllowed(UnityUITextMeshProGlyphHelper.DisplayType displayType)
        {
            if (unchecked((int)(displayType)) != 0)
            {
                return displayType == UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
            }
            return true;
        }
        // RVA: 0x3CEB90 VA: 0x1803CEB90
        public static bool IsTextAllowed(UnityUITextMeshProGlyphHelper.DisplayType displayType)
        {
            if (displayType != UnityUITextMeshProGlyphHelper.DisplayType.Text)
            {
                return displayType == UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
            }
            return unchecked((byte)(unchecked((byte)(displayType)))) != 0;
        }
        // RVA: 0x3CDA40 VA: 0x1803CDA40
        public static void CopyMaterialProperties(Material source, Material destination)
        {
            if (source == null || destination == null) return;
            destination.shader = source.shader;
            destination.shaderKeywords = source.shaderKeywords;
            int colorId = Shader.PropertyToID("_Color");
            if (source.HasProperty(colorId) && destination.HasProperty(colorId))
                destination.color = source.color;
            destination.renderQueue = source.renderQueue;
            destination.globalIlluminationFlags = source.globalIlluminationFlags;
        }
        // RVA: 0x3CDC60 VA: 0x1803CDC60
        public static void CopySpriteMaterialPropertiesToMaterial(UnityUITextMeshProGlyphHelper.SpriteMaterialProperties properties, Material material)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (material == null);
            if (flag1)
            {
                return;
            }
            if (true == flag1)
            {

            }
            int num1 = Shader.PropertyToID("_Color");
            if (material == null)
            {
                throw new NullReferenceException();
            }
            if (!(material.HasProperty(num1)))
            {
                return;
            }
            Color color1 = properties._color;
            material.color = color1;
        }
        // RVA: 0x3D2460 VA: 0x1803D2460
        public UnityUITextMeshProGlyphHelper() : base()
        {
            this._spriteOptions = new UnityUITextMeshProGlyphHelper.TMProSpriteOptions { _scale = 1.5f, _offsetSizeMultiplier = new Vector2(0f, 0.75f), _xAdvanceWidthMultiplier = 1f };
            this._overrideSpriteMaterialProperties = true;
            this._spriteMaterialProperties = new UnityUITextMeshProGlyphHelper.SpriteMaterialProperties { _color = Color.white };
            this._tempAems = new List<ActionElementMap>();
            this._assignedAssets = new List<UnityUITextMeshProGlyphHelper.Asset>();
        }
        // RVA: 0x3D2100 VA: 0x1803D2100
        public void _set_overrideSpriteMaterialProperties_b__51_0(UnityUITextMeshProGlyphHelper.Asset asset)
        {
            if (asset != null)
            {
                goto L_1803d220f;
            }
            L_1803d220e:
            throw new NullReferenceException();
            L_1803d220f:
            Material material1 = asset._material;
            UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties1 = this._spriteMaterialProperties;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (material1 == null);
            if (!(flag1))
            {
                if (true == flag1)
                {

                }
                int num1 = Shader.PropertyToID("_Color");
                if (material1 == null)
                {
                    throw new NullReferenceException();
                }
                if (material1.HasProperty(num1))
                {
                    UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties2 = spriteMaterialProperties1;
                    material1.color = spriteMaterialProperties2._color;
                }
            }
            Material material2 = asset._material;
            RuntimeHelpers.RunClassConstructor(typeof(TMPro_EventManager).TypeHandle);
            TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, material2); return;
        }
        // RVA: 0x3D2220 VA: 0x1803D2220
        public void _set_spriteMaterialProperties_b__54_0(UnityUITextMeshProGlyphHelper.Asset asset)
        {
            if (asset != null)
            {
                goto L_1803d232f;
            }
            L_1803d232e:
            throw new NullReferenceException();
            L_1803d232f:
            Material material1 = asset._material;
            UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties1 = this._spriteMaterialProperties;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (material1 == null);
            if (!(flag1))
            {
                if (true == flag1)
                {

                }
                int num1 = Shader.PropertyToID("_Color");
                if (material1 == null)
                {
                    throw new NullReferenceException();
                }
                if (material1.HasProperty(num1))
                {
                    UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties2 = spriteMaterialProperties1;
                    material1.color = spriteMaterialProperties2._color;
                }
            }
            Material material2 = asset._material;
            RuntimeHelpers.RunClassConstructor(typeof(TMPro_EventManager).TypeHandle);
            TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, material2); return;
        }

        public delegate bool ParseTagAttributesHandler(string text, int startIndex, int count, out string replacement);

        public abstract partial class Tag
        {
            public UnityUITextMeshProGlyphHelper.Tag.TagType tagType; // 0x10
            [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.Tag.Pool _pool; // 0x18
            public UnityUITextMeshProGlyphHelper.Tag.Pool pool
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this._pool;
                }
                // RVA: 0x39F390 VA: 0x18039F390
                set
                {
                    this._pool = value;
                }
            }
            // RVA: 0x362310 VA: 0x180362310
            public Tag(UnityUITextMeshProGlyphHelper.Tag.TagType tagType) : base()
            {
                this.tagType = tagType;
            }
            // RVA: 0x3CC240 VA: 0x1803CC240
            public void ReturnToPool()
            {
                if (this._pool == null)
                {
                    return;
                }
                bool flag1 = this._pool.Return(this);
            }
            public abstract void Clear();
            // RVA: 0x3CC150 VA: 0x1803CC150
            public static void Clear(List<UnityUITextMeshProGlyphHelper.Tag> list)
            {
                if (list != null)
                {
                    goto L_1803cc233;
                }
                L_1803cc232:
                throw new NullReferenceException();
                L_1803cc233:
                int num1 = global::WebPort.Raw.L(list)._size;
                if (!(num1 <= 0))
                {
                    int num2 = 0;
                    while (true)
                    {
                        UnityUITextMeshProGlyphHelper.Tag tag1 = list[num2];
                        if (tag1 != null)
                        {
                            UnityUITextMeshProGlyphHelper.Tag tag2 = list[num2];
                            if (tag2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (tag2._pool != null)
                            {
                                bool flag1 = tag2._pool.Return(tag2);
                            }
                        }
                        if (!(num2 + 1 < num1))
                        {
                            break;
                        }
                        num2 += 1;
                    }
                }
                int num3 = global::WebPort.Raw.L(list)._size;
                global::WebPort.Raw.L(list)._version += 1;
                global::WebPort.Raw.L(list)._size = 0;
                if (!(num3 <= 0))
                {
                    Array.Clear(global::WebPort.Raw.L(list)._items, 0, num3);
                }
            }

            public enum TagType
            {
                ControllerElement = 0,
                Action = 1,
                Player = 2,
            }

            public abstract partial class Pool
            {
                public abstract bool Return(UnityUITextMeshProGlyphHelper.Tag obj);
                // RVA: 0x34A570 VA: 0x18034A570
                public Pool() : base() { this.Rg_Init(); }
            }

            public sealed partial class Pool<T> : UnityUITextMeshProGlyphHelper.Tag.Pool where T : UnityUITextMeshProGlyphHelper.Tag, new()
            {
                [global::System.NonSerialized] public List<T> _list;
                public Pool() : base() { this.Rg_Init(); }
                public T Get()
                {
                    if (this._list.Count != 0)
                    {
                        int index = this._list.Count - 1;
                        T item = this._list[index];
                        this._list.RemoveAt(index);
                        return item;
                    }
                    T created = new T();
                    created._pool = this;
                    return created;
                }
                public override bool Return(UnityUITextMeshProGlyphHelper.Tag obj)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.Tag.Pool.Return(UnityUITextMeshProGlyphHelper.Tag)"); return default; }
            }
        }

        public sealed partial class ControllerElementTag : UnityUITextMeshProGlyphHelper.Tag
        {
            public UnityUITextMeshProGlyphHelper.DisplayType type; // 0x20
            public int playerId; // 0x24
            public int actionId; // 0x28
            public AxisRange actionRange; // 0x2c
            [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.GlyphOrText> _glyphsOrText; // 0x30
            public List<UnityUITextMeshProGlyphHelper.GlyphOrText> glyphsOrText
            {
                // RVA: 0x3A0E60 VA: 0x1803A0E60
                get
                {
                    return this._glyphsOrText;
                }
            }
            // RVA: 0x3BD230 VA: 0x1803BD230 Slot: 3
            public override string ToString()
            {
                StringBuilder stringBuilder1 = new StringBuilder();
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(UnityUITextMeshProGlyphHelper.ControllerElementTag).TypeHandle);
                if (type1 != null)
                {
                    string text1 = type1.Name;
                    if (stringBuilder1 != null)
                    {
                        StringBuilder stringBuilder2 = stringBuilder1.Append(text1);
                        StringBuilder stringBuilder3 = stringBuilder1.Append(": ");
                        StringBuilder stringBuilder4 = stringBuilder1.Append("type = ");
                        UnityUITextMeshProGlyphHelper.DisplayType displayType1 = this.type;
                        object obj12 = (object)(displayType1);
                        StringBuilder stringBuilder5 = stringBuilder1.Append(obj12);
                        StringBuilder stringBuilder6 = stringBuilder1.Append(", playerId = ");
                        int num1 = this.playerId;
                        StringBuilder stringBuilder7 = stringBuilder1.Append(num1);
                        StringBuilder stringBuilder8 = stringBuilder1.Append(", actionId = ");
                        int num2 = this.actionId;
                        StringBuilder stringBuilder9 = stringBuilder1.Append(num2);
                        StringBuilder stringBuilder10 = stringBuilder1.Append(", actionRange = ");
                        AxisRange axisRange1 = this.actionRange;
                        object obj20 = (object)(axisRange1);
                        StringBuilder stringBuilder11 = stringBuilder1.Append(obj20);
                        string text2 = stringBuilder1.ToString();
                        return text2;
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3BDD40 VA: 0x1803BDD40
            public ControllerElementTag() : base(default)
            {
                this.tagType = UnityUITextMeshProGlyphHelper.Tag.TagType.ControllerElement;
                List<UnityUITextMeshProGlyphHelper.GlyphOrText> list11 = new List<UnityUITextMeshProGlyphHelper.GlyphOrText>();
                this._glyphsOrText = list11;
                this.Clear();
            }
            // RVA: 0x3BD1C0 VA: 0x1803BD1C0 Slot: 4
            public override void Clear()
            {
                this.type = UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
                this.playerId = -1;
                this.actionId = -1;
                this.actionRange = AxisRange.Full;
                if (this._glyphsOrText == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = global::WebPort.Raw.L(this._glyphsOrText)._size;
                global::WebPort.Raw.L(this._glyphsOrText)._version += 1;
                global::WebPort.Raw.L(this._glyphsOrText)._size = 0;
                if (num1 <= 0)
                {
                    return;
                }
                Array.Clear(global::WebPort.Raw.L(this._glyphsOrText)._items, 0, num1); return;
            }
            // RVA: 0x3BD420 VA: 0x1803BD420
            public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> pool, out UnityUITextMeshProGlyphHelper.ControllerElementTag result)
            {
                string num1 = default;
                result = null;
                if (string.IsNullOrEmpty(text))
                {
                    goto L_1803bdccf;
                }
                if (!(startIndex < 0))
                {
                    goto L_1803bdcd0;
                }
                goto L_1803bdcd1;
                L_1803bdcd0:
                if (text != null)
                {
                    goto L_1803bdcd2;
                }
                throw new NullReferenceException();
                L_1803bdcd2:
                if (!(startIndex + count >= text.Length))
                {
                    goto L_1803bdcd4;
                }
                goto L_1803bdcd5;
                L_1803bdcd4:
                UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
                if (workDictionary != null)
                {
                    goto L_1803bdcd6;
                }
                throw new NullReferenceException();
                L_1803bdcd6:
                int num4 = workDictionary.Count;
                if (num4 != 0)
                {
                    goto L_1803bdcd8;
                }
                goto L_1803bdcd9;
                L_1803bdcd8:
                if (pool != null)
                {
                    goto L_1803bdcda;
                }
                throw new NullReferenceException();
                L_1803bdcda:
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag1 = pool.Get();
                result = controllerElementTag1;
                Dictionary<string, string> dictionary21 = workDictionary;
                if (!(workDictionary.TryGetValue("type", out num1)))
                {
                    goto L_1803bdcdc;
                }
                Dictionary<string, string> dictionary22 = dictionary21;
                int num5 = 0;
                while (true)
                {
                    string[] textArray1 = UnityUITextMeshProGlyphHelper.s_displayTypeNames;
                    if (textArray1 == null)
                    {
                        break;
                    }
                    if (num5 >= textArray1.Length)
                    {
                        goto L_1803bdcce;
                    }
                    string[] textArray2 = UnityUITextMeshProGlyphHelper.s_displayTypeNames;
                    if (textArray2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(num5)) >= unchecked((uint)(textArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    string text1 = textArray2[unchecked((long)(int)(num5))];
                    if (string.Equals(num1, text1, StringComparison.OrdinalIgnoreCase))
                    {
                        goto L_1803bd632;
                    }
                    num5 += 1;
                }
                throw new NullReferenceException();
                L_1803bdcdc:
                if (result != null)
                {
                    goto L_1803bdcde;
                }
                throw new NullReferenceException();
                L_1803bdcde:
                result.type = UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
                Dictionary<string, string> dictionary23 = dictionary21;
                L_1803bd664:
                if (!(dictionary23.TryGetValue("playerid", out num1)))
                {
                    goto L_1803bdce0;
                }
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag2 = result;
                int num6 = int.Parse(num1);
                if (controllerElementTag2 != null)
                {
                    goto L_1803bdce2;
                }
                throw new NullReferenceException();
                L_1803bdce2:
                controllerElementTag2.playerId = num6;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (result != null)
                {
                    goto L_1803bdce4;
                }
                throw new NullReferenceException();
                L_1803bdce4:
                if (playerHelper1 != null)
                {
                    goto L_1803bdce6;
                }
                throw new NullReferenceException();
                L_1803bdce6:
                int num7 = result.playerId;
                Player player1 = playerHelper1.GetPlayer(num7);
                if (player1 != null)
                {
                    goto L_1803bdce8;
                }
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag3 = result;
                object obj18 = sub_180002170(result);
                string text2 = controllerElementTag3.playerId.ToString();
                string text3 = string.Concat("Invalid Player Id: ", text2);
                Exception exception1 = new Exception(text3);
                throw exception1;
                L_1803bdce8:
                L_1803bd772:
                if (!(dictionary23.TryGetValue("actionid", out num1)))
                {
                    goto L_1803bdcea;
                }
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag4 = result;
                int num8 = int.Parse(num1);
                if (controllerElementTag4 != null)
                {
                    goto L_1803bdcec;
                }
                throw new NullReferenceException();
                L_1803bdcec:
                controllerElementTag4.actionId = num8;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (result != null)
                {
                    goto L_1803bdcee;
                }
                throw new NullReferenceException();
                L_1803bdcee:
                if (mappingHelper1 != null)
                {
                    goto L_1803bdcf0;
                }
                throw new NullReferenceException();
                L_1803bdcf0:
                int num9 = result.actionId;
                InputAction inputAction1 = mappingHelper1.GetAction(num9);
                if (inputAction1 != null)
                {
                    goto L_1803bdcf2;
                }
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag5 = result;
                object obj26 = sub_180002170(result);
                string text4 = controllerElementTag5.actionId.ToString();
                string text5 = string.Concat("Invalid Action Id: ", text4);
                Exception exception2 = new Exception(text5);
                throw exception2;
                L_1803bdcf2:
                L_1803bd875:
                if (!(dictionary23.TryGetValue("actionrange", out num1)))
                {
                    goto L_1803bdcf4;
                }
                int num10 = 0;
                while (true)
                {
                    string[] textArray3 = UnityUITextMeshProGlyphHelper.s_axisRangeNames;
                    if (textArray3 == null)
                    {
                        break;
                    }
                    if (num10 >= textArray3.Length)
                    {
                        goto L_1803bdb57;
                    }
                    string[] textArray4 = UnityUITextMeshProGlyphHelper.s_axisRangeNames;
                    if (textArray4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(num10)) >= unchecked((uint)(textArray4.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    string text6 = textArray4[unchecked((long)(int)(num10))];
                    if (string.Equals(num1, text6, StringComparison.OrdinalIgnoreCase))
                    {
                        goto L_1803bd90b;
                    }
                    num10 += 1;
                }
                throw new NullReferenceException();
                L_1803bdcf4:
                if (result != null)
                {
                    goto L_1803bdcf6;
                }
                throw new NullReferenceException();
                L_1803bdcf6:
                result.actionRange = AxisRange.Full;
                L_1803bd93f:
                int num11 = 1;
                return unchecked((byte)(num11)) != 0;
                goto L_1803bdceb;
                L_1803bdcea:
                if (!(dictionary23.TryGetValue("actionname", out num1)))
                {
                    Exception exception3 = new Exception("Action name/id missing.");
                    throw exception3;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.MappingHelper mappingHelper2 = ReInput.mapping;
                if (mappingHelper2 == null)
                {
                    throw new NullReferenceException();
                }
                InputAction inputAction2 = mappingHelper2.GetAction(num1);
                if (inputAction2 == null)
                {
                    string text7 = string.Concat("Invalid Action name: ", num1);
                    Exception exception4 = new Exception(text7);
                    throw exception4;
                }
                if (result == null)
                {
                    throw new NullReferenceException();
                }
                int num12 = inputAction2.id;
                result.actionId = num12;
                goto L_1803bd875;
                L_1803bdceb:
                goto L_1803bdce1;
                L_1803bdce0:
                if (!(dictionary23.TryGetValue("playername", out num1)))
                {
                    Exception exception5 = new Exception("Player name/id missing.");
                    throw exception5;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper2 = ReInput.players;
                if (playerHelper2 == null)
                {
                    throw new NullReferenceException();
                }
                Player player2 = playerHelper2.GetPlayer(num1);
                if (player2 == null)
                {
                    string text8 = string.Concat("Invalid Player name: ", num1);
                    Exception exception6 = new Exception(text8);
                    throw exception6;
                }
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag6 = result;
                int num13 = player2.id;
                if (controllerElementTag6 == null)
                {
                    throw new NullReferenceException();
                }
                controllerElementTag6.playerId = num13;
                goto L_1803bd772;
                L_1803bdce1:
                L_1803bdcd9:
                L_1803bdcd5:
                L_1803bdcd1:
                L_1803bdccf:
                num11 = 0;
                return unchecked((byte)(num11)) != 0;
                L_1803bd632:
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag7 = result;
                UnityUITextMeshProGlyphHelper.DisplayType[] displayTypeArray1 = UnityUITextMeshProGlyphHelper.s_displayTypeValues;
                if (displayTypeArray1 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num5)) >= unchecked((uint)(displayTypeArray1.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (controllerElementTag7 == null)
                {
                    throw new NullReferenceException();
                }
                UnityUITextMeshProGlyphHelper.DisplayType displayType1 = displayTypeArray1[unchecked((long)(int)(num5))];
                controllerElementTag7.type = displayType1;
                dictionary23 = dictionary22;
                goto L_1803bd664;
                L_1803bd90b:
                UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag8 = result;
                AxisRange[] axisRangeArray1 = UnityUITextMeshProGlyphHelper.s_axisRangeValues;
                if (axisRangeArray1 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num10)) >= unchecked((uint)(axisRangeArray1.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (controllerElementTag8 == null)
                {
                    throw new NullReferenceException();
                }
                AxisRange axisRange1 = axisRangeArray1[unchecked((long)(int)(num10))];
                controllerElementTag8.actionRange = axisRange1;
                goto L_1803bd93f;
                L_1803bd9c9:
                throw new IndexOutOfRangeException();
                L_1803bdb3e:
                throw new IndexOutOfRangeException();
                L_1803bdb52:
                throw new NullReferenceException();
                L_1803bdb57:
                string text9 = string.Concat("Invalid Action Range: ", num1);
                Exception exception7 = new Exception(text9);
                throw exception7;
                L_1803bdcc9:
                throw new NullReferenceException();
                L_1803bdcce:
                string text10 = string.Concat("Invalid type: ", num1);
                Exception exception8 = new Exception(text10);
                throw exception8;
            }
        }

        public sealed partial class ActionTag : UnityUITextMeshProGlyphHelper.Tag
        {
            public int actionId; // 0x20
            public AxisRange actionRange; // 0x24
            [global::System.NonSerialized] public string _displayName; // 0x28
            public string displayName
            {
                // RVA: 0x375D50 VA: 0x180375D50
                get
                {
                    return this._displayName;
                }
                // RVA: 0x375D60 VA: 0x180375D60
                set
                {
                    this._displayName = value;
                }
            }
            // RVA: 0x3B9E50 VA: 0x1803B9E50 Slot: 3
            public override string ToString()
            {
                StringBuilder stringBuilder1 = new StringBuilder();
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(UnityUITextMeshProGlyphHelper.ControllerElementTag).TypeHandle);
                if (type1 != null)
                {
                    string text1 = type1.Name;
                    if (stringBuilder1 != null)
                    {
                        StringBuilder stringBuilder2 = stringBuilder1.Append(text1);
                        StringBuilder stringBuilder3 = stringBuilder1.Append(": ");
                        StringBuilder stringBuilder4 = stringBuilder1.Append("actionId = ");
                        int num1 = this.actionId;
                        StringBuilder stringBuilder5 = stringBuilder1.Append(num1);
                        StringBuilder stringBuilder6 = stringBuilder1.Append(", actionRange = ");
                        AxisRange axisRange1 = this.actionRange;
                        object obj14 = (object)(axisRange1);
                        StringBuilder stringBuilder7 = stringBuilder1.Append(obj14);
                        string text2 = stringBuilder1.ToString();
                        return text2;
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3BA5C0 VA: 0x1803BA5C0
            public ActionTag() : base(default)
            {
                this.tagType = UnityUITextMeshProGlyphHelper.Tag.TagType.Action;
                this.Clear();
            }
            // RVA: 0x3B9E30 VA: 0x1803B9E30 Slot: 4
            public override void Clear()
            {
                this.actionId = -1;
                this.actionRange = AxisRange.Full;
                this._displayName = null;
            }
            // RVA: 0x3B9FC0 VA: 0x1803B9FC0
            public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> pool, out UnityUITextMeshProGlyphHelper.ActionTag result)
            {
                string num1 = default;
                result = null;
                if (string.IsNullOrEmpty(text))
                {
                    goto L_1803ba4cd;
                }
                if (!(startIndex < 0))
                {
                    goto L_1803ba4ce;
                }
                goto L_1803ba4cf;
                L_1803ba4ce:
                if (text != null)
                {
                    goto L_1803ba4d0;
                }
                throw new NullReferenceException();
                L_1803ba4d0:
                if (!(startIndex + count >= text.Length))
                {
                    goto L_1803ba4d2;
                }
                goto L_1803ba4d3;
                L_1803ba4d2:
                UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
                if (workDictionary != null)
                {
                    goto L_1803ba4d4;
                }
                throw new NullReferenceException();
                L_1803ba4d4:
                int num4 = workDictionary.Count;
                if (num4 != 0)
                {
                    goto L_1803ba4d6;
                }
                goto L_1803ba4d7;
                L_1803ba4d6:
                if (pool != null)
                {
                    goto L_1803ba4d8;
                }
                throw new NullReferenceException();
                L_1803ba4d8:
                UnityUITextMeshProGlyphHelper.ActionTag actionTag1 = pool.Get();
                result = actionTag1;
                Dictionary<string, string> dictionary21 = workDictionary;
                if (!(workDictionary.TryGetValue("id", out num1)))
                {
                    goto L_1803ba4da;
                }
                L_1803ba226:
                UnityUITextMeshProGlyphHelper.ActionTag actionTag2 = result;
                int num5 = int.Parse(num1);
                if (actionTag2 != null)
                {
                    goto L_1803ba4dc;
                }
                throw new NullReferenceException();
                L_1803ba4dc:
                actionTag2.actionId = num5;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (result != null)
                {
                    goto L_1803ba4de;
                }
                throw new NullReferenceException();
                L_1803ba4de:
                if (mappingHelper1 != null)
                {
                    goto L_1803ba4e0;
                }
                throw new NullReferenceException();
                L_1803ba4e0:
                int num6 = result.actionId;
                InputAction inputAction1 = mappingHelper1.GetAction(num6);
                if (inputAction1 != null)
                {
                    goto L_1803ba4e2;
                }
                UnityUITextMeshProGlyphHelper.ActionTag actionTag3 = result;
                object obj13 = sub_180002170(result);
                string text1 = actionTag3.actionId.ToString();
                string text2 = string.Concat("Invalid Action Id: ", text1);
                Exception exception1 = new Exception(text2);
                throw exception1;
                L_1803ba4e2:
                L_1803ba28c:
                if (dictionary21.TryGetValue("range", out num1))
                {
                    goto L_1803ba4e4;
                }
                if (!(dictionary21.TryGetValue("actionrange", out num1)))
                {
                    goto L_1803ba4e5;
                }
                goto L_1803ba4e6;
                L_1803ba4e5:
                if (result != null)
                {
                    goto L_1803ba4e7;
                }
                throw new NullReferenceException();
                L_1803ba4e7:
                result.actionRange = AxisRange.Full;
                L_1803ba377:
                int num7 = 1;
                return unchecked((byte)(num7)) != 0;
                L_1803ba4e6:
                L_1803ba4e4:
                int num8 = 0;
                while (true)
                {
                    string[] textArray1 = UnityUITextMeshProGlyphHelper.s_axisRangeNames;
                    if (textArray1 == null)
                    {
                        break;
                    }
                    if (num8 >= textArray1.Length)
                    {
                        goto L_1803ba4cc;
                    }
                    string[] textArray2 = UnityUITextMeshProGlyphHelper.s_axisRangeNames;
                    if (textArray2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(num8)) >= unchecked((uint)(textArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    string text3 = textArray2[unchecked((long)(int)(num8))];
                    if (string.Equals(num1, text3, StringComparison.OrdinalIgnoreCase))
                    {
                        goto L_1803ba343;
                    }
                    num8 += 1;
                }
                throw new NullReferenceException();
                goto L_1803ba4db;
                L_1803ba4da:
                if (dictionary21.TryGetValue("actionid", out num1))
                {
                    goto L_1803ba226;
                }
                if (!(dictionary21.TryGetValue("name", out num1)))
                {
                    if (!(dictionary21.TryGetValue("actionname", out num1)))
                    {
                        Exception exception2 = new Exception("Action name/id missing.");
                        throw exception2;
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.MappingHelper mappingHelper2 = ReInput.mapping;
                if (mappingHelper2 == null)
                {
                    throw new NullReferenceException();
                }
                InputAction inputAction2 = mappingHelper2.GetAction(num1);
                if (inputAction2 == null)
                {
                    string text4 = string.Concat("Invalid Action name: ", num1);
                    Exception exception3 = new Exception(text4);
                    throw exception3;
                }
                if (result == null)
                {
                    throw new NullReferenceException();
                }
                int num9 = inputAction2.id;
                result.actionId = num9;
                goto L_1803ba28c;
                L_1803ba4db:
                L_1803ba4d7:
                L_1803ba4d3:
                L_1803ba4cf:
                L_1803ba4cd:
                num7 = 0;
                return unchecked((byte)(num7)) != 0;
                L_1803ba343:
                UnityUITextMeshProGlyphHelper.ActionTag actionTag4 = result;
                AxisRange[] axisRangeArray1 = UnityUITextMeshProGlyphHelper.s_axisRangeValues;
                if (axisRangeArray1 == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num8)) >= unchecked((uint)(axisRangeArray1.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (actionTag4 == null)
                {
                    throw new NullReferenceException();
                }
                AxisRange axisRange1 = axisRangeArray1[unchecked((long)(int)(num8))];
                actionTag4.actionRange = axisRange1;
                goto L_1803ba377;
                L_1803ba4b3:
                throw new IndexOutOfRangeException();
                L_1803ba4c7:
                throw new NullReferenceException();
                L_1803ba4cc:
                string text5 = string.Concat("Invalid Action Range: ", num1);
                Exception exception4 = new Exception(text5);
                throw exception4;
            }
        }

        public sealed partial class PlayerTag : UnityUITextMeshProGlyphHelper.Tag
        {
            public int playerId; // 0x20
            [global::System.NonSerialized] public string _displayName; // 0x28
            public string displayName
            {
                // RVA: 0x375D50 VA: 0x180375D50
                get
                {
                    return this._displayName;
                }
                // RVA: 0x375D60 VA: 0x180375D60
                set
                {
                    this._displayName = value;
                }
            }
            // RVA: 0x3C4EA0 VA: 0x1803C4EA0 Slot: 3
            public override string ToString()
            {
                StringBuilder stringBuilder1 = new StringBuilder();
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(UnityUITextMeshProGlyphHelper.ControllerElementTag).TypeHandle);
                if (type1 != null)
                {
                    string text1 = type1.Name;
                    if (stringBuilder1 != null)
                    {
                        StringBuilder stringBuilder2 = stringBuilder1.Append(text1);
                        StringBuilder stringBuilder3 = stringBuilder1.Append(": ");
                        StringBuilder stringBuilder4 = stringBuilder1.Append("playerId = ");
                        int num1 = this.playerId;
                        StringBuilder stringBuilder5 = stringBuilder1.Append(num1);
                        string text2 = stringBuilder1.ToString();
                        return text2;
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3C5410 VA: 0x1803C5410
            public PlayerTag() : base(default)
            {
                this.tagType = UnityUITextMeshProGlyphHelper.Tag.TagType.Player;
                this.Clear();
            }
            // RVA: 0x3C4E80 VA: 0x1803C4E80 Slot: 4
            public override void Clear()
            {
                this.playerId = -1;
                this._displayName = null;
            }
            // RVA: 0x3C4FC0 VA: 0x1803C4FC0
            public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> pool, out UnityUITextMeshProGlyphHelper.PlayerTag result)
            {
                int num9;
                string num1 = default;
                result = null;
                if (!(string.IsNullOrEmpty(text)))
                {
                    if (!(startIndex < 0))
                    {
                        if (text == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!(startIndex + count >= text.Length))
                        {
                            UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
                            if (workDictionary == null)
                            {
                                throw new NullReferenceException();
                            }
                            int num3 = workDictionary.Count;
                            if (num3 != 0)
                            {
                                if (pool == null)
                                {
                                    throw new NullReferenceException();
                                }
                                UnityUITextMeshProGlyphHelper.PlayerTag playerTag1 = pool.Get();
                                result = playerTag1;
                                Dictionary<string, string> dictionary21 = workDictionary;
                                if (workDictionary.TryGetValue("id", out num1))
                                {
                                    UnityUITextMeshProGlyphHelper.PlayerTag playerTag2 = result;
                                    int num4 = int.Parse(num1);
                                    if (playerTag2 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    playerTag2.playerId = num4;
                                    RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                                    ReInput.PlayerHelper playerHelper1 = ReInput.players;
                                    if (result == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    if (playerHelper1 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    int num5 = result.playerId;
                                    Player player1 = playerHelper1.GetPlayer(num5);
                                    if (player1 == null)
                                    {
                                        UnityUITextMeshProGlyphHelper.PlayerTag playerTag3 = result;
                                        object obj9 = sub_180002170(result);
                                        string text1 = playerTag3.playerId.ToString();
                                        string text2 = string.Concat("Invalid Player Id: ", text1);
                                        Exception exception1 = new Exception(text2);
                                        throw exception1;
                                    }
                                }
                                else if (dictionary21.TryGetValue("playerid", out num1))
                                {
                                    UnityUITextMeshProGlyphHelper.PlayerTag playerTag4 = result;
                                    int num6 = int.Parse(num1);
                                    if (playerTag4 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    playerTag4.playerId = num6;
                                    RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                                    ReInput.PlayerHelper playerHelper2 = ReInput.players;
                                    if (result == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    if (playerHelper2 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    int num7 = result.playerId;
                                    Player player2 = playerHelper2.GetPlayer(num7);
                                    if (player2 == null)
                                    {
                                        UnityUITextMeshProGlyphHelper.PlayerTag playerTag5 = result;
                                        object obj17 = sub_180002170(result);
                                        string text3 = playerTag5.playerId.ToString();
                                        string text4 = string.Concat("Invalid Player Id: ", text3);
                                        Exception exception2 = new Exception(text4);
                                        throw exception2;
                                    }
                                }
                                else
                                {
                                    if (!(dictionary21.TryGetValue("name", out num1)))
                                    {
                                        if (!(dictionary21.TryGetValue("playername", out num1)))
                                        {
                                            Exception exception3 = new Exception("Player name/id missing.");
                                            throw exception3;
                                        }
                                    }
                                    RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                                    ReInput.PlayerHelper playerHelper3 = ReInput.players;
                                    if (playerHelper3 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    Player player3 = playerHelper3.GetPlayer(num1);
                                    if (player3 == null)
                                    {
                                        string text5 = string.Concat("Invalid Player name: ", num1);
                                        Exception exception4 = new Exception(text5);
                                        throw exception4;
                                    }
                                    UnityUITextMeshProGlyphHelper.PlayerTag playerTag6 = result;
                                    int num8 = player3.id;
                                    if (playerTag6 == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    playerTag6.playerId = num8;
                                }
                                num9 = 1;
                                return unchecked((byte)(num9)) != 0;
                            }
                        }
                    }
                }
                num9 = 0;
                return unchecked((byte)(num9)) != 0;
            }
        }

        public partial struct GlyphOrText : IEquatable<UnityUITextMeshProGlyphHelper.GlyphOrText>
        {
            public string glyphKey; // 0x10
            public Sprite sprite; // 0x18
            public string name; // 0x20
            // RVA: 0x3C2280 VA: 0x1803C2280 Slot: 0
            public override bool Equals(object obj)
            {
                if (!(obj is UnityUITextMeshProGlyphHelper.GlyphOrText)) return false;
                UnityUITextMeshProGlyphHelper.GlyphOrText other = (UnityUITextMeshProGlyphHelper.GlyphOrText)obj;
                return string.Equals(this.glyphKey, other.glyphKey, StringComparison.Ordinal)
                    && this.sprite == other.sprite
                    && string.Equals(this.name, other.name, StringComparison.Ordinal);
            }
            // RVA: 0x3C2380 VA: 0x1803C2380 Slot: 2
            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 29 + this.glyphKey.GetHashCode();
                    hash = hash * 29 + this.sprite.GetHashCode();
                    hash = hash * 29 + this.name.GetHashCode();
                    return hash;
                }
            }
            // RVA: 0x3C21D0 VA: 0x1803C21D0 Slot: 4
            public bool Equals(UnityUITextMeshProGlyphHelper.GlyphOrText other)
            {
                if (!(string.Equals(other.glyphKey, this.glyphKey, StringComparison.Ordinal)))
                {
                    return false;
                }
                Sprite sprite1 = this.sprite;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(other.sprite == sprite1))
                {
                    return false;
                }
                return string.Equals(other.name, this.name, StringComparison.Ordinal); /* tail */
            }
            // RVA: 0x3C2410 VA: 0x1803C2410
            public static bool op_Equality(UnityUITextMeshProGlyphHelper.GlyphOrText a, UnityUITextMeshProGlyphHelper.GlyphOrText b)
            {
                if (!(string.Equals(a.glyphKey, b.glyphKey, StringComparison.Ordinal)))
                {
                    return false;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(a.sprite == b.sprite))
                {
                    return false;
                }
                return string.Equals(a.name, b.name, StringComparison.Ordinal); /* tail */
            }
            // RVA: 0x3C24B0 VA: 0x1803C24B0
            public static bool op_Inequality(UnityUITextMeshProGlyphHelper.GlyphOrText a, UnityUITextMeshProGlyphHelper.GlyphOrText b)
            {
                if (!(string.Equals(a.glyphKey, b.glyphKey, StringComparison.Ordinal)))
                {
                    return true;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(a.sprite == b.sprite))
                {
                    return true;
                }
                bool flag3 = string.Equals(a.name, b.name, StringComparison.Ordinal);
                return !(flag3);
            }
        }

        public partial class Asset
        {
            public uint id; // 0x10
            [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.ITMProSpriteAsset _spriteAsset; // 0x18
            [global::System.NonSerialized] public Material _material; // 0x20
            public static uint s_idCounter; // static @0x0
            public static Shader __tmProShader; // static @0x8
            public UnityUITextMeshProGlyphHelper.ITMProSpriteAsset spriteAsset
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this._spriteAsset;
                }
            }
            public Material material
            {
                // RVA: 0x3A0E70 VA: 0x1803A0E70
                get
                {
                    return this._material;
                }
            }
            public static Shader tmProShader
            {
                // RVA: 0x3BAC90 VA: 0x1803BAC90
                get
                {
                    Shader shader1 = UnityUITextMeshProGlyphHelper.Asset.__tmProShader;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (shader1 == null)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(ShaderUtilities).TypeHandle);
                        ShaderUtilities.GetShaderPropertyIDs();
                        Shader shader2 = Shader.Find("TextMeshPro/Sprite");
                        UnityUITextMeshProGlyphHelper.Asset.__tmProShader = shader2;
                    }
                    return UnityUITextMeshProGlyphHelper.Asset.__tmProShader;
                }
            }
            // RVA: 0x3BA8F0 VA: 0x1803BA8F0
            public Asset(Material baseMaterial) : base()
            {
                int num1 = unchecked((int)(UnityUITextMeshProGlyphHelper.Asset.s_idCounter)) + 0x1;
                uint num2 = UnityUITextMeshProGlyphHelper.Asset.s_idCounter;
                UnityUITextMeshProGlyphHelper.Asset.s_idCounter = unchecked((uint)(num1));
                this.id = num2;
                bool flag1 = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported();
                if (!(UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked))
                {
                    UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked = true;
                }
                if (flag1)
                {
                    goto L_1803bab1c;
                }
                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset tmProSpriteAsset1 = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset();
                TMP_SpriteAsset tmpSpriteAsset1 = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                tmProSpriteAsset1._spriteAsset = tmpSpriteAsset1;
                if (tmProSpriteAsset1._spriteAsset != null)
                {
                    goto L_1803bab1e;
                }
                object obj11 = tmProSpriteAsset1._spriteAsset;
                throw new NullReferenceException();
                L_1803bab1e:
                tmProSpriteAsset1._spriteAsset.hideFlags = HideFlags.DontSave;
                if (tmProSpriteAsset1._spriteAsset != null)
                {
                    goto L_1803bab20;
                }
                var obj12 = tmProSpriteAsset1._spriteAsset;
                throw new NullReferenceException();
                L_1803bab20:
                if (tmProSpriteAsset1._spriteAsset.spriteInfoList != null)
                {
                    TMP_SpriteAsset tmpSpriteAsset2 = tmProSpriteAsset1._spriteAsset;
                }
                else
                {
                    TMP_SpriteAsset tmpSpriteAsset3 = tmProSpriteAsset1._spriteAsset;
                    List<TMP_Sprite> list11 = new List<TMP_Sprite>();
                    tmpSpriteAsset3.spriteInfoList = list11;
                }
                List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0> list12 = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0>();
                tmProSpriteAsset1._sprites = list12;
                UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset2 = tmProSpriteAsset1;
                L_1803bab1b:
                this._spriteAsset = tmProSpriteAsset2;
                if (this._spriteAsset == null)
                {
                    UnityUITextMeshProGlyphHelper.ITMProSpriteAsset tmProSpriteAsset3 = this._spriteAsset;
                }
                else
                {
                    TMP_SpriteAsset tmpSpriteAsset4 = this._spriteAsset.GetSpriteAsset();
                    RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                    Type type1 = Type.GetTypeFromHandle(typeof(UnityUITextMeshProGlyphHelper).TypeHandle);
                    if (type1 == null)
                    {
                        var obj21 = typeof(UnityUITextMeshProGlyphHelper).TypeHandle;
                    }
                    else
                    {
                        string text1 = type1.Name;
                        string text2 = this.id.ToString();
                        string text3 = string.Concat(text1, " SpriteAsset ", text2);
                        if (tmpSpriteAsset4 != null)
                        {
                            tmpSpriteAsset4.name = text3;
                            string text4 = tmpSpriteAsset4.name;
                            RuntimeHelpers.RunClassConstructor(typeof(TMP_TextUtilities).TypeHandle);
                            int num3 = (int)sub_182155640(text4);
                            tmpSpriteAsset4.hashCode = num3;
                            uint num4 = this.id;
                            Material material1 = UnityUITextMeshProGlyphHelper.Asset.CreateMaterial(baseMaterial, num4);
                            this._material = material1;
                            if (this._spriteAsset == null)
                            {
                                return;
                            }
                            tmpSpriteAsset4.material = this._material;
                            if (this._material == null)
                            {
                                obj11 = this._material;
                            }
                            else
                            {
                                string text5 = this._material.name;
                                int num5 = (int)sub_182155640(text5);
                                tmpSpriteAsset4.materialHashCode = num5;
                                return;
                            }
                        }
                    }
                }
                L_1803bab21:
                L_1803bab1f:
                throw new NullReferenceException();
                L_1803bab1c:
                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset tmProSpriteAsset4 = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset();
                tmProSpriteAsset2 = tmProSpriteAsset4;
                goto L_1803bab1b;
            }
            // RVA: 0x3BA5F0 VA: 0x1803BA5F0
            public static Material CreateMaterial(Material baseMaterial, uint id)
            {
                Material material;
                if (baseMaterial != null) material = new Material(baseMaterial);
                else material = new Material(UnityUITextMeshProGlyphHelper.Asset.tmProShader);
                material.name = typeof(UnityUITextMeshProGlyphHelper).Name + " Material " + id.ToString();
                material.hideFlags = HideFlags.HideInHierarchy;
                return material;
            }
            // RVA: 0x3BA820 VA: 0x1803BA820
            public void Destroy()
            {
                if (this._spriteAsset != null)
                {
                    this._spriteAsset.Destroy();
                    this._spriteAsset = null;
                }
                Material material1 = this._material;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (material1 != null)
                {
                    Material material2 = this._material;
                    UnityEngine.Object.Destroy(material2);
                    this._material = null;
                }
            }
        }
[global::System.Serializable] 
        public partial struct TMProSpriteOptions : IEquatable<UnityUITextMeshProGlyphHelper.TMProSpriteOptions>
        {
            public float _scale; // 0x10
            public Vector2 _offsetSizeMultiplier; // 0x14
            public Vector2 _extraOffset; // 0x1c
            public float _xAdvanceWidthMultiplier; // 0x24
            public float _extraXAdvance; // 0x28
            public float scale
            {
                // RVA: 0x3C8B60 VA: 0x1803C8B60
                get
                {
                    return this._scale;
                }
                // RVA: 0x3C8CE0 VA: 0x1803C8CE0
                set
                {
                    this._scale = value;
                }
            }
            public Vector2 offsetSizeMultiplier
            {
                // RVA: 0x3C8B50 VA: 0x1803C8B50
                get
                {
                    return this._offsetSizeMultiplier;
                }
                // RVA: 0x3C8CD0 VA: 0x1803C8CD0
                set
                {
                    this._offsetSizeMultiplier = value;
                }
            }
            public Vector2 extraOffset
            {
                // RVA: 0x3C8B40 VA: 0x1803C8B40
                get
                {
                    return this._extraOffset;
                }
                // RVA: 0x3C8CC0 VA: 0x1803C8CC0
                set
                {
                    this._extraOffset = value;
                }
            }
            public float xAdvanceWidthMultiplier
            {
                // RVA: 0x3C7480 VA: 0x1803C7480
                get
                {
                    return this._xAdvanceWidthMultiplier;
                }
                // RVA: 0x3C74E0 VA: 0x1803C74E0
                set
                {
                    this._xAdvanceWidthMultiplier = value;
                }
            }
            public float extraXAdvance
            {
                // RVA: 0x3C7470 VA: 0x1803C7470
                get
                {
                    return this._extraXAdvance;
                }
                // RVA: 0x3C74D0 VA: 0x1803C74D0
                set
                {
                    this._extraXAdvance = value;
                }
            }
            public static UnityUITextMeshProGlyphHelper.TMProSpriteOptions Default
            {
                // RVA: 0x3C8B20 VA: 0x1803C8B20
                get
                {
                    UnityUITextMeshProGlyphHelper.TMProSpriteOptions __ret = default;
                    unsafe
                    {
                        ((long*)((byte*)__addr((&__ret)) + 0x14))[0] = 1065353216;
                        __ret._extraOffset.x = 0;
                        ((long*)((byte*)__addr((&__ret)) + 0x0))[0] = 1069547520;
                        __ret._offsetSizeMultiplier.y = 0.75f;
                        return __ret;
                    }
                }
            }
            // RVA: 0x3C88F0 VA: 0x1803C88F0 Slot: 0
            public override bool Equals(object obj)
            {
                if (!(obj is UnityUITextMeshProGlyphHelper.TMProSpriteOptions)) return false;
                UnityUITextMeshProGlyphHelper.TMProSpriteOptions other = (UnityUITextMeshProGlyphHelper.TMProSpriteOptions)obj;
                float offsetDx = other._offsetSizeMultiplier.x - this._offsetSizeMultiplier.x;
                float offsetDy = other._offsetSizeMultiplier.y - this._offsetSizeMultiplier.y;
                float extraDx = other._extraOffset.x - this._extraOffset.x;
                float extraDy = other._extraOffset.y - this._extraOffset.y;
                return this._scale == other._scale
                    && offsetDx * offsetDx + offsetDy * offsetDy < 1e-10f
                    && extraDx * extraDx + extraDy * extraDy < 1e-10f
                    && this._xAdvanceWidthMultiplier == other._xAdvanceWidthMultiplier
                    && this._extraXAdvance == other._extraXAdvance;
            }
            // RVA: 0x3C8A80 VA: 0x1803C8A80 Slot: 2
            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 29 + this._scale.GetHashCode();
                    hash = hash * 29 + (this._offsetSizeMultiplier.x.GetHashCode() ^ (this._offsetSizeMultiplier.y.GetHashCode() << 2));
                    hash = hash * 29 + (this._extraOffset.x.GetHashCode() ^ (this._extraOffset.y.GetHashCode() << 2));
                    hash = hash * 29 + this._xAdvanceWidthMultiplier.GetHashCode();
                    hash = hash * 29 + this._extraXAdvance.GetHashCode();
                    return hash;
                }
            }
            // RVA: 0x3C8A00 VA: 0x1803C8A00 Slot: 4
            public bool Equals(UnityUITextMeshProGlyphHelper.TMProSpriteOptions other)
            {
                float real1;
                if (float.IsNaN(other._scale) || float.IsNaN(this._scale))
                {
                    real1 = other._scale;
                    return false;
                }
                if (!(other._scale == this._scale || float.IsNaN(other._scale) || float.IsNaN(this._scale)))
                {
                    real1 = other._scale;
                    return false;
                }
                float real2 = (other._offsetSizeMultiplier.x - this._offsetSizeMultiplier.x) * (other._offsetSizeMultiplier.x - this._offsetSizeMultiplier.x);
                float real3 = (other._offsetSizeMultiplier.y - this._offsetSizeMultiplier.y) * (other._offsetSizeMultiplier.y - this._offsetSizeMultiplier.y) + real2;
                if (((9.9999994e-11f) > (real3)) == false)
                {
                    return false;
                }
                float real4 = (other._extraOffset.x - this._extraOffset.x) * (other._extraOffset.x - this._extraOffset.x);
                float real5 = (other._extraOffset.y - this._extraOffset.y) * (other._extraOffset.y - this._extraOffset.y) + real4;
                if (((9.9999994e-11f) > (real5)) == false)
                {
                    return false;
                }
                float real6 = other._xAdvanceWidthMultiplier;
                if (float.IsNaN(real6) || float.IsNaN(this._xAdvanceWidthMultiplier))
                {
                    return false;
                }
                if (!(other._xAdvanceWidthMultiplier == this._xAdvanceWidthMultiplier || float.IsNaN(other._xAdvanceWidthMultiplier) || float.IsNaN(this._xAdvanceWidthMultiplier)))
                {
                    return false;
                }
                if (float.IsNaN(other._extraXAdvance) || float.IsNaN(this._extraXAdvance))
                {
                    real1 = other._extraXAdvance;
                    return false;
                }
                if (!(other._extraXAdvance == this._extraXAdvance || float.IsNaN(other._extraXAdvance) || float.IsNaN(this._extraXAdvance)))
                {
                    real1 = other._extraXAdvance;
                    return false;
                }
                return true;
            }
            // RVA: 0x3C8B70 VA: 0x1803C8B70
            public static bool op_Equality(UnityUITextMeshProGlyphHelper.TMProSpriteOptions a, UnityUITextMeshProGlyphHelper.TMProSpriteOptions b)
            {
                float real1;
                if (float.IsNaN(a._scale) || float.IsNaN(b._scale))
                {
                    real1 = a._scale;
                    return false;
                }
                if (!(a._scale == b._scale || float.IsNaN(a._scale) || float.IsNaN(b._scale)))
                {
                    real1 = a._scale;
                    return false;
                }
                float real2 = (a._offsetSizeMultiplier.x - b._offsetSizeMultiplier.x) * (a._offsetSizeMultiplier.x - b._offsetSizeMultiplier.x);
                float real3 = (a._offsetSizeMultiplier.y - b._offsetSizeMultiplier.y) * (a._offsetSizeMultiplier.y - b._offsetSizeMultiplier.y) + (a._offsetSizeMultiplier.x - b._offsetSizeMultiplier.x) * (a._offsetSizeMultiplier.x - b._offsetSizeMultiplier.x);
                if (((9.9999994e-11f) > ((a._offsetSizeMultiplier.y - b._offsetSizeMultiplier.y) * (a._offsetSizeMultiplier.y - b._offsetSizeMultiplier.y) + real2)) == false)
                {
                    return false;
                }
                float real4 = (a._extraOffset.x - b._extraOffset.x) * (a._extraOffset.x - b._extraOffset.x);
                float real5 = (a._extraOffset.y - b._extraOffset.y) * (a._extraOffset.y - b._extraOffset.y) + real4;
                if (((9.9999994e-11f) > (real5)) == false)
                {
                    return false;
                }
                float real6 = a._xAdvanceWidthMultiplier;
                if (float.IsNaN(real6) || float.IsNaN(b._xAdvanceWidthMultiplier))
                {
                    return false;
                }
                if (!(a._xAdvanceWidthMultiplier == b._xAdvanceWidthMultiplier || float.IsNaN(a._xAdvanceWidthMultiplier) || float.IsNaN(b._xAdvanceWidthMultiplier)))
                {
                    return false;
                }
                if (float.IsNaN(a._extraXAdvance) || float.IsNaN(b._extraXAdvance))
                {
                    real1 = a._extraXAdvance;
                    return false;
                }
                if (!(a._extraXAdvance == b._extraXAdvance || float.IsNaN(a._extraXAdvance) || float.IsNaN(b._extraXAdvance)))
                {
                    real1 = a._extraXAdvance;
                    return false;
                }
                return true;
            }
            // RVA: 0x3C8BF0 VA: 0x1803C8BF0
            public static bool op_Inequality(UnityUITextMeshProGlyphHelper.TMProSpriteOptions a, UnityUITextMeshProGlyphHelper.TMProSpriteOptions b)
            {
                if (a._scale != b._scale) return true;
                float offsetDx = a._offsetSizeMultiplier.x - b._offsetSizeMultiplier.x;
                float offsetDy = a._offsetSizeMultiplier.y - b._offsetSizeMultiplier.y;
                if (!(offsetDx * offsetDx + offsetDy * offsetDy < 1e-10f)) return true;
                float extraDx = a._extraOffset.x - b._extraOffset.x;
                float extraDy = a._extraOffset.y - b._extraOffset.y;
                if (!(extraDx * extraDx + extraDy * extraDy < 1e-10f)) return true;
                if (a._xAdvanceWidthMultiplier != b._xAdvanceWidthMultiplier) return true;
                if (a._extraXAdvance != b._extraXAdvance) return true;
                return false;
            }
        }
[global::System.Serializable] 
        public partial struct SpriteMaterialProperties
        {
            public Color _color; // 0x10
            public Color color
            {
                // RVA: 0x3C84D0 VA: 0x1803C84D0
                get
                {
                    Color __ret = default;
                    __ret = this._color;
                    return __ret;
                }
                // RVA: 0x3C84E0 VA: 0x1803C84E0
                set
                {
                    this._color = value;
                }
            }
            public static UnityUITextMeshProGlyphHelper.SpriteMaterialProperties Default
            {
                // RVA: 0x3C84A0 VA: 0x1803C84A0
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.SpriteMaterialProperties.get_Default"); return default; }
            }
        }

        public partial interface ITMProSprite
        {
            uint id { get; set; }
            float width { get; set; }
            float height { get; set; }
            float xOffset { get; set; }
            float yOffset { get; set; }
            float xAdvance { get; set; }
            Vector2 position { get; set; }
            Vector2 pivot { get; set; }
            float scale { get; set; }
            string name { get; set; }
            uint unicode { get; set; }
            int hashCode { get; set; }
            Sprite sprite { get; set; }
        }

        public partial interface ITMProSpriteAsset
        {
            int spriteCount { get; }
            Texture spriteSheet { get; set; }
            TMP_SpriteAsset GetSpriteAsset();
            UnityUITextMeshProGlyphHelper.ITMProSprite GetSprite(int index);
            void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite);
            bool Contains(string spriteName);
            void Clear();
            void UpdateLookupTables();
            void Destroy();
        }

        public static partial class TMProAssetVersionHelper
        {
            public static bool _isVersionSupportedChecked; // static @0x0
            // RVA: 0x3C84F0 VA: 0x1803C84F0
            public static bool CheckVersionSupported()
            {
                bool flag1 = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported();
                if (!(UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked))
                {
                    UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked = true;
                }
                return flag1;
            }
            // RVA: 0x3C8720 VA: 0x1803C8720
            public static UnityUITextMeshProGlyphHelper.ITMProSprite CreateSprite()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper.CreateSprite()"); return default; }
            // RVA: 0x3C8540 VA: 0x1803C8540
            public static UnityUITextMeshProGlyphHelper.ITMProSpriteAsset CreateSpriteAsset()
            {
                bool flag1 = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported();
                if (!(UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked))
                {
                    UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked = true;
                }
                if (!flag1)
                {
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset tmProSpriteAsset1 = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset();
                    TMP_SpriteAsset tmpSpriteAsset1 = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                    tmProSpriteAsset1._spriteAsset = tmpSpriteAsset1;
                    if (tmProSpriteAsset1._spriteAsset == null)
                    {
                        TMP_SpriteAsset tmpSpriteAsset2 = tmProSpriteAsset1._spriteAsset;
                    }
                    else
                    {
                        tmProSpriteAsset1._spriteAsset.hideFlags = HideFlags.DontSave;
                        if (tmProSpriteAsset1._spriteAsset == null)
                        {
                            TMP_SpriteAsset tmpSpriteAsset3 = tmProSpriteAsset1._spriteAsset;
                        }
                        else
                        {
                            if (tmProSpriteAsset1._spriteAsset.spriteInfoList != null)
                            {
                                TMP_SpriteAsset tmpSpriteAsset4 = tmProSpriteAsset1._spriteAsset;
                            }
                            else
                            {
                                TMP_SpriteAsset tmpSpriteAsset5 = tmProSpriteAsset1._spriteAsset;
                                List<TMP_Sprite> list11 = new List<TMP_Sprite>();
                                tmpSpriteAsset5.spriteInfoList = list11;
                            }
                            List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0> list12 = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0>();
                            tmProSpriteAsset1._sprites = list12;
                            return tmProSpriteAsset1;
                        }
                    }
                    throw new NullReferenceException();
                }
                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset tmProSpriteAsset2 = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset();
                return tmProSpriteAsset2;
            }
        }

        public partial class TMProSprite_AssetV1_0_0 : UnityUITextMeshProGlyphHelper.ITMProSprite
        {
            public TMP_Sprite spriteInfo; // 0x10
            public uint id
            {
                // RVA: 0x3C8DA0 VA: 0x1803C8DA0
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = this.spriteInfo.id;
                    return unchecked((uint)(num1));
                }
                // RVA: 0x3C8F50 VA: 0x1803C8F50
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.id = unchecked((int)(value));
                }
            }
            public float width
            {
                // RVA: 0x3C8E90 VA: 0x1803C8E90
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.width;
                }
                // RVA: 0x3C9070 VA: 0x1803C9070
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.width = value;
                }
            }
            public float height
            {
                // RVA: 0x3C8D80 VA: 0x1803C8D80
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.height;
                }
                // RVA: 0x3C8F30 VA: 0x1803C8F30
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.height = value;
                }
            }
            public float xOffset
            {
                // RVA: 0x3C8ED0 VA: 0x1803C8ED0
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.xOffset;
                }
                // RVA: 0x3C90B0 VA: 0x1803C90B0
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.xOffset = value;
                }
            }
            public float yOffset
            {
                // RVA: 0x3C8EF0 VA: 0x1803C8EF0
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.yOffset;
                }
                // RVA: 0x3C90D0 VA: 0x1803C90D0
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.yOffset = value;
                }
            }
            public float xAdvance
            {
                // RVA: 0x3C8EB0 VA: 0x1803C8EB0
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.xAdvance;
                }
                // RVA: 0x3C9090 VA: 0x1803C9090
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.xAdvance = value;
                }
            }
            public Vector2 position
            {
                // RVA: 0x3C8E00 VA: 0x1803C8E00
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.get_position"); return default; }
                // RVA: 0x3C8FD0 VA: 0x1803C8FD0
                set
                {
                    Vector2 vector21 = value;
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.x = value.x;
                    float real1 = vector21.y;
                    this.spriteInfo.y = real1;
                }
            }
            public Vector2 pivot
            {
                // RVA: 0x3C8DE0 VA: 0x1803C8DE0
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.pivot;
                }
                // RVA: 0x3C8FA0 VA: 0x1803C8FA0
                set
                {
                    unsafe
                    {
                        Vector2 vector21 = value;
                        if (this.spriteInfo == null)
                        {
                            throw new NullReferenceException();
                        }
                        TMP_Sprite tmpSprite1 = this.spriteInfo;
                        ((float*)((byte*)__addr(this.spriteInfo) + 0x4c))[0] = vector21.y;
                        tmpSprite1.pivot = value;
                        return;
                    }
                }
            }
            public float scale
            {
                // RVA: 0x3C8E30 VA: 0x1803C8E30
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.scale;
                }
                // RVA: 0x3C9000 VA: 0x1803C9000
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.scale = value;
                }
            }
            public string name
            {
                // RVA: 0x3C8DC0 VA: 0x1803C8DC0
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.name;
                }
                // RVA: 0x3C8F70 VA: 0x1803C8F70
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.name = value;
                }
            }
            public uint unicode
            {
                // RVA: 0x3C8E70 VA: 0x1803C8E70
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = this.spriteInfo.unicode;
                    return unchecked((uint)(num1));
                }
                // RVA: 0x3C9050 VA: 0x1803C9050
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.unicode = unchecked((int)(value));
                }
            }
            public int hashCode
            {
                // RVA: 0x3C8D60 VA: 0x1803C8D60
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = this.spriteInfo.hashCode;
                    return num1;
                }
                // RVA: 0x3C8F10 VA: 0x1803C8F10
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.spriteInfo.hashCode = value;
                }
            }
            public Sprite sprite
            {
                // RVA: 0x3C8E50 VA: 0x1803C8E50
                get
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    return this.spriteInfo.sprite;
                }
                // RVA: 0x3C9020 VA: 0x1803C9020
                set
                {
                    if (this.spriteInfo == null)
                    {
                        throw new NullReferenceException();
                    }
                    TMP_Sprite tmpSprite1 = this.spriteInfo;
                    this.spriteInfo.sprite = value;
                }
            }
            // RVA: 0x3C8CF0 VA: 0x1803C8CF0
            public TMProSprite_AssetV1_0_0() : base()
            {
                this.spriteInfo = new TMP_Sprite();
            }

            public partial class TMPro_SpriteAsset : UnityUITextMeshProGlyphHelper.ITMProSpriteAsset
            {
                [global::System.NonSerialized] public TMP_SpriteAsset _spriteAsset; // 0x10
                [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0> _sprites; // 0x18
                public int spriteCount
                {
                    // RVA: 0x3CAF20 VA: 0x1803CAF20
                    get
                    {
                        if (this._sprites == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num1 = global::WebPort.Raw.L(this._sprites)._size;
                        return num1;
                    }
                }
                public Texture spriteSheet
                {
                    // RVA: 0x3CAF60 VA: 0x1803CAF60
                    get
                    {
                        if (this._spriteAsset == null)
                        {
                            throw new NullReferenceException();
                        }
                        return this._spriteAsset.spriteSheet;
                    }
                    // RVA: 0x3CAFD0 VA: 0x1803CAFD0
                    set
                    {
                        if (this._spriteAsset == null)
                        {
                            throw new NullReferenceException();
                        }
                        this._spriteAsset.spriteSheet = value;
                    }
                }
                // RVA: 0x3CADB0 VA: 0x1803CADB0
                public TMPro_SpriteAsset() : base()
                {
                    TMP_SpriteAsset tmpSpriteAsset1 = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                    this._spriteAsset = tmpSpriteAsset1;
                    if (this._spriteAsset == null)
                    {
                        TMP_SpriteAsset tmpSpriteAsset2 = this._spriteAsset;
                    }
                    else
                    {
                        this._spriteAsset.hideFlags = HideFlags.DontSave;
                        if (this._spriteAsset == null)
                        {
                            TMP_SpriteAsset tmpSpriteAsset3 = this._spriteAsset;
                        }
                        else
                        {
                            if (this._spriteAsset.spriteInfoList != null)
                            {
                                TMP_SpriteAsset tmpSpriteAsset4 = this._spriteAsset;
                            }
                            else
                            {
                                TMP_SpriteAsset tmpSpriteAsset5 = this._spriteAsset;
                                List<TMP_Sprite> list11 = new List<TMP_Sprite>();
                                tmpSpriteAsset5.spriteInfoList = list11;
                            }
                            List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0> list12 = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0>();
                            this._sprites = list12;
                            return;
                        }
                    }
                    throw new NullReferenceException();
                }
                // RVA: 0x3A1E20 VA: 0x1803A1E20 Slot: 7
                public TMP_SpriteAsset GetSpriteAsset()
                {
                    return this._spriteAsset;
                }
                // RVA: 0x3CA7F0 VA: 0x1803CA7F0 Slot: 8
                public UnityUITextMeshProGlyphHelper.ITMProSprite GetSprite(int index)
                {
                    if (this._sprites == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(index)) >= unchecked((uint)(global::WebPort.Raw.L(this._sprites)._size)))
                    {
                        return null;
                    }
                    return this._sprites[index];
                }
                // RVA: 0x3CA120 VA: 0x1803CA120 Slot: 9
                public void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset.AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite)"); }
                // RVA: 0x3CA3C0 VA: 0x1803CA3C0 Slot: 11
                public void Clear()
                {
                    object obj1;
                    if (this._spriteAsset == null)
                    {
                        obj1 = this._spriteAsset;
                    }
                    else
                    {
                        List<TMP_Sprite> list11 = this._spriteAsset.spriteInfoList;
                        if (list11 != null)
                        {
                            int num1 = global::WebPort.Raw.L(list11)._size;
                            global::WebPort.Raw.L(list11)._version += 1;
                            global::WebPort.Raw.L(list11)._size = 0;
                            if (!(num1 <= 0))
                            {
                                Array.Clear(global::WebPort.Raw.L(list11)._items, 0, num1);
                            }
                            if (this._sprites == null)
                            {
                                obj1 = this._sprites;
                            }
                            else
                            {
                                int num2 = global::WebPort.Raw.L(this._sprites)._size;
                                global::WebPort.Raw.L(this._sprites)._version += 1;
                                global::WebPort.Raw.L(this._sprites)._size = 0;
                                if (num2 <= 0)
                                {
                                    return;
                                }
                                Array.Clear(global::WebPort.Raw.L(this._sprites)._items, 0, num2); return;
                            }
                        }
                    }
                    throw new NullReferenceException();
                }
                // RVA: 0x3CA570 VA: 0x1803CA570 Slot: 10
                public bool Contains(string spriteName)
                {
                    if (this._sprites == null)
                    {
                        var obj7 = this._sprites;
                    }
                    else
                    {
                        int num2;
                        int num1 = global::WebPort.Raw.L(this._sprites)._size;
                        if (num1 <= 0)
                        {
                            num2 = 0;
                            return unchecked((byte)(num2)) != 0;
                        }
                        int num3 = 0;
                        while (true)
                        {
                            object obj8;
                            if (this._sprites == null)
                            {
                                obj8 = this._sprites;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0 tmProSpriteAssetV1001 = this._sprites[num3];
                            if (tmProSpriteAssetV1001 == null)
                            {
                                break;
                            }
                            if (tmProSpriteAssetV1001.spriteInfo == null)
                            {
                                obj8 = tmProSpriteAssetV1001.spriteInfo;
                                break;
                            }
                            if (string.Equals(tmProSpriteAssetV1001.spriteInfo.name, spriteName, StringComparison.Ordinal))
                            {
                                num2 = 1;
                                return unchecked((byte)(num2)) != 0;
                            }
                            if (!(num3 + 1 < num1))
                            {
                                num2 = 0;
                                return unchecked((byte)(num2)) != 0;
                            }
                            num3 += 1;
                        }
                    }
                    throw new NullReferenceException();
                }
                // RVA: 0x3CA890 VA: 0x1803CA890 Slot: 12
                public void UpdateLookupTables()
                {
                    if (this._spriteAsset == null)
                    {
                        throw new NullReferenceException();
                    }
                    this._spriteAsset.UpdateLookupTables(); return;
                }
                // RVA: 0x3CA6D0 VA: 0x1803CA6D0 Slot: 13
                public void Destroy()
                {
                    TMP_SpriteAsset tmpSpriteAsset1 = this._spriteAsset;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(tmpSpriteAsset1 == null))
                    {
                        TMP_SpriteAsset tmpSpriteAsset2 = this._spriteAsset;
                        UnityEngine.Object.Destroy(tmpSpriteAsset2);
                        this._spriteAsset = null;
                    }
                }
            }
        }

        public partial class TMProSprite_AssetV1_1_0 : UnityUITextMeshProGlyphHelper.ITMProSprite
        {
            [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph _spriteGlyph; // 0x10
            [global::System.NonSerialized] public UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter _spriteCharacter; // 0x18
            public static Nullable<bool> s_isVersionSupported; // static @0x0
            public UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph spriteGlyph
            {
                // RVA: 0x3A1E20 VA: 0x1803A1E20
                get
                {
                    return this._spriteGlyph;
                }
            }
            public UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter spriteCharacter
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this._spriteCharacter;
                }
            }
            public uint id
            {
                // RVA: 0x3C9390 VA: 0x1803C9390
                get
                {
                    if (this._spriteGlyph == null)
                    {
                        var obj1 = this._spriteGlyph;
                    }
                    else
                    {
                        Glyph glyph1 = this._spriteGlyph._source;
                        if (glyph1 != null)
                        {
                            return glyph1.index; /* tail */
                        }
                    }
                    throw new NullReferenceException();
                }
                // RVA: 0x3C98F0 VA: 0x1803C98F0
                set
                {
                    if (this._spriteGlyph == null)
                    {
                        var obj3 = this._spriteGlyph;
                    }
                    else
                    {
                        Glyph glyph1 = this._spriteGlyph._source;
                        if (glyph1 != null)
                        {
                            glyph1.index = value;
                            if (this._spriteCharacter == null)
                            {
                                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter tmProSpriteCharacter1 = this._spriteCharacter;
                            }
                            else
                            {
                                PropertyInfo propertyInfo1 = this._spriteCharacter._glyphIndex;
                                uint num1 = value;
                                object obj9 = (object)(num1);
                                if (propertyInfo1 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                object obj10 = this._spriteCharacter._source;
                                propertyInfo1.SetValue(this._spriteCharacter._source, obj9);
                                return;
                            }
                        }
                    }
                    throw new NullReferenceException();
                }
            }
            public float width
            {
                // RVA: 0x3C9620 VA: 0x1803C9620
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_width"); return default; }
                // RVA: 0x3C9BA0 VA: 0x1803C9BA0
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.set_width"); }
            }
            public float height
            {
                // RVA: 0x3C9330 VA: 0x1803C9330
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_height"); return default; }
                // RVA: 0x3C97A0 VA: 0x1803C97A0
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.set_height"); }
            }
            public float xOffset
            {
                // RVA: 0x3C96E0 VA: 0x1803C96E0
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_xOffset"); return default; }
                // RVA: 0x3C9D90 VA: 0x1803C9D90
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.set_xOffset"); }
            }
            public float yOffset
            {
                // RVA: 0x3C9740 VA: 0x1803C9740
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_yOffset"); return default; }
                // RVA: 0x3C9E30 VA: 0x1803C9E30
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.set_yOffset"); }
            }
            public float xAdvance
            {
                // RVA: 0x3C9680 VA: 0x1803C9680
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_xAdvance"); return default; }
                // RVA: 0x3C9CF0 VA: 0x1803C9CF0
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.set_xAdvance"); }
            }
            public Vector2 position
            {
                // RVA: 0x3C9420 VA: 0x1803C9420
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_position"); return default; }
                // RVA: 0x3C99B0 VA: 0x1803C99B0
                set
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.set_position"); }
            }
            public Vector2 pivot
            {
                // RVA: 0x384720 VA: 0x180384720
                get
                {
                    return default;
                }
                // RVA: 0x3321E0 VA: 0x1803321E0
                set
                {
                }
            }
            public float scale
            {
                // RVA: 0x3C94E0 VA: 0x1803C94E0
                get
                {
                    unsafe
                    {
                        UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter tmProSpriteCharacter1;
                        if (this._spriteCharacter == null)
                        {
                            tmProSpriteCharacter1 = this._spriteCharacter;
                        }
                        else
                        {
                            PropertyInfo propertyInfo1 = this._spriteCharacter._scale;
                            if (propertyInfo1 == null)
                            {
                                tmProSpriteCharacter1 = this._spriteCharacter;
                            }
                            else
                            {
                                object obj3 = propertyInfo1.GetValue(this._spriteCharacter._source);
                                if (obj3 != null)
                                {
                                    if (!(obj3 is float))
                                    {
                                        throw new InvalidCastException();
                                    }
                                    float obj4 = (float)obj3;
                                    return obj4;
                                }
                            }
                        }
                        throw new NullReferenceException();
                    }
                }
                // RVA: 0x3C9A90 VA: 0x1803C9A90
                set
                {
                    if (this._spriteCharacter == null)
                    {
                        throw new NullReferenceException();
                    }
                    PropertyInfo propertyInfo1 = this._spriteCharacter._scale;
                    float real1 = value;
                    object obj6 = (object)(real1);
                    if (propertyInfo1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    object obj7 = this._spriteCharacter._source;
                    propertyInfo1.SetValue(this._spriteCharacter._source, obj6);
                }
            }
            public string name
            {
                // RVA: 0x3C93C0 VA: 0x1803C93C0
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_name"); return default; }
                // RVA: 0x3C9980 VA: 0x1803C9980
                set
                {
                    if (this._spriteCharacter != null)
                    {
                        PropertyInfo propertyInfo1 = this._spriteCharacter._name;
                        if (propertyInfo1 != null)
                        {
                            propertyInfo1.SetValue(this._spriteCharacter._source, value); return;
                        }
                    }
                    throw new NullReferenceException();
                }
            }
            public uint unicode
            {
                // RVA: 0x3C95C0 VA: 0x1803C95C0
                get
                {
                    unsafe
                    {
                        UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter tmProSpriteCharacter1;
                        if (this._spriteCharacter == null)
                        {
                            tmProSpriteCharacter1 = this._spriteCharacter;
                        }
                        else
                        {
                            PropertyInfo propertyInfo1 = this._spriteCharacter._unicode;
                            if (propertyInfo1 == null)
                            {
                                tmProSpriteCharacter1 = this._spriteCharacter;
                            }
                            else
                            {
                                object obj3 = propertyInfo1.GetValue(this._spriteCharacter._source);
                                if (obj3 != null)
                                {
                                    if (!(obj3 is uint))
                                    {
                                        throw new InvalidCastException();
                                    }
                                    uint obj4 = (uint)obj3;
                                    return unchecked((uint)(((int)obj4)));
                                }
                            }
                        }
                        throw new NullReferenceException();
                    }
                }
                // RVA: 0x3C9B30 VA: 0x1803C9B30
                set
                {
                    if (this._spriteCharacter == null)
                    {
                        throw new NullReferenceException();
                    }
                    PropertyInfo propertyInfo1 = this._spriteCharacter._unicode;
                    int num1 = ((unchecked((int)(value)) != 0) ? unchecked((int)(value)) : 65534);
                    object obj6 = (object)(unchecked((uint)(((unchecked((int)(value)) != 0) ? unchecked((int)(value)) : 65534))));
                    if (propertyInfo1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    object obj7 = this._spriteCharacter._source;
                    propertyInfo1.SetValue(this._spriteCharacter._source, obj6);
                }
            }
            public int hashCode
            {
                // RVA: 0x384720 VA: 0x180384720
                get
                {
                    return 0;
                }
                // RVA: 0x3321E0 VA: 0x1803321E0
                set
                {
                }
            }
            public Sprite sprite
            {
                // RVA: 0x3C9540 VA: 0x1803C9540
                get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.get_sprite"); return default; }
                // RVA: 0x3C9B00 VA: 0x1803C9B00
                set
                {
                    if (this._spriteGlyph != null)
                    {
                        FieldInfo fieldInfo1 = this._spriteGlyph._sprite;
                        if (fieldInfo1 != null)
                        {
                            fieldInfo1.SetValue(this._spriteGlyph._source, value); return;
                        }
                    }
                    throw new NullReferenceException();
                }
            }
            // RVA: 0x3C9260 VA: 0x1803C9260
            public TMProSprite_AssetV1_1_0() : base()
            {
                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph tmProSpriteGlyph1 = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph();
                this._spriteGlyph = tmProSpriteGlyph1;
                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter tmProSpriteCharacter1 = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter();
                this._spriteCharacter = tmProSpriteCharacter1;
                if (this._spriteGlyph != null)
                {
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter tmProSpriteCharacter2;
                    if (this._spriteCharacter == null)
                    {
                        tmProSpriteCharacter2 = this._spriteCharacter;
                    }
                    else
                    {
                        PropertyInfo propertyInfo1 = this._spriteCharacter._glyph;
                        if (propertyInfo1 == null)
                        {
                            tmProSpriteCharacter2 = this._spriteCharacter;
                        }
                        else
                        {
                            propertyInfo1.SetValue(this._spriteCharacter._source, this._spriteGlyph._source); return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3C90F0 VA: 0x1803C90F0
            public static bool CheckVersionSupported()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported()"); return default; }

            public partial class TMPro_SpriteCharacter
            {
                public const string typeFullName = "TMPro.TMP_SpriteCharacter";
                [global::System.NonSerialized] public object _source; // 0x10
                [global::System.NonSerialized] public PropertyInfo _glyph; // 0x18
                [global::System.NonSerialized] public PropertyInfo _unicode; // 0x20
                [global::System.NonSerialized] public PropertyInfo _name; // 0x28
                [global::System.NonSerialized] public PropertyInfo _scale; // 0x30
                [global::System.NonSerialized] public PropertyInfo _glyphIndex; // 0x38
                public static Type s_type; // static @0x0
                public object source
                {
                    // RVA: 0x3A1E20 VA: 0x1803A1E20
                    get
                    {
                        return this._source;
                    }
                }
                public Glyph glyph
                {
                    // RVA: 0x3CB7A0 VA: 0x1803CB7A0
                    get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.get_glyph"); return default; }
                    // RVA: 0x3CB990 VA: 0x1803CB990
                    set
                    {
                        if (this._glyph == null)
                        {
                            throw new NullReferenceException();
                        }
                        this._glyph.SetValue(this._source, value); return;
                    }
                }
                public uint unicode
                {
                    // RVA: 0x3CB8E0 VA: 0x1803CB8E0
                    get
                    {
                        unsafe
                        {
                            if (this._unicode == null)
                            {
                                var obj1 = this._unicode;
                            }
                            else
                            {
                                object obj2 = this._unicode.GetValue(this._source);
                                if (obj2 != null)
                                {
                                    if (!(obj2 is uint))
                                    {
                                        throw new InvalidCastException();
                                    }
                                    uint obj3 = (uint)obj2;
                                    return unchecked((uint)(((int)obj3)));
                                }
                            }
                            throw new NullReferenceException();
                        }
                    }
                    // RVA: 0x3CBA40 VA: 0x1803CBA40
                    set
                    {
                        int num1 = ((unchecked((int)(value)) != 0) ? unchecked((int)(value)) : 65534);
                        object obj3 = (object)(unchecked((uint)(((unchecked((int)(value)) != 0) ? unchecked((int)(value)) : 65534))));
                        if (this._unicode == null)
                        {
                            throw new NullReferenceException();
                        }
                        PropertyInfo propertyInfo1 = this._unicode;
                        object obj5 = this._source;
                        this._unicode.SetValue(this._source, obj3);
                    }
                }
                public string name
                {
                    // RVA: 0x3CB830 VA: 0x1803CB830
                    get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.get_name"); return default; }
                    // RVA: 0x3CB9C0 VA: 0x1803CB9C0
                    set
                    {
                        if (this._name == null)
                        {
                            throw new NullReferenceException();
                        }
                        this._name.SetValue(this._source, value); return;
                    }
                }
                public float scale
                {
                    // RVA: 0x3CB880 VA: 0x1803CB880
                    get
                    {
                        unsafe
                        {
                            if (this._scale == null)
                            {
                                var obj1 = this._scale;
                            }
                            else
                            {
                                object obj2 = this._scale.GetValue(this._source);
                                if (obj2 != null)
                                {
                                    if (!(obj2 is float))
                                    {
                                        throw new InvalidCastException();
                                    }
                                    float obj3 = (float)obj2;
                                    return obj3;
                                }
                            }
                            throw new NullReferenceException();
                        }
                    }
                    // RVA: 0x3CB9F0 VA: 0x1803CB9F0
                    set
                    {
                        float real1 = value;
                        object obj3 = (object)(real1);
                        if (this._scale == null)
                        {
                            throw new NullReferenceException();
                        }
                        PropertyInfo propertyInfo1 = this._scale;
                        object obj5 = this._source;
                        this._scale.SetValue(this._source, obj3);
                    }
                }
                public uint glyphIndex
                {
                    // RVA: 0x3CB740 VA: 0x1803CB740
                    get
                    {
                        unsafe
                        {
                            if (this._glyphIndex == null)
                            {
                                var obj1 = this._glyphIndex;
                            }
                            else
                            {
                                object obj2 = this._glyphIndex.GetValue(this._source);
                                if (obj2 != null)
                                {
                                    if (!(obj2 is uint))
                                    {
                                        throw new InvalidCastException();
                                    }
                                    uint obj3 = (uint)obj2;
                                    return unchecked((uint)(((int)obj3)));
                                }
                            }
                            throw new NullReferenceException();
                        }
                    }
                    // RVA: 0x3CB940 VA: 0x1803CB940
                    set
                    {
                        uint num1 = value;
                        object obj3 = (object)(num1);
                        if (this._glyphIndex == null)
                        {
                            throw new NullReferenceException();
                        }
                        PropertyInfo propertyInfo1 = this._glyphIndex;
                        object obj5 = this._source;
                        this._glyphIndex.SetValue(this._source, obj3);
                    }
                }
                // RVA: 0x3CB1C0 VA: 0x1803CB1C0
                public TMPro_SpriteCharacter() : base()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter..ctor()"); }
                // RVA: 0x3CB000 VA: 0x1803CB000
                public static Type GetReflectedType()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.GetReflectedType()"); return default; }
            }

            public partial class TMPro_SpriteGlyph
            {
                public const string typeFullName = "TMPro.TMP_SpriteGlyph";
                [global::System.NonSerialized] public Glyph _source; // 0x10
                [global::System.NonSerialized] public FieldInfo _sprite; // 0x18
                public static Type s_type; // static @0x0
                public Glyph source
                {
                    // RVA: 0x3A1E20 VA: 0x1803A1E20
                    get
                    {
                        return this._source;
                    }
                }
                public Sprite sprite
                {
                    // RVA: 0x3CC0A0 VA: 0x1803CC0A0
                    get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.get_sprite"); return default; }
                    // RVA: 0x3CC120 VA: 0x1803CC120
                    set
                    {
                        if (this._sprite == null)
                        {
                            throw new NullReferenceException();
                        }
                        this._sprite.SetValue(this._source, value); return;
                    }
                }
                // RVA: 0x3CBCA0 VA: 0x1803CBCA0
                public TMPro_SpriteGlyph() : base()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph..ctor()"); }
                // RVA: 0x3CBAA0 VA: 0x1803CBAA0
                public static Type GetReflectedType()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.GetReflectedType()"); return default; }
                // RVA: 0x3CBC60 VA: 0x1803CBC60
                public static void Initialize(Glyph glyph)
                {
                    if (glyph == null)
                    {
                        throw new NullReferenceException();
                    }
                    glyph.scale = 1.0f;
                    glyph.atlasIndex = 0; return;
                }
            }

            public partial class TMPro_SpriteAsset : UnityUITextMeshProGlyphHelper.ITMProSpriteAsset
            {
                [global::System.NonSerialized] public PropertyInfo _spriteCharacterTable; // 0x10
                [global::System.NonSerialized] public PropertyInfo _spriteGlyphTable; // 0x18
                [global::System.NonSerialized] public IList _spriteCharacterTableList; // 0x20
                [global::System.NonSerialized] public IList _spriteGlyphTableList; // 0x28
                [global::System.NonSerialized] public List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0> _sprites; // 0x30
                [global::System.NonSerialized] public TMP_SpriteAsset _spriteAsset; // 0x38
                public int spriteCount
                {
                    // RVA: 0x3CAEE0 VA: 0x1803CAEE0
                    get
                    {
                        if (this._sprites == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num1 = global::WebPort.Raw.L(this._sprites)._size;
                        return num1;
                    }
                }
                public Texture spriteSheet
                {
                    // RVA: 0x3CAF80 VA: 0x1803CAF80
                    get
                    {
                        if (this._spriteAsset == null)
                        {
                            throw new NullReferenceException();
                        }
                        return this._spriteAsset.spriteSheet;
                    }
                    // RVA: 0x3CAFA0 VA: 0x1803CAFA0
                    set
                    {
                        if (this._spriteAsset == null)
                        {
                            throw new NullReferenceException();
                        }
                        this._spriteAsset.spriteSheet = value;
                    }
                }
                // RVA: 0x3CA8B0 VA: 0x1803CA8B0
                public TMPro_SpriteAsset() : base()
                {
                    object obj8;
                    TMP_SpriteAsset tmpSpriteAsset1 = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                    this._spriteAsset = tmpSpriteAsset1;
                    if (this._spriteAsset == null)
                    {
                        obj8 = this._spriteAsset;
                    }
                    else
                    {
                        this._spriteAsset.hideFlags = HideFlags.DontSave;
                        RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                        Type type1 = Type.GetTypeFromHandle(typeof(TMP_SpriteAsset).TypeHandle);
                        if ((bool)sub_1805b65e0(type1, 0))
                        {
                            ArgumentNullException argumentNullException1 = new ArgumentNullException("type");
                            throw argumentNullException1;
                        }
                        if (type1 == null)
                        {
                            var obj11 = typeof(TMP_SpriteAsset).TypeHandle;
                        }
                        else
                        {
                            PropertyInfo propertyInfo1 = type1.GetProperty("version", (BindingFlags)(20));
                            if ((bool)(ReferenceEquals(propertyInfo1, null)))
                            {
                                ArgumentNullException argumentNullException2 = new ArgumentNullException("version");
                                throw argumentNullException2;
                            }
                            if (propertyInfo1 != null)
                            {
                                propertyInfo1.SetValue(this._spriteAsset, "1.1.0");
                                PropertyInfo propertyInfo2 = type1.GetProperty("spriteCharacterTable", (BindingFlags)(20));
                                this._spriteCharacterTable = propertyInfo2;
                                if ((bool)(ReferenceEquals(this._spriteCharacterTable, null)))
                                {
                                    ArgumentNullException argumentNullException3 = new ArgumentNullException("spriteCharacterTable");
                                    throw argumentNullException3;
                                }
                                PropertyInfo propertyInfo3 = this._spriteCharacterTable;
                                if (propertyInfo3 != null)
                                {
                                    object obj17 = propertyInfo3.GetValue(this._spriteAsset);
                                    if (obj17 != null)
                                    {
                                        IList list = obj17 as IList;
                                        if (list == null)
                                        {
                                            throw new InvalidCastException();
                                        }
                                        this._spriteCharacterTableList = list;
                                        IList list1 = obj17 as IList;
                                        if (list1 == null)
                                        {
                                            throw new InvalidCastException();
                                        }
                                    }
                                    else
                                    {
                                        this._spriteCharacterTableList = null;
                                    }
                                    if (this._spriteCharacterTableList == null)
                                    {
                                        ArgumentNullException argumentNullException4 = new ArgumentNullException("spriteCharacterTableList");
                                        throw argumentNullException4;
                                    }
                                    PropertyInfo propertyInfo4 = type1.GetProperty("spriteGlyphTable", (BindingFlags)(20));
                                    this._spriteGlyphTable = propertyInfo4;
                                    if ((bool)(ReferenceEquals(this._spriteGlyphTable, null)))
                                    {
                                        ArgumentNullException argumentNullException5 = new ArgumentNullException("spriteGlyphTable");
                                        throw argumentNullException5;
                                    }
                                    if (this._spriteGlyphTable == null)
                                    {
                                        obj8 = this._spriteGlyphTable;
                                    }
                                    else
                                    {
                                        object obj23 = this._spriteGlyphTable.GetValue(this._spriteAsset);
                                        if (obj23 != null)
                                        {
                                            IList list2 = obj23 as IList;
                                            if (list2 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                            this._spriteGlyphTableList = list2;
                                            IList list3 = obj23 as IList;
                                            if (list3 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                        }
                                        else
                                        {
                                            this._spriteGlyphTableList = null;
                                        }
                                        if (this._spriteGlyphTableList == null)
                                        {
                                            ArgumentNullException argumentNullException6 = new ArgumentNullException("spriteGlyphTableList");
                                            throw argumentNullException6;
                                        }
                                        List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0> list11 = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0>();
                                        this._sprites = list11;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    throw new NullReferenceException();
                }
                // RVA: 0x365300 VA: 0x180365300 Slot: 7
                public TMP_SpriteAsset GetSpriteAsset()
                {
                    return this._spriteAsset;
                }
                // RVA: 0x3CA770 VA: 0x1803CA770 Slot: 8
                public UnityUITextMeshProGlyphHelper.ITMProSprite GetSprite(int index)
                {
                    if (this._sprites == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(index)) >= unchecked((uint)(global::WebPort.Raw.L(this._sprites)._size)))
                    {
                        return null;
                    }
                    return this._sprites[index];
                }
                // RVA: 0x3C9ED0 VA: 0x1803C9ED0 Slot: 9
                public void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite)
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset.AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite)"); }
                // RVA: 0x3CA320 VA: 0x1803CA320 Slot: 11
                public void Clear()
                {
                    IList list1 = this._spriteCharacterTableList;
                    if (list1 != null)
                    {
                        list1.Clear();
                        IList list2 = this._spriteGlyphTableList;
                        if (list2 != null)
                        {
                            list2.Clear();
                            if (this._sprites == null)
                            {
                                var obj3 = this._sprites;
                            }
                            else
                            {
                                int num1 = global::WebPort.Raw.L(this._sprites)._size;
                                global::WebPort.Raw.L(this._sprites)._version += 1;
                                global::WebPort.Raw.L(this._sprites)._size = 0;
                                if (num1 <= 0)
                                {
                                    return;
                                }
                                Array.Clear(global::WebPort.Raw.L(this._sprites)._items, 0, num1); return;
                            }
                        }
                    }
                    throw new NullReferenceException();
                }
                // RVA: 0x3CA470 VA: 0x1803CA470 Slot: 10
                public bool Contains(string spriteName)
                {
                    if (this._sprites == null)
                    {
                        var obj7 = this._sprites;
                    }
                    else
                    {
                        int num2;
                        int num1 = global::WebPort.Raw.L(this._sprites)._size;
                        if (num1 <= 0)
                        {
                            var obj8 = this._sprites;
                            num2 = 0;
                            return unchecked((byte)(num2)) != 0;
                        }
                        var obj9 = this._sprites;
                        int num3 = 0;
                        while (true)
                        {
                            object obj12;
                            string text1;
                            if (this._sprites == null)
                            {
                                var obj10 = this._sprites;
                                break;
                            }
                            UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0 tmProSpriteAssetV1101 = this._sprites[num3];
                            if (tmProSpriteAssetV1101 == null)
                            {
                                break;
                            }
                            if (tmProSpriteAssetV1101._spriteCharacter == null)
                            {
                                obj12 = tmProSpriteAssetV1101._spriteCharacter;
                                break;
                            }
                            PropertyInfo propertyInfo1 = tmProSpriteAssetV1101._spriteCharacter._name;
                            if (propertyInfo1 == null)
                            {
                                obj12 = tmProSpriteAssetV1101._spriteCharacter;
                                break;
                            }
                            object obj14 = propertyInfo1.GetValue(tmProSpriteAssetV1101._spriteCharacter._source);
                            if (obj14 == null)
                            {
                                text1 = null;
                            }
                            else
                            {
                                string text = obj14 as string;
                                if (text == null)
                                {
                                    throw new InvalidCastException();
                                }
                                text1 = text;
                            }
                            if (string.Equals(text1, spriteName, StringComparison.Ordinal))
                            {
                                num2 = 1;
                                return unchecked((byte)(num2)) != 0;
                            }
                            if (!(num3 + 1 < num1))
                            {
                                num2 = 0;
                                return unchecked((byte)(num2)) != 0;
                            }
                            num3 += 1;
                        }
                    }
                    throw new NullReferenceException();
                    L_1803ca564:
                    throw new InvalidCastException();
                }
                // RVA: 0x3CA870 VA: 0x1803CA870 Slot: 12
                public void UpdateLookupTables()
                {
                    if (this._spriteAsset == null)
                    {
                        throw new NullReferenceException();
                    }
                    this._spriteAsset.UpdateLookupTables(); return;
                }
                // RVA: 0x3CA630 VA: 0x1803CA630 Slot: 13
                public void Destroy()
                {
                    TMP_SpriteAsset tmpSpriteAsset1 = this._spriteAsset;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(tmpSpriteAsset1 == null))
                    {
                        TMP_SpriteAsset tmpSpriteAsset2 = this._spriteAsset;
                        UnityEngine.Object.Destroy(tmpSpriteAsset2);
                        this._spriteAsset = null;
                    }
                }
            }
        }

        public enum DisplayType
        {
            Glyph = 0,
            Text = 1,
            GlyphOrText = 2,
        }

        public sealed partial class __c__DisplayClass48_0
        {
            public Material sourceMaterial; // 0x10
            public UnityUITextMeshProGlyphHelper __4__this; // 0x18
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass48_0() : base()
            {
            }
            // RVA: 0x3CC4A0 VA: 0x1803CC4A0
            public void _set_baseSpriteMaterial_b__0(UnityUITextMeshProGlyphHelper.Asset asset)
            {
                if (asset != null)
                {
                    goto L_1803cc5d6;
                }
                L_1803cc5d5:
                throw new NullReferenceException();
                L_1803cc5d6:
                UnityUITextMeshProGlyphHelper.CopyMaterialProperties(this.sourceMaterial, asset._material);
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                if (!((this.__4__this)._overrideSpriteMaterialProperties))
                {
                    var obj6 = this.__4__this;
                }
                else
                {
                    Material material1 = asset._material;
                    UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties1 = (this.__4__this)._spriteMaterialProperties;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    bool flag1 = (material1 == null);
                    if (!(flag1))
                    {
                        if (true == flag1)
                        {

                        }
                        int num1 = Shader.PropertyToID("_Color");
                        if (material1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (material1.HasProperty(num1))
                        {
                            UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties2 = spriteMaterialProperties1;
                            material1.color = spriteMaterialProperties2._color;
                        }
                    }
                }
                Material material2 = asset._material;
                RuntimeHelpers.RunClassConstructor(typeof(TMPro_EventManager).TypeHandle);
                TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, material2); return;
            }
        }

        public sealed partial class __c__DisplayClass51_0
        {
            public Material sourceMaterial; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass51_0() : base()
            {
            }
            // RVA: 0x3CC5E0 VA: 0x1803CC5E0
            public void _set_overrideSpriteMaterialProperties_b__1(UnityUITextMeshProGlyphHelper.Asset asset)
            {
                if (asset == null)
                {
                    throw new NullReferenceException();
                }
                UnityUITextMeshProGlyphHelper.CopyMaterialProperties(this.sourceMaterial, asset._material);
                Material material1 = asset._material;
                RuntimeHelpers.RunClassConstructor(typeof(TMPro_EventManager).TypeHandle);
                TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, material1); return;
            }
        }
    }
}
