using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts._Data;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Tools
{
    public partial class AchievementGenerator
    {
        // Only skin types 1..6 have localization keys; everything else (including Default) returns null.
        // 1/5/6 -> character name only; 2 -> character + stage boss; 3 -> character + tier + final boss;
        // 4 -> character + rank.
        public List<LocalizationKey> GetLocalizedKeys(ESkinType skinType, CharacterData characterData)
        {
            switch (skinType)
            {
                case ESkinType.Kills:
                case ESkinType.Extra1:
                case ESkinType.Extra2:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName)
                    };
                case ESkinType.Speedrun:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName),
                        new LocalizationKey("stage_boss", this.stageBossLocalizedKey)
                    };
                case ESkinType.FinalBoss:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName),
                        new LocalizationKey("tier", this.tierLocalizedKey),
                        new LocalizationKey("final_boss", this.finalBossLocalizedKey)
                    };
                case ESkinType.Gold:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName),
                        new LocalizationKey("rank", this.rankLocalizedKey)
                    };
                default:
                    return null;
            }
        }

        // Cached per (character, skin type). The id is "a_skin_" + the character name with a lowercased
        // first letter + the numeric skin type, e.g. "a_skin_fox1".
        public static unsafe string GetSkinAchievementName(ECharacter character, ESkinType skinType)
        {
            ValueTuple<ECharacter, ESkinType> key = new ValueTuple<ECharacter, ESkinType>(character, skinType);
            string name;
            if (AchievementGenerator.skinAchievementNameCache.TryGetValue(key, out name)) return name;
            string text = character.ToString();
            name = string.Format("a_skin_{0}{1}", char.ToLower(text[0]).ToString() + character.ToString().Substring(1), skinType);
            AchievementGenerator.skinAchievementNameCache[key] = name;
            return name;
        }
    }
}

public partial class GameManager
{
    public sealed partial class _DoDeathAnimation_d__41
    {
        // Death cam animation: pause the game, then swing the player transform 90 degrees around the
        // axis given by the renderer's forward direction, over two seconds, before showing the death screen.
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                GameManager.Instance.cutscene = true;
                this.__2__current = new WaitForSeconds(0.1f);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                MyPlayer.Instance.playerRenderer.ResetMaterial();
                MyTime.Pause();
                PlayerCamera.Instance.DeathCamera();
                UiManager.Instance.deathScreen.PlayAudio();
                this._animationTime_5__2 = 2f;
                this._time_5__3 = 0f;
                this._playerTransform_5__4 = MyPlayer.Instance.transform;
                this._rotationPoint_5__5 = MyPlayer.Instance.playerMovement.GetRbFeetPosition() + Vector3.up * 0.2f;
                this._rotationAxis_5__6 = MyPlayer.Instance.playerRenderer.transform.forward;
                this._initialRotation_5__7 = this._playerTransform_5__4.rotation;
                this._radiusVector_5__8 = this._playerTransform_5__4.position - this._rotationPoint_5__5;
            }
            else if (state == 2)
            {
                this.__1__state = -1;
            }
            else
            {
                return false;
            }

            if (this._time_5__3 >= 1f)
            {
                UiManager.Instance.deathScreen.StartDeathScreen();
                return false;
            }

            this._time_5__3 = Mathf.Min(this._time_5__3 + Time.deltaTime / this._animationTime_5__2, 1f);
            float t = Mathf.Clamp01(Easing.InPower(this._time_5__3, 5));
            Quaternion q = Quaternion.AngleAxis(t * 90f, this._rotationAxis_5__6);
            this._playerTransform_5__4.position = this._rotationPoint_5__5 + q * this._radiusVector_5__8;
            this._playerTransform_5__4.rotation = q * this._initialRotation_5__7;
            this.__2__current = null;
            this.__1__state = 2;
            return true;
        }
    }
}
