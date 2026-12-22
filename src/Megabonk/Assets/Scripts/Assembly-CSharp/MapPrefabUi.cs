// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5087

using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapPrefabUi : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
    public RawImage i_map; // 0x20
    public TextMeshProUGUI t_name; // 0x28
    [global::System.NonSerialized] public MapData mapData; // 0x30
    public static Action<MapData> A_SelectMap; // static @0x0
    // RVA: 0x56FD20 VA: 0x18056FD20
    public void SetMap(MapData mapData)
    {
        this.mapData = mapData;
        if (mapData != null)
        {
            if (this.i_map == null)
            {
                RawImage rawImage1 = this.i_map;
            }
            else
            {
                this.i_map.texture = mapData.icon;
                TextMeshProUGUI textMeshProUgui1 = this.t_name;
                string text1 = mapData.GetName();
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56FCC0 VA: 0x18056FCC0 Slot: 4
    public void OnSelect(BaseEventData eventData)
    {
        unsafe
        {
            if (MapPrefabUi.A_SelectMap == null)
            {
                return;
            }
            MapPrefabUi.A_SelectMap.Invoke(this.mapData);
            return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapPrefabUi() : base()
    {
        {} return;
    }
}
