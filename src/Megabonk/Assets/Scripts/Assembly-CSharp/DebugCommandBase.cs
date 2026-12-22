// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4935

using System;

public partial class DebugCommandBase
{
    [global::System.NonSerialized] public string __field_commandId; // 0x10
    [global::System.NonSerialized] public string __field_commandDescription; // 0x18
    [global::System.NonSerialized] public string __field_commandFormat; // 0x20
    public Type commandType; // 0x28
    public string commandId
    {
        // RVA: 0x3A1E20 VA: 0x1803A1E20
        get
        {
            return this.__field_commandId;
        }
        // RVA: 0x3A1E30 VA: 0x1803A1E30
        set
        {
            this.__field_commandId = value;
        }
    }
    public string commandDescription
    {
        // RVA: 0x3622C0 VA: 0x1803622C0
        get
        {
            return this.__field_commandDescription;
        }
        // RVA: 0x39F390 VA: 0x18039F390
        set
        {
            this.__field_commandDescription = value;
        }
    }
    public string commandFormat
    {
        // RVA: 0x3A0E70 VA: 0x1803A0E70
        get
        {
            return this.__field_commandFormat;
        }
        // RVA: 0x3734A0 VA: 0x1803734A0
        set
        {
            this.__field_commandFormat = value;
        }
    }
    // RVA: 0x5165F0 VA: 0x1805165F0
    public DebugCommandBase(string id, string description, string format, Type commandType) : base()
    {
        this.__field_commandId = id;
        this.__field_commandDescription = description;
        this.__field_commandFormat = format;
        this.commandType = commandType;
    }
}
