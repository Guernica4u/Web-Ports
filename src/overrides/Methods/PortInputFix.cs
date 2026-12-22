using System;
using UnityEngine;
using Rewired;

// Hand-ported from the recovered body of MyInputManager.Update (RVA 0x4D6320).
// Rewired is a hollow shell in the browser port: ReInput is never initialized, so ReInput.time
// is null and the decompiled body throws a NullReferenceException every frame the mouse moves.
// The mouse-idle bookkeeping is kept; the Rewired clock is only read when ReInput reports ready,
// otherwise Unity's unscaled clock stands in. See WebPort/WebInput.cs.
public partial class MyInputManager
{
    public void Update()
    {
        this.CheckCurrentController();
        this.WindowUpdate();
        Vector3 mouseDelta = Input.mousePositionDelta;
        if (!(mouseDelta.magnitude > 2f)) return;

        MyInputManager.mouseLastActiveTime = If_MouseTime();
    }

    private static double If_MouseTime()
    {
        if (ReInput.isReady)
        {
            ReInput.TimeHelper time = ReInput.time;
            if (time != null) return time.unscaledTime;
        }
        return Time.unscaledTimeAsDouble;
    }
}
