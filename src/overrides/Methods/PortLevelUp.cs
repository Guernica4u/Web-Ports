using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using UnityEngine;

// Hand-ported from the recovered body; the decompiler had boxed the auto-select flag as an
// int and then unboxed it as sbyte, which throws InvalidCastException at runtime.
namespace Assets.Scripts.UI.InGame.Levelup
{
    public partial class EncounterWindows
    {
        public void OnLevelUp(int level)
        {
            if (this.IsPlayerMaxed())
            {
                this.currentLevel = level;
                return;
            }

            int prevLevel = this.currentLevel;
            bool autoSelect;
            if (SaveManager.__field_Instance.config.cfGameSettings.auto_select_upgrades == 1)
                autoSelect = (float)this.currentLevel >= SaveManager.__field_Instance.config.cfGameSettings.auto_select_after_level;
            else
                autoSelect = false;

            int levelsGained = level - prevLevel;
            for (int i = 0; i < levelsGained; i++)
            {
                if (!autoSelect)
                {
                    this.AddEncounter(EEncounter.Levelup);
                }
                else if (this.activeEncounterWindow != this.levelupScreen)
                {
                    this.AddEncounter(EEncounter.Levelup);
                }
                else
                {
                    if (this.IsPlayerMaxed()) break;
                    UpgradePicker.AutoSelectUpgrade();
                }
            }

            this.currentLevel = level;
        }
    }
}
