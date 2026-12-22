// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4732

using Assets.Scripts.Game.MapGeneration.MapEvents;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MapEventsManager : MonoBehaviour
{
    [global::System.NonSerialized] public Assets.Scripts.Game.MapGeneration.MapEvents.MapEvents mapEvents; // 0x20
    // RVA: 0x499F00 VA: 0x180499F00
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapData mapData1 = MapController.__field_currentMap;
        if (mapData1 == null)
        {
            throw new NullReferenceException();
        }
        if ((MapController.__field_currentMap).eMap == EMap.Desert)
        {
            MapEventsDesert mapEventsDesert1 = new MapEventsDesert();
            this.mapEvents = mapEventsDesert1;
        }
        if (this.mapEvents == null)
        {
            return;
        }
        this.mapEvents.Init();
    }
    // RVA: 0x499EE0 VA: 0x180499EE0
    public void OnDestroy()
    {
        if (this.mapEvents == null)
        {
            return;
        }
        this.mapEvents.Cleanup();
    }
    // RVA: 0x499EC0 VA: 0x180499EC0
    public void FixedUpdate()
    {
        if (this.mapEvents == null)
        {
            return;
        }
        this.mapEvents.Tick();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapEventsManager() : base()
    {
        {} return;
    }
}
