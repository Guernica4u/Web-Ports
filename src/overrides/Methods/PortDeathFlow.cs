using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Animation;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; every branch, wait time and field offset was checked
// against the machine code (tools/disasm.py). These are the state machines that drive the death
// screen, the victory screen and the transition back to the menu; the decompiled versions were
// goto soup, so the exact sequence is written out here instead.
public partial class DeathScreen
{
    public sealed partial class _DoTransition_d__29
    {
        // 0: fade the blocks material in and render the death camera for 2 s,
        // 1: swap to the death window and grow the canvas group over 1.2 s,
        // 2: show the continue button and hand it the hover state.
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                DeathScreenBlocksUI blocksUi = this.__4__this.blocksUi;
                blocksUi.transitionTime = 2f;
                blocksUi.started = true;
                blocksUi.gameObject.SetActive(true);
                blocksUi.material.SetFloat("_Progress", 0f);
                blocksUi.audio.Play();
                this.__4__this.playerOnlyRender.gameObject.SetActive(true);
                this.__4__this.playerOnlyRender.texture = PlayerCamera.Instance.deathRenderTexture;
                this.__2__current = new WaitForSeconds(2f);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                this.__4__this.blocksUi.gameObject.SetActive(false);
                this.__4__this.deadUiWindow.SetActive(true);
                this.__4__this.background.SetActive(true);
                this.__4__this.canvasGroup.gameObject.SetActive(true);
                this.__4__this.canvasGroup.transform.localScale = Vector3.zero;
                this.__2__current = new WaitForSeconds(1.2f);
                this.__1__state = 2;
                return true;
            }
            if (state != 2) return false;

            this.__1__state = -1;
            this.__4__this.b_continue.gameObject.SetActive(true);
            this.__4__this.b_continue.ScaleIn(2f, EEasing.OutCirc);
            ButtonManager.ForceHoverButton(this.__4__this.b_continue.GetComponent<MyButton>());
            return false;
        }
    }
}

public partial class VictoryScreen
{
    public sealed partial class _ShowNewItem_d__27
    {
        // 0: fill the victory card (tier colour, score text) and wait one second,
        // 1: start the silver counter and let Animate() drive it.
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__4__this.content.SetActive(true);
                this.__4__this.sfx.Play();
                var runConfig = MapController.runConfig;
                Color tierColor = MyColorUtility.GetTierColor(runConfig.mapTierIndex);
                this.__4__this.ps.startColor = tierColor;
                this.__4__this.ps.Play();
                var tierSmart = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
                Dictionary<string, string> tierArgs = new Dictionary<string, string>();
                tierArgs.Add("tier", (runConfig.mapTierIndex + 1).ToString());
                string tierText = tierSmart.GetLocalizedString(new object[] { tierArgs });
                this.__4__this.t_score.color = MyColorUtility.GetTierColor(runConfig.mapTierIndex);
                this.__4__this.t_score.text = tierText + "\n<size=50%>" + LocalizationUtility.GetLocalizedString("Game_RoundOver", "VICTORY_COMPLETED");
                this.__4__this.extraText.text = "";
                this.__4__this.animatorTime = 0f;
                this.__4__this.yRotation = 720f;
                this.__2__current = new WaitForSeconds(1f);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;

            this.__1__state = -1;
            this.__4__this.maxSilver = RunStats.GetStat(EMyStat.silverEarned);
            this.__4__this.extraText.transform.localScale = Vector3.zero;
            this.__4__this.extraText.gameObject.SetActive(true);
            this.__4__this.silverStarted = true;
            this.__4__this.silverSfx.Play();
            return false;
        }
    }
}

public partial class TransitionUI
{
    public sealed partial class _DoTransition_d__13
    {
        // 0: fade the overlay to black over newTransitionTime,
        // 1: wait the delay, 2: run the queued scene load, 3: fade back in, 4: done.
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                TransitionUI.A_transitionStart?.Invoke();
                this.__4__this.isTransitioning = true;
                this.__4__this.overlay.CrossFadeAlpha(1f, this.newTransitionTime, false);
                this.__2__current = new WaitForSeconds(this.newTransitionTime);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                this.__2__current = new WaitForSeconds(this.delay);
                this.__1__state = 2;
                return true;
            }
            if (state == 2)
            {
                this.__1__state = -1;
                if (this.__4__this.isTransitioning && this.action != null) this.action.Invoke();
                this.__4__this.isTransitioning = false;
                this.__2__current = null;
                this.__1__state = 3;
                return true;
            }
            if (state == 3)
            {
                this.__1__state = -1;
                this.__2__current = this.__4__this.EndTransition();
                this.__1__state = 4;
                return true;
            }
            if (state != 4) return false;

            this.__1__state = -1;
            return false;
        }
    }

    public sealed partial class _EndTransition_d__15
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__4__this.overlay.CrossFadeAlpha(0f, this.__4__this.fadeInTime, false);
                this.__2__current = new WaitForSeconds(this.__4__this.fadeInTime);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;

            this.__1__state = -1;
            TransitionUI.A_transitionEnd?.Invoke();
            return false;
        }
    }
}
