using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5307

using Rewired;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __RawAddr;

namespace Rewired.Glyphs
{

    public static partial class GlyphTools
    {
        // RVA: 0x3A3DB0 VA: 0x1803A3DB0
        public static bool TryGetActionElementMaps(int playerId, int actionId, AxisRange actionRange, ControllerElementGlyphSelectorOptions options, List<ActionElementMap> workingActionElementMaps, out ActionElementMap aemResult1, out ActionElementMap aemResult2)
        {
            aemResult1 = null;
            aemResult2 = null;
            if (!ReInput.isReady || options == null) return false;
            InputAction action = ReInput.mapping.GetAction(actionId);
            Player player = ReInput.players.GetPlayer(playerId);
            if (action == null || player == null) return false;
            List<ActionElementMap> work = workingActionElementMaps;
            Controller last = player.controllers.GetLastActiveController();
            work.Clear();
            if (options._useLastActiveController && last != null)
            {
                // keyboard and mouse count as one device
                Controller primary = last, secondary = null;
                if (last.type == ControllerType.Keyboard || last.type == ControllerType.Mouse)
                {
                    if (IsMousePrioritizedOverKeyboard(options))
                    {
                        if (ReInput.controllers.Mouse.enabled && player.controllers.hasMouse) { primary = ReInput.controllers.Mouse; secondary = ReInput.controllers.Keyboard; }
                    }
                    else if (ReInput.controllers.Keyboard.enabled && player.controllers.hasKeyboard) { primary = ReInput.controllers.Keyboard; secondary = ReInput.controllers.Mouse; }
                }
                if (GetElementMapsWithAction(player, primary.type, primary.id, actionId, true, work) > 0
                    && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
                if (secondary != null && GetElementMapsWithAction(player, secondary.type, secondary.id, actionId, true, work) > 0
                    && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
                if (GetElementMapsWithAction(player, primary.type, actionId, true, work) > 0
                    && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
            }
            ControllerType type;
            int start;
            for (int i = 0; options.TryGetControllerTypeOrder(i, out type); i++)
            {
                start = work.Count;
                player.controllers.maps.GetElementMapsWithAction(type, actionId, true, work);
                RemoveInvalidElementMaps(player, work, start);
                if (work.Count - start > 0 && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
            }
            start = work.Count;
            player.controllers.maps.GetElementMapsWithAction(actionId, true, work);
            RemoveInvalidElementMaps(player, work, start);
            return work.Count - start > 0 && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2);
        }
        // RVA: 0x3A4410 VA: 0x1803A4410
        public static bool TryGetActionElementMaps(InputAction action, AxisRange actionRange, List<ActionElementMap> tempAems, out ActionElementMap aemResult1, out ActionElementMap aemResult2)
        {
            aemResult1 = null;
            aemResult2 = null;
            if (tempAems.Count == 0) return false;
            if (action.type == InputActionType.Axis && actionRange == AxisRange.Full)
            {
                aemResult1 = FindFirstFullAxisBinding(tempAems);
                if (aemResult1 != null) return true;
                if (FindFirstSplitAxisBindingPair(tempAems, out aemResult1, out aemResult2)) return true;
            }
            aemResult1 = FindFirstBinding(tempAems, actionRange);
            return aemResult1 != null;
        }
        // RVA: 0x3A37E0 VA: 0x1803A37E0
        public static ActionElementMap FindFirstFullAxisBinding(List<ActionElementMap> actionElementMaps)
        {
            if (actionElementMaps != null)
            {
                ActionElementMap actionElementMap1;
                int num1 = global::WebPort.Raw.L(actionElementMaps)._size;
                if (num1 <= 0)
                {
                    actionElementMap1 = null;
                    return actionElementMap1;
                }
                int num2 = 0;
                while (true)
                {
                    ActionElementMap actionElementMap2 = actionElementMaps[num2];
                    if (actionElementMap2 == null)
                    {
                        break;
                    }
                    if (actionElementMap2.elementType == ControllerElementType.Axis)
                    {
                        AxisType axisType1 = actionElementMap2.axisType;
                        if (axisType1 == AxisType.Normal)
                        {
                            actionElementMap1 = actionElementMap2;
                            return actionElementMap2;
                        }
                    }
                    if (!(num2 + 1 < num1))
                    {
                        actionElementMap1 = null;
                        return actionElementMap1;
                    }
                    num2 += 1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A3650 VA: 0x1803A3650
        public static ActionElementMap FindFirstBinding(List<ActionElementMap> actionElementMaps, AxisRange actionRange)
        {
            foreach (ActionElementMap aem in actionElementMaps)
            {
                if (actionRange == AxisRange.Full) { if (aem.axisRange == AxisRange.Full) return aem; continue; }
                if (aem.axisType == AxisType.Normal) continue;
                if (aem.axisContribution == (actionRange == AxisRange.Positive ? Pole.Positive : Pole.Negative)) return aem;
            }
            if (actionRange == AxisRange.Full)
                foreach (ActionElementMap aem in actionElementMaps)
                    if (aem.axisType != AxisType.Normal && aem.axisContribution == Pole.Positive) return aem;
            return null;
        }
        // RVA: 0x3A3890 VA: 0x1803A3890
        public static bool FindFirstSplitAxisBindingPair(List<ActionElementMap> actionElementMaps, out ActionElementMap negativeAem, out ActionElementMap positiveAem)
        {
            negativeAem = null;
            positiveAem = null;
            foreach (ActionElementMap aem in actionElementMaps)
            {
                bool usable = aem.elementType == ControllerElementType.Button || (aem.elementType == ControllerElementType.Axis && aem.axisType == AxisType.Split);
                if (!usable) continue;
                if (aem.axisContribution == Pole.Positive) { if (positiveAem == null) positiveAem = aem; }
                else if (negativeAem == null) negativeAem = aem;
            }
            return negativeAem != null || positiveAem != null;
        }
        // RVA: 0x3A3BF0 VA: 0x1803A3BF0
        public static bool IsMousePrioritizedOverKeyboard(ControllerElementGlyphSelectorOptions options)
        {
            if (options == null) return false;
            ControllerType type;
            for (int i = 0; options.TryGetControllerTypeOrder(i, out type); i++)
            {
                if (type == ControllerType.Mouse) return true;
                if (type == ControllerType.Keyboard) return false;
            }
            return false;
        }
        // RVA: 0x3A3B20 VA: 0x1803A3B20
        public static int GetElementMapsWithAction(Player player, ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
        {
            if (results != null)
            {
                if (player != null)
                {
                    Player.ControllerHelper controllerHelper1;
                    if (player.controllers == null)
                    {
                        controllerHelper1 = player.controllers;
                    }
                    else if (player.controllers.maps == null)
                    {
                        controllerHelper1 = player.controllers;
                        var obj6 = player.controllers.maps;
                    }
                    else
                    {
                        int num2 = global::WebPort.Raw.L(results)._size;
                        int num3 = player.controllers.maps.GetElementMapsWithAction(controllerType, controllerId, actionId, skipDisabledMaps, results);
                        int num4 = GlyphTools.RemoveInvalidElementMaps(player, results, num2);
                        int num5 = global::WebPort.Raw.L(results)._size;
                        return num5 - num2;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A3A60 VA: 0x1803A3A60
        public static int GetElementMapsWithAction(Player player, ControllerType controllerType, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
        {
            if (results != null)
            {
                if (player != null)
                {
                    Player.ControllerHelper controllerHelper1;
                    if (player.controllers == null)
                    {
                        controllerHelper1 = player.controllers;
                    }
                    else if (player.controllers.maps == null)
                    {
                        controllerHelper1 = player.controllers;
                        var obj6 = player.controllers.maps;
                    }
                    else
                    {
                        int num1 = global::WebPort.Raw.L(results)._size;
                        int num3 = player.controllers.maps.GetElementMapsWithAction(controllerType, actionId, skipDisabledMaps, results);
                        int num4 = GlyphTools.RemoveInvalidElementMaps(player, results, num1);
                        int num5 = global::WebPort.Raw.L(results)._size;
                        return num5 - num1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A39C0 VA: 0x1803A39C0
        public static int GetElementMapsWithAction(Player player, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
        {
            if (results != null)
            {
                if (player != null)
                {
                    Player.ControllerHelper controllerHelper1;
                    if (player.controllers == null)
                    {
                        controllerHelper1 = player.controllers;
                    }
                    else if (player.controllers.maps == null)
                    {
                        controllerHelper1 = player.controllers;
                        var obj2 = player.controllers.maps;
                    }
                    else
                    {
                        int num1 = global::WebPort.Raw.L(results)._size;
                        int num3 = player.controllers.maps.GetElementMapsWithAction(actionId, skipDisabledMaps, results);
                        int num4 = GlyphTools.RemoveInvalidElementMaps(player, results, num1);
                        int num5 = global::WebPort.Raw.L(results)._size;
                        return num5 - num1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A3C60 VA: 0x1803A3C60
        public static int RemoveInvalidElementMaps(Player player, List<ActionElementMap> results, int startIndex)
        {
            int before = results.Count;
            for (int i = before - 1; i >= startIndex; i--)
            {
                Controller c = results[i].controllerMap.controller;
                if (!player.controllers.ContainsController(c) || !c.enabled) results.RemoveAt(i);
            }
            return before - results.Count;
        }
    }
}
