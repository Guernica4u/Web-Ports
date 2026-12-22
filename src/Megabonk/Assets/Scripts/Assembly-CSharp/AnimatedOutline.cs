using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4614

using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class AnimatedOutline : MonoBehaviour
{
    // RVA: 0x3320F0 VA: 0x1803320F0
    public void Start()
    {
        UnityEngine.UI.Image image = this.GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            Material material = image.material;
            material.SetVector("_RectSize", new Vector4(image.rectTransform.rect.width, image.rectTransform.rect.height, 0f, 0f));
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AnimatedOutline() : base()
    {
        {} return;
    }
}
