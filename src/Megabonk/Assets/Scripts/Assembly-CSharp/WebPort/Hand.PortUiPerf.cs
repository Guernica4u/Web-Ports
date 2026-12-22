using System;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

// Hand-ported from the recovered bodies and native disassembly.
// TextSizer.Recalculate and the PoolManager pool-factory lambdas.
public partial class TextSizer
{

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
    }
}
