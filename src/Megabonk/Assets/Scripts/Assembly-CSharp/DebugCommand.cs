// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4936

using System;

using static __RawAddr;

public partial class DebugCommand : DebugCommandBase
{
    [global::System.NonSerialized] public Action command; // 0x30
    // RVA: 0x516690 VA: 0x180516690
    public DebugCommand(string id, string description, string format, Type commandType, Action command) : base(id, description, format, commandType)
    {
        this.__field_commandId = id;
        this.__field_commandDescription = description;
        this.__field_commandFormat = format;
        this.commandType = commandType;
        this.command = command;
    }
    // RVA: 0x516660 VA: 0x180516660
    public void Invoke()
    {
        unsafe
        {
            if (this.command == null)
            {
                throw new NullReferenceException();
            }
            this.command.Invoke();
            return;
        }
    }
}
