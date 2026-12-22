// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5224

using Rewired.Data;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public partial class UserDataStore_FileCustom : UserDataStore_File
{
    // RVA: 0x3940B0 VA: 0x1803940B0 Slot: 35
    public override void SetInitialValues()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        string text1 = SaveManager.GetControllersDir();
        this.__directory = text1;
        if (this._initialized)
        {
            this.OnDataSourceChanged();
        }
        this._fileName = "controller_config.json";
        if (this._initialized)
        {
            this.OnDataSourceChanged();
        }
        bool flag1 = this._initialized;
        this._dataFormat = UserDataStore_File.DataFormat.Text;
        if (flag1)
        {
            this.OnDataSourceChanged();
        }
        string text2 = this.directory;
        string text3 = this._fileName;
        RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
        string text4 = Path.Combine(text2, text3);
        string text5 = string.Concat("Rewired save path set to: ", text4);
        RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
        Debug.Log(text5); return;
    }
    // RVA: 0x394200 VA: 0x180394200
    public void UpdatePath()
    {
        this.SetInitialValues();
    }
    // RVA: 0x394220 VA: 0x180394220
    public UserDataStore_FileCustom() : base()
    {
        RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_File).TypeHandle);
        this._fileName = "RewiredSaveData.json";
        RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
        this._isEnabled = true;
        this._loadDataOnStart = true;
        this._loadJoystickAssignments = true;
        this._loadKeyboardAssignments = true;
        this._loadMouseAssignments = true;
        this._allowImpreciseJoystickAssignmentMatching = true;
        StringBuilder stringBuilder1 = new StringBuilder();
        this._sb = stringBuilder1;
    }
}
