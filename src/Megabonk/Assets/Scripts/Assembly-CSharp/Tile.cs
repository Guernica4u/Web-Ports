// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4882

using System.Collections.Generic;

public partial class Tile
{
    [global::System.NonSerialized] public int __field_X; // 0x10
    [global::System.NonSerialized] public int __field_Y; // 0x14
    [global::System.NonSerialized] public bool __field_IsAvailable; // 0x18
    [global::System.NonSerialized] public bool __field_IsVisited; // 0x19
    [global::System.NonSerialized] public List<Tile> __field_Neighbors; // 0x20
    public int X
    {
        // RVA: 0x363740 VA: 0x180363740
        get
        {
            return this.__field_X;
        }
    }
    public int Y
    {
        // RVA: 0x52C430 VA: 0x18052C430
        get
        {
            return this.__field_Y;
        }
    }
    public bool IsAvailable
    {
        // RVA: 0x52C410 VA: 0x18052C410
        get
        {
            return this.__field_IsAvailable;
        }
        // RVA: 0x52C440 VA: 0x18052C440
        set
        {
            this.__field_IsAvailable = value;
        }
    }
    public bool IsVisited
    {
        // RVA: 0x52C420 VA: 0x18052C420
        get
        {
            return this.__field_IsVisited;
        }
        // RVA: 0x52C450 VA: 0x18052C450
        set
        {
            this.__field_IsVisited = value;
        }
    }
    public List<Tile> Neighbors
    {
        // RVA: 0x3A0E70 VA: 0x1803A0E70
        get
        {
            return this.__field_Neighbors;
        }
    }
    // RVA: 0x52C370 VA: 0x18052C370
    public Tile(int x, int y) : base()
    {
        this.__field_X = x;
        this.__field_Y = y;
        this.__field_IsAvailable = true;
        this.__field_IsVisited = false;
        List<Tile> list11 = new List<Tile>();
        this.__field_Neighbors = list11;
    }
}
