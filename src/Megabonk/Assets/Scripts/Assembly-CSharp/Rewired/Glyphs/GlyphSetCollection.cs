using System.Text;
using System.Text.RegularExpressions;
using Rewired;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5306

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Rewired.Glyphs
{

    [Serializable]
    public partial class GlyphSetCollection : ScriptableObject
    {
        public List<GlyphSet> _sets; // 0x18
        public List<GlyphSetCollection> _collections; // 0x20
        public List<GlyphSet> sets
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this._sets;
            }
            // RVA: 0x39F390 VA: 0x18039F390
            set
            {
                this._sets = value;
            }
        }
        public List<GlyphSetCollection> collections
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this._collections;
            }
            // RVA: 0x3A35A0 VA: 0x1803A35A0
            set
            {
                if (value != null)
                {
                    if (value.Contains(this))
                    {
                        GlyphSetCollection.LogCircularDependency();
                        RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                        Debug.LogWarning("Rewired: Set collections aborted due to circular dependency."); return;
                    }
                }
                this._collections = value;
            }
        }
        // RVA: 0x3A3450 VA: 0x1803A3450 Slot: 4
        public virtual IEnumerable<GlyphSet> IterateSetsRecursively()
        {
            List<GlyphSetCollection> list11 = new List<GlyphSetCollection>();
            if (list11 != null)
            {
                object obj4 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    object[] objectArray1 = global::WebPort.Raw.L(list11)._items;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(list11)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num2] = this;
                    }
                    else
                    {
                        list11.Add(this);
                    }
                    IEnumerable<GlyphSet> enumerable11 = this.IterateSetsRecursively(list11);
                    return enumerable11;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A33C0 VA: 0x1803A33C0 Slot: 5
        public virtual IEnumerable<GlyphSet> IterateSetsRecursively(List<GlyphSetCollection> processedCollections)
        {
            if (this._sets != null)
                foreach (GlyphSet set in this._sets) if (set != null) yield return set;
            if (this._collections != null)
                foreach (GlyphSetCollection c in this._collections)
                {
                    if (c == null) continue;
                    if (processedCollections.Contains(c)) { LogCircularDependency(); continue; }
                    processedCollections.Add(c);
                    foreach (GlyphSet set in c.IterateSetsRecursively(processedCollections)) yield return set;
                }
        }
        // RVA: 0x3A3540 VA: 0x1803A3540
        public static void LogCircularDependency()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
            Debug.LogError("Rewired: Circular dependency detected. This collection is referenced in a child collection. This is not allowed."); return;
        }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public GlyphSetCollection() : base()
        {
        }

        // iterator state machine for IterateSetsRecursively (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _IterateSetsRecursively_d__9 : IEnumerable<GlyphSet>, IEnumerable, IEnumerator<GlyphSet>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public GlyphSet __2__current; // 0x18
            public int __l__initialThreadId; // 0x20
            public List<GlyphSetCollection> processedCollections; // 0x28
            public List<GlyphSetCollection> __3__processedCollections; // 0x30
            public GlyphSetCollection __4__this; // 0x38
            public int _setCount_5__2; // 0x40
            public int _collectionCount_5__3; // 0x44
            public int _i_5__4; // 0x48
            public IEnumerator<GlyphSet> __7__wrap4; // 0x50
            GlyphSet IEnumerator<GlyphSet>.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            object IEnumerator.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            // RVA: 0x3AF9E0 VA: 0x1803AF9E0
            public _IterateSetsRecursively_d__9(int __1__state) : base()
            {
                this.__1__state = __1__state;
                this.__l__initialThreadId = Environment.CurrentManagedThreadId;
            }
            // RVA: 0x3AF900 VA: 0x1803AF900 Slot: 7
            void IDisposable.Dispose()
            {
                int state = this.__1__state;
                if (state != -3 && state != 2) return;
                this.__1__state = -1;
                if (this.__7__wrap4 != null) ((IDisposable)this.__7__wrap4).Dispose();
            }
            // RVA: 0x3AF2D0 VA: 0x1803AF2D0 Slot: 8
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    if (this.processedCollections == null) throw new ArgumentNullException("processedCollections");
                    if (this.__4__this == null) throw new NullReferenceException();
                    if (this.__4__this._sets != null)
                    {
                        this._setCount_5__2 = this.__4__this._sets.Count;
                        this._i_5__4 = 0;
                    }
                }
                else if (state == 1)
                {
                    this.__1__state = -1;
                    this._i_5__4++;
                }
                else if (state != 2) return false;

                if (state != 2 && this.__4__this._sets != null)
                {
                    while (this._i_5__4 < this._setCount_5__2)
                    {
                        if (this.__4__this._sets[this._i_5__4] == null) { this._i_5__4++; continue; }
                        this.__2__current = this.__4__this._sets[this._i_5__4];
                        this.__1__state = 1;
                        return true;
                    }
                }

                if (state != 2)
                {
                    if (this.__4__this == null) throw new NullReferenceException();
                    if (this.__4__this._collections == null) return false;
                    this._collectionCount_5__3 = this.__4__this._collections.Count;
                    this._i_5__4 = 0;
                }

                while (true)
                {
                    if (state != 2)
                    {
                        if (this._i_5__4 >= this._collectionCount_5__3) return false;
                        GlyphSetCollection collection = this.__4__this._collections[this._i_5__4];
                        if (collection == null) { this._i_5__4++; continue; }
                        if (this.processedCollections.Contains(collection)) { GlyphSetCollection.LogCircularDependency(); this._i_5__4++; continue; }
                        this.processedCollections.Add(collection);
                        this.__7__wrap4 = collection.IterateSetsRecursively(this.processedCollections).GetEnumerator();
                        this.__1__state = -3;
                    }
                    else
                    {
                        this.__1__state = -3;
                    }
                    state = 0;
                    if (this.__7__wrap4 == null) throw new NullReferenceException();
                    if (this.__7__wrap4.MoveNext())
                    {
                        this.__2__current = this.__7__wrap4.Current;
                        this.__1__state = 2;
                        return true;
                    }
                    this.__1__state = -1;
                    this.__7__wrap4.Dispose();
                    this.__7__wrap4 = null;
                    this._i_5__4++;
                }
            }
            // RVA: 0x3AF990 VA: 0x1803AF990
            public void __m__Finally1()
            {
                this.__1__state = -1;
                if (this.__7__wrap4 != null) ((IDisposable)this.__7__wrap4).Dispose();
            }
            // RVA: 0x3AF8C0 VA: 0x1803AF8C0 Slot: 10
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
            // RVA: 0x3AF810 VA: 0x1803AF810 Slot: 4
            IEnumerator<GlyphSet> IEnumerable<GlyphSet>.GetEnumerator()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphSetCollection._IterateSetsRecursively_d__9.GetEnumerator()"); return default; }
            // RVA: 0x3AF810 VA: 0x1803AF810 Slot: 5
            IEnumerator IEnumerable.GetEnumerator()
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.GlyphSetCollection._IterateSetsRecursively_d__9.GetEnumerator()"); return default; }
        }
    }
}
