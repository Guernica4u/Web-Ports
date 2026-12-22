// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4792

using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class GenericPowerupPrefab : MonoBehaviour
{
    public Pickup pickup; // 0x20
    public ParticleSystem ps; // 0x28
    public MeshRenderer minimapRenderer; // 0x30
    public MeshRenderer iconRenderer; // 0x38
    public Material hpMaterial; // 0x40
    public Material nukeMaterial; // 0x48
    public Material timeFreezeMaterial; // 0x50
    public Material shieldMaterial; // 0x58
    public Material rageMaterial; // 0x60
    public Material hasteMaterial; // 0x68
    public Material stonksMaterial; // 0x70
    public Material magnetMaterial; // 0x78
    [global::System.NonSerialized] public MaterialPropertyBlock propertyBlock; // 0x80
    // RVA: 0x4C4DE0 VA: 0x1804C4DE0
    public void TryInit()
    {
        if (this.propertyBlock != null)
        {
            return;
        }
        MaterialPropertyBlock materialPropertyBlock1 = new MaterialPropertyBlock();
        this.propertyBlock = materialPropertyBlock1;
        if (this.iconRenderer == null)
        {
            throw new NullReferenceException();
        }
        ((Renderer)(object)(this.iconRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.propertyBlock)); return;
    }
    // RVA: 0x4C4BE0 VA: 0x1804C4BE0
    public void Set(EPickup ePickup)
    {
        object obj11;
        if (this.propertyBlock == null)
        {
            MaterialPropertyBlock materialPropertyBlock1 = new MaterialPropertyBlock();
            this.propertyBlock = materialPropertyBlock1;
            if (this.iconRenderer == null)
            {
                obj11 = this.iconRenderer;
            }
            else
            {
                ((Renderer)(object)(this.iconRenderer)).GetPropertyBlock((MaterialPropertyBlock)(object)(this.propertyBlock));
                if (this.pickup == null)
                {
                    var obj15 = this.pickup;
                }
                else
                {
                    this.pickup.ePickup = ePickup;
                    ParticleSystem particleSystem1 = this.ps;
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    Color color1 = MyColorUtility.PickupToColor(ePickup);
                    if (particleSystem1 == null)
                    {
                        float real13 = color1.a;
                        float real14 = color1.b;
                        float real15 = color1.g;
                        float real16 = color1.r;
                    }
                    else
                    {
                        Material material1;
                        float real17 = color1.r;
                        float real18 = color1.g;
                        float real19 = color1.b;
                        float real20 = color1.a;
                        float real21 = color1.r;
                        float real22 = color1.g;
                        float real23 = color1.b;
                        float real24 = color1.a;
                        particleSystem1.startColor = new Color { r = real17, g = real18, b = real19, a = real20 };
                        if (unchecked((uint)((ePickup - 0x2))) > 7)
                        {
                            material1 = null;
                        }
                        else
                        {
                            long num2 = unchecked((long)(int)((ePickup - 0x2)));
                            switch (num2)
                            {
                                case 0:
                                {
                                    material1 = this.hpMaterial;
                                    break;
                                }
                                case 1:
                                {
                                    material1 = this.nukeMaterial;
                                    break;
                                }
                                case 2:
                                {
                                    material1 = this.timeFreezeMaterial;
                                    break;
                                }
                                case 3:
                                {
                                    material1 = this.shieldMaterial;
                                    break;
                                }
                                case 4:
                                {
                                    material1 = this.rageMaterial;
                                    break;
                                }
                                case 5:
                                {
                                    material1 = this.hasteMaterial;
                                    break;
                                }
                                case 6:
                                {
                                    material1 = this.stonksMaterial;
                                    break;
                                }
                                case 7:
                                default:
                                {
                                    material1 = this.magnetMaterial;
                                    break;
                                }
                            }
                        }
                        if (this.minimapRenderer == null)
                        {
                            MeshRenderer meshRenderer1 = this.minimapRenderer;
                        }
                        else
                        {
                            ((Renderer)(object)(this.minimapRenderer)).material = (Material)(object)(material1);
                            if (this.minimapRenderer == null)
                            {
                                obj11 = this.minimapRenderer;
                            }
                            else
                            {
                                Material material2 = (Material)(((Renderer)(object)(this.minimapRenderer)).material);
                                if (material2 != null)
                                {
                                    Texture texture1 = material2.mainTexture;
                                    if (this.propertyBlock == null)
                                    {
                                        obj11 = this.propertyBlock;
                                    }
                                    else
                                    {
                                        this.propertyBlock.SetTexture("_MainTex", texture1);
                                        if (this.iconRenderer == null)
                                        {
                                            obj11 = this.iconRenderer;
                                        }
                                        else
                                        {
                                            ((Renderer)(object)(this.iconRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.propertyBlock)); return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        else if (this.pickup == null)
        {
            var obj5 = this.pickup;
        }
        else
        {
            this.pickup.ePickup = ePickup;
            ParticleSystem particleSystem2 = this.ps;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            Color color2 = MyColorUtility.PickupToColor(ePickup);
            if (particleSystem2 == null)
            {
                float real1 = color2.a;
                float real2 = color2.b;
                float real3 = color2.g;
                float real4 = color2.r;
            }
            else
            {
                Material material3;
                float real5 = color2.r;
                float real6 = color2.g;
                float real7 = color2.b;
                float real8 = color2.a;
                float real9 = color2.r;
                float real10 = color2.g;
                float real11 = color2.b;
                float real12 = color2.a;
                particleSystem2.startColor = new Color { r = real5, g = real6, b = real7, a = real8 };
                if (unchecked((uint)((ePickup - 0x2))) > 7)
                {
                    material3 = null;
                }
                else
                {
                    long num1 = unchecked((long)(int)((ePickup - 0x2)));
                    switch (num1)
                    {
                        case 0:
                        {
                            material3 = this.hpMaterial;
                            break;
                        }
                        case 1:
                        {
                            material3 = this.nukeMaterial;
                            break;
                        }
                        case 2:
                        {
                            material3 = this.timeFreezeMaterial;
                            break;
                        }
                        case 3:
                        {
                            material3 = this.shieldMaterial;
                            break;
                        }
                        case 4:
                        {
                            material3 = this.rageMaterial;
                            break;
                        }
                        case 5:
                        {
                            material3 = this.hasteMaterial;
                            break;
                        }
                        case 6:
                        {
                            material3 = this.stonksMaterial;
                            break;
                        }
                        case 7:
                        default:
                        {
                            material3 = this.magnetMaterial;
                            break;
                        }
                    }
                }
                if (this.minimapRenderer == null)
                {
                    MeshRenderer meshRenderer2 = this.minimapRenderer;
                }
                else
                {
                    ((Renderer)(object)(this.minimapRenderer)).material = (Material)(object)(material3);
                    if (this.minimapRenderer == null)
                    {
                        obj11 = this.minimapRenderer;
                    }
                    else
                    {
                        Material material4 = (Material)(((Renderer)(object)(this.minimapRenderer)).material);
                        if (material4 != null)
                        {
                            Texture texture2 = material4.mainTexture;
                            if (this.propertyBlock == null)
                            {
                                obj11 = this.propertyBlock;
                            }
                            else
                            {
                                this.propertyBlock.SetTexture("_MainTex", texture2);
                                if (this.iconRenderer == null)
                                {
                                    obj11 = this.iconRenderer;
                                }
                                else
                                {
                                    ((Renderer)(object)(this.iconRenderer)).SetPropertyBlock((MaterialPropertyBlock)(object)(this.propertyBlock)); return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C4B70 VA: 0x1804C4B70
    public Material GetMinimapMaterial(EPickup ePickup)
    {
        if (unchecked((uint)((ePickup - 0x2))) > 7)
        {
            return null;
        }
        switch (unchecked((long)(int)((ePickup - 0x2))))
        {
            case 0:
            {
                return this.hpMaterial;
            }
            case 1:
            {
                return this.nukeMaterial;
            }
            case 2:
            {
                return this.timeFreezeMaterial;
            }
            case 3:
            {
                return this.shieldMaterial;
            }
            case 4:
            {
                return this.rageMaterial;
            }
            case 5:
            {
                return this.hasteMaterial;
            }
            case 6:
            {
                return this.stonksMaterial;
            }
            case 7:
            default:
            {
                return this.magnetMaterial;
            }
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GenericPowerupPrefab() : base()
    {
        {} return;
    }
}
