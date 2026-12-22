using System;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

// Hand-ported from the recovered bodies and native disassembly.
// TextSizer.Recalculate and the PoolManager pool-factory lambdas.
public partial class TextSizer
{
    // RVA: 0x391600 VA: 0x180391600
    public void Recalculate()
    {
        if (this._isTextNull) return;
        if (this.Text == null) throw new NullReferenceException();

        if (this.Text.text == this._lastText)
        {
            if (this._selfRectTransform == null) throw new NullReferenceException();
            Rect rect = this._selfRectTransform.rect;
            float dx = this._lastSize.x - rect.width;
            float dy = this._lastSize.y - rect.height;
            // 1e-10 squared-distance tolerance, and only skip when nothing forces a refresh.
            if (1e-10f > dx * dx + dy * dy
                && !this._forceRefresh
                && (int)this.ControlAxes == (int)this._lastControlAxes)
            {
                return;
            }
        }

        this.Up_RecalculateCore();
    }

    // The real sizing pass shared by the "text changed" and "text unchanged but stale" paths.
    private void Up_RecalculateCore()
    {
        TMP_Text text = this.Text;
        float maxX = this.MaxX;
        float maxY = this.MaxY;
        if (text == null) throw new NullReferenceException();

        Vector2 preferred = text.GetPreferredValues(maxX, maxY);
        float width = preferred.x;
        float height = preferred.y;

        float minX = this.MinX;
        float maxX2 = this.MaxX;
        width = minX > width ? minX : (width > maxX2 ? maxX2 : width);

        float minY = this.MinY;
        float maxY2 = this.MaxY;
        height = minY > height ? minY : (height > maxY2 ? maxY2 : height);

        if ((this.ControlAxes & TextSizer.Mode.Horizontal) != 0)
        {
            if (this._selfRectTransform == null) throw new NullReferenceException();
            this._selfRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width + this.Padding.x);
            if (this.ResizeTextObject)
            {
                if (this._textRectTransform == null) throw new NullReferenceException();
                this._textRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width + this.Padding.x);
            }
        }

        if ((this.ControlAxes & TextSizer.Mode.Vertical) != 0)
        {
            if (this._selfRectTransform == null) throw new NullReferenceException();
            this._selfRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height + this.Padding.y);
            if (this.ResizeTextObject)
            {
                if (this._textRectTransform == null) throw new NullReferenceException();
                this._textRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height + this.Padding.y);
            }
        }

        if (this.Text == null) throw new NullReferenceException();
        this._lastText = this.Text.text;

        if (this._selfRectTransform == null) throw new NullReferenceException();
        Rect rect = this._selfRectTransform.rect;
        this._lastSize.x = rect.width;
        this._lastControlAxes = this.ControlAxes;
        this._lastSize.y = rect.height;
        this._forceRefresh = false;
    }
}

namespace Assets.Scripts.Objects.Pooling
{
    public partial class PoolManager
    {
        // Each lambda caps its pool at a fixed or field-driven size and instantiates the matching prefab.
        // RVA: 0x40EA00 VA: 0x18040EA00
        public GameObject _Start_b__107_4()
        {
            if (this.enemySpawnFxPool == null) throw new NullReferenceException();
            if (this.enemySpawnFxPool.CountAll >= 20) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.enemySpawnFxPrefab);
        }

        // RVA: 0x40EAA0 VA: 0x18040EAA0
        public GameObject _Start_b__107_5()
        {
            int max = this.maxHitNumbers;
            if (this.damageNumbersPool == null) throw new NullReferenceException();
            if (this.damageNumbersPool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.damageNumbersPrefab);
        }

        // RVA: 0x40EB50 VA: 0x18040EB50
        public GameObject _Start_b__107_6()
        {
            if (this.pickupeffectPool == null) throw new NullReferenceException();
            if (this.pickupeffectPool.CountAll >= 5) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.pickupEffectPrefab);
        }

        // RVA: 0x40ECD0 VA: 0x18040ECD0
        public GameObject _Start_b__107_9()
        {
            if (this.enemyStatusSymbolsPool == null) throw new NullReferenceException();
            if (this.enemyStatusSymbolsPool.CountAll >= 100) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.enemyStatusSymbolsPrefab);
        }

        // RVA: 0x40DA80 VA: 0x18040DA80
        public GameObject _Start_b__107_11()
        {
            int max = this.maxWarningSpheres;
            if (this.warningTubePool == null) throw new NullReferenceException();
            if (this.warningTubePool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.warningTube);
        }

        // RVA: 0x40DB30 VA: 0x18040DB30
        public GameObject _Start_b__107_12()
        {
            int max = this.maxWarningSpheres;
            if (this.warningSpherePool == null) throw new NullReferenceException();
            if (this.warningSpherePool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.warningSphere);
        }

        // RVA: 0x40DC60 VA: 0x18040DC60
        public GameObject _Start_b__107_15()
        {
            int max = this.maxFirefields;
            if (this.firefieldPool == null) throw new NullReferenceException();
            if (this.firefieldPool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.firefield);
        }

        // RVA: 0x40DD50 VA: 0x18040DD50
        public GameObject _Start_b__107_17()
        {
            if (this.bullseyePool == null) throw new NullReferenceException();
            if (this.bullseyePool.CountAll >= 20) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.bullseye);
        }

        // RVA: 0x40E060 VA: 0x18040E060
        public GameObject _Start_b__107_24()
        {
            if (this.rocketPool == null) throw new NullReferenceException();
            if (this.rocketPool.CountAll >= 200) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.rocket);
        }

        // RVA: 0x40E100 VA: 0x18040E100
        public GameObject _Start_b__107_25()
        {
            int max = this.orbPoolSize;
            if (this.orbPool == null) throw new NullReferenceException();
            if (this.orbPool.CountAll >= max) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.orb);
        }

        // RVA: 0x40E400 VA: 0x18040E400
        public GameObject _Start_b__107_30()
        {
            if (this.ghostPool == null) throw new NullReferenceException();
            if (this.ghostPool.CountAll >= 180) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.ghost);
        }

        // RVA: 0x40E4A0 VA: 0x18040E4A0
        public GameObject _Start_b__107_31()
        {
            if (this.angrySoulPool == null) throw new NullReferenceException();
            if (this.angrySoulPool.CountAll >= 100) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.angrySoul);
        }

        // RVA: 0x40E7F0 VA: 0x18040E7F0
        public GameObject _Start_b__107_38()
        {
            if (this.tumbleweedPool == null) throw new NullReferenceException();
            if (this.tumbleweedPool.CountAll >= 25) return null;
            return UnityEngine.Object.Instantiate<GameObject>(this.tumbleweed);
        }
    }
}
