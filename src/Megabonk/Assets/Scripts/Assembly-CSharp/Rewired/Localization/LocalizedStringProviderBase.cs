// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5289

using Rewired;
using Rewired.Interfaces;
using Rewired.Utils;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Localization
{

    public abstract partial class LocalizedStringProviderBase : MonoBehaviour, ILocalizedStringProvider
    {
        public bool _prefetch; // 0x20
        public virtual bool prefetch
        {
            // RVA: 0x381590 VA: 0x180381590
            get
            {
                return this._prefetch;
            }
            // RVA: 0x3A4C90 VA: 0x1803A4C90
            set
            {
                this._prefetch = value;
                GameObject gameObject1 = this.gameObject;
                if (gameObject1 != null)
                {
                    if (!(gameObject1.activeInHierarchy))
                    {
                        return;
                    }
                    if (!(this.enabled))
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                    if (!ReInput.isReady)
                    {
                        return;
                    }
                    ReInput.LocalizationHelper localizationHelper1 = ReInput.localization;
                    if (localizationHelper1 != null)
                    {
                        ILocalizedStringProvider localizedStringProvider1 = localizationHelper1.localizedStringProvider;
                        if (localizedStringProvider1 != this)
                        {
                            return;
                        }
                        ReInput.LocalizationHelper localizationHelper2 = ReInput.localization;
                        if (localizationHelper2 != null)
                        {
                            localizationHelper2.prefetch = value;
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        public abstract bool initialized { get; }
        // RVA: 0x3A48D0 VA: 0x1803A48D0 Slot: 8
        public virtual void OnEnable()
        {
            if (!(this.initialized))
            {
                bool flag2 = this.Initialize();
            }
            this.TrySetLocalizedStringProvider();
        }
        // RVA: 0x3A4780 VA: 0x1803A4780 Slot: 9
        public virtual void OnDisable()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    Action action1 = null;
                    if (this != null)
                    {
                        action1 = this.TrySetLocalizedStringProvider;
                        ReInput.InitializedEvent -= action1; return;
                    }
                }
                else
                {
                    ReInput.LocalizationHelper localizationHelper1 = ReInput.localization;
                    if (localizationHelper1 != null)
                    {
                        ILocalizedStringProvider localizedStringProvider1 = localizationHelper1.localizedStringProvider;
                        if (localizedStringProvider1 != this)
                        {
                            Action action2 = null;
                            if (this != null)
                            {
                                action2 = this.TrySetLocalizedStringProvider;
                                ReInput.InitializedEvent -= action2; return;
                            }
                        }
                        else
                        {
                            ReInput.LocalizationHelper localizationHelper2 = ReInput.localization;
                            if (localizationHelper2 != null)
                            {
                                localizationHelper2.localizedStringProvider = null;
                                Action action3 = null;
                                if (this != null)
                                {
                                    action3 = this.TrySetLocalizedStringProvider;
                                    ReInput.InitializedEvent -= action3; return;
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 10
        public virtual void Update()
        {
        }
        // RVA: 0x3A4A80 VA: 0x1803A4A80 Slot: 11
        public virtual void TrySetLocalizedStringProvider()
        {
            unsafe
            {
                Action action1 = null;
                if (this != null)
                {
                    action1 = this.TrySetLocalizedStringProvider;
                    RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                    ReInput.InitializedEvent -= action1;
                    Action action2 = new Action(this.TrySetLocalizedStringProvider);
                    ReInput.InitializedEvent += action2;
                    if (!ReInput.isReady)
                    {
                        return;
                    }
                    ReInput.LocalizationHelper localizationHelper1 = ReInput.localization;
                    if (localizationHelper1 != null)
                    {
                        ILocalizedStringProvider localizedStringProvider1 = localizationHelper1.localizedStringProvider;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityTools).TypeHandle);
                        if (!(UnityTools.IsNullOrDestroyed<ILocalizedStringProvider>(localizedStringProvider1)))
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                            Debug.LogWarning("A localized string provider is already set. Only one localized string provider can exist at a time."); return;
                        }
                        else
                        {
                            ReInput.LocalizationHelper localizationHelper2 = ReInput.localization;
                            if (localizationHelper2 != null)
                            {
                                localizationHelper2.localizedStringProvider = this;
                                ReInput.LocalizationHelper localizationHelper3 = ReInput.localization;
                                if (localizationHelper3 != null)
                                {
                                    bool flag2 = this._prefetch;
                                    localizationHelper3.prefetch = flag2;
                                    return;
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        public abstract bool Initialize();
        // RVA: 0x3A4920 VA: 0x1803A4920 Slot: 13
        public virtual void Reload()
        {
            bool flag1 = this.Initialize();
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                if (!(this.enabled))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.LocalizationHelper localizationHelper1 = ReInput.localization;
                if (localizationHelper1 != null)
                {
                    ILocalizedStringProvider localizedStringProvider1 = localizationHelper1.localizedStringProvider;
                    if (localizedStringProvider1 != this)
                    {
                        return;
                    }
                    ReInput.LocalizationHelper localizationHelper2 = ReInput.localization;
                    if (localizationHelper2 != null)
                    {
                        localizationHelper2.Reload(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        public abstract bool TryGetLocalizedString(string key, out string result);
        // RVA: 0x3A4A60 VA: 0x1803A4A60 Slot: 4
        bool ILocalizedStringProvider.TryGetLocalizedString(string key, out string result)
        {
            bool flag1 = this.TryGetLocalizedString(key, out result);
            return flag1;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public LocalizedStringProviderBase() : base()
        {
            {} return;
        }
    }
}
