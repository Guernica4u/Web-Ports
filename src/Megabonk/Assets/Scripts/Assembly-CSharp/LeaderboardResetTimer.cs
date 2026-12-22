using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5075

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LeaderboardResetTimer : MonoBehaviour
{
    public TextMeshProUGUI countdownText; // 0x20
    // RVA: 0x56B7F0 VA: 0x18056B7F0
    public void Update()
    {
        DateTime now = DateTime.UtcNow;
        DateTime reset = now.Date.AddDays((7 - (int)now.DayOfWeek) % 7).AddHours(20.0);
        if (now >= reset) reset = reset.AddDays(7.0);
        TimeSpan left = reset - now;
        if (left.TotalSeconds < 0) left = TimeSpan.Zero;
        this.countdownText.text = "<size=90%>Reset</size>\n" + string.Format("{0}:{1:D2}:<size=90%>{2:D2}</size>", (int)left.TotalHours, left.Minutes, left.Seconds);
    }
    // RVA: 0x56B6F0 VA: 0x18056B6F0
    public DateTime GetNextResetUtc(DateTime currentUtc)
    {
        DateTime dateTime1 = currentUtc;
        RuntimeHelpers.RunClassConstructor(typeof(DateTime).TypeHandle);
        DayOfWeek dayOfWeek1 = dateTime1.DayOfWeek;
        DateTime dateTime2 = dateTime1.Date;
        int num1 = 7 - unchecked((int)(dayOfWeek1));
        DateTime dateTime3 = dateTime2;
        int num2 = unchecked((int)(((long)(int)(-1840700269) * (int)(7 - unchecked((int)(dayOfWeek1)))) >> 32)) + num1 >> 2;
        int num3 = num2 + unchecked((int)((uint)(unchecked((int)(((long)(int)(-1840700269) * (int)(7 - unchecked((int)(dayOfWeek1)))) >> 32)) + num1 >> 2) >> (int)(31)));
        DateTime dateTime4 = (dateTime2).AddDays((double)(num1 - (num2 + unchecked((int)((uint)(unchecked((int)(((long)(int)(-1840700269) * (int)(7 - unchecked((int)(dayOfWeek1)))) >> 32)) + num1 >> 2) >> (int)(31)))) * 7));
        dateTime3 = dateTime4;
        DateTime dateTime5 = dateTime3.AddHours(20.0d);
        DateTime dateTime6 = dateTime5;
        if (!(((dateTime1) >= (dateTime5))))
        {
            return dateTime5;
        }
        DateTime dateTime7 = dateTime6.AddDays(7.0d);
        return dateTime7;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LeaderboardResetTimer() : base()
    {
        {} return;
    }
}
