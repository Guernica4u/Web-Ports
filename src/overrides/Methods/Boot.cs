using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

// Hand-ported from the recovered bodies in work/post2 (same order of operations).
public partial class LocalizationPreloader
{
    public LocalizationPreloader() : base()
    {
        // serialized in BootScene; these are the constructor's defaults
        this.tableNamesToPreload = new List<string> { "Main Menu", "MainMenuOther", "SettingsUi", "Other", "Enemies", "Items", "Weapons" };
    }
    public partial class _LoadStringTablesCoroutine_d__4
    {
        void IDisposable.Dispose() { }
        bool IEnumerator.MoveNext()
        {
            var self = this.__4__this;
            switch (this.__1__state)
            {
                case 0:
                    this.__2__current = LocalizationSettings.InitializationOperation;
                    this.__1__state = 1;
                    return true;
                case 1:
                    self.startedLoadingTablesTime = Time.time;
                    this.__7__wrap1 = self.tableNamesToPreload.GetEnumerator();
                    break;
                case 2: break;
                default: return false;
            }
            if (this.__7__wrap1.MoveNext())
            {
                this.__2__current = LocalizationSettings.StringDatabase.GetTableAsync(this.__7__wrap1.Current);
                this.__1__state = 2;
                return true;
            }
            this.__1__state = -1;
            Debug.Log("All localization tables preloaded. Elapsed time: " + (int)(Time.time - self.startedLoadingTablesTime) + " seconds.");
            self.LoadMain();
            return false;
        }
    }
}

public partial class MyInputManager
{
    // Rewired does not exist in the browser: see WebPort/WebInput.cs
    public static bool GetButton(string action) => WebPort.WebInput.Get(action);
    public static bool GetButtonDown(string action) => WebPort.WebInput.Down(action);
    public static bool GetButtonUp(string action) => WebPort.WebInput.Up(action);
    public static float GetAxis(string action) => WebPort.WebInput.Axis(action);
    public static bool IsActionBound(string action) => WebPort.WebInput.IsBound(action);
    public static bool IsUsingController() => false;
    public static Rewired.Controller GetLastActiveController() => null;
    public static Rewired.Player GetPlayer() => null;
    public void CheckCurrentController() { }
    public void SetController(Controller c) { }
    public static void RefreshSpaceNavigation() { }
    public static void RefreshHorizontalNavigationForChests(bool isChestWindowOpen) { }
}
