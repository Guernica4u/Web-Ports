using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5518

using System;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial class FillTile : MonoBehaviour
    {
        public MeshRenderer renderer; // 0x20
        public EFillType fillType; // 0x28
        public bool cross; // 0x2c
        public bool useEdge; // 0x2d
        // RVA: 0x41DF40 VA: 0x18041DF40
        public void SetFillType(EFillType type, StageData stageData, bool useEdgeTextures = false)
        {
            this.useEdge = useEdgeTextures;
            this.fillType = this.cross ? EFillType.Top : type;
            this.renderer.material = stageData.GetSideMaterial(this.fillType, useEdgeTextures);
        }
        // RVA: 0x41DEE0 VA: 0x18041DEE0
        public void OnValidate()
        {
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            MeshRenderer meshRenderer1 = gameObject1.GetComponent<MeshRenderer>();
            this.renderer = meshRenderer1;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public FillTile() : base()
        {
            {} return;
        }
    }
}
