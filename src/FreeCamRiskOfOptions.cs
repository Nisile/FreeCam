using BepInEx.Configuration;
using RiskOfOptions;
using RiskOfOptions.OptionConfigs;
using RiskOfOptions.Options;

namespace FreeCam
{
    /// <summary>
    /// Registers every FreeCam setting and key bind with RiskOfOptions so they can be
    /// changed from the in-game Mod Options menu.
    ///
    /// Only called when RiskOfOptions is loaded (it is a soft dependency of the plugin).
    /// All values are read from ConfigEntry at use time, so changes apply immediately;
    /// DebugOverlay additionally listens to SettingChanged in FreeCamPlugin.
    /// </summary>
    internal static class FreeCamRiskOfOptions
    {
        private const string ModGuid = FreeCamPlugin.Guid;
        private const string ModName = FreeCamPlugin.ModName;

        internal static void Register()
        {
            ModSettingsManager.SetModDescription(
                "Lightweight free camera for Risk of Rain 2: flies the game's own camera, freezes time, steps frames, controls outline and monster spawning, and places a chroma-key backdrop for photos.",
                ModGuid,
                ModName);

            // Controls: every key bind can be rebound from the in-game menu.
            AddKeyBind(FreeCamConfig.ToggleKey);
            AddKeyBind(FreeCamConfig.FreezeKey);
            AddKeyBind(FreeCamConfig.StepKey);
            AddKeyBind(FreeCamConfig.RollResetKey);
            AddKeyBind(FreeCamConfig.OutlineKey);
            AddKeyBind(FreeCamConfig.MobSpawnKey);
            AddKeyBind(FreeCamConfig.DebugKey);
            AddKeyBind(FreeCamConfig.ChromaKeyKey);
            AddKeyBind(FreeCamConfig.ChromaColorKey);

            // Movement.
            AddSlider(FreeCamConfig.BaseSpeed, 0.1f, 200f, "{0:0.##} m/s");
            AddSlider(FreeCamConfig.BoostMultiplier, 1f, 20f, "{0:0.##}x");
            AddSlider(FreeCamConfig.LookSensitivity, 0.1f, 20f, "{0:0.##}");
            AddCheckBox(FreeCamConfig.InvertY);
            AddSlider(FreeCamConfig.ScrollSpeedStep, 0.05f, 1f, "{0:0.##}");
            AddSlider(FreeCamConfig.RollSensitivity, 0.1f, 20f, "{0:0.##}");
            AddCheckBox(FreeCamConfig.InvertRoll);

            // Camera.
            AddSlider(FreeCamConfig.FovStep, 0.5f, 30f, "{0:0.##} deg");
            AddCheckBox(FreeCamConfig.HideHud);

            // Chroma key.
            AddSlider(FreeCamConfig.ChromaKeyDistance, 0.5f, 50f, "{0:0.##} m");

            // Debug.
            AddCheckBox(FreeCamConfig.DebugOverlay);
        }

        private static void AddKeyBind(ConfigEntry<KeyboardShortcut> entry)
        {
            ModSettingsManager.AddOption(new KeyBindOption(entry), ModGuid, ModName);
        }

        private static void AddCheckBox(ConfigEntry<bool> entry)
        {
            ModSettingsManager.AddOption(new CheckBoxOption(entry), ModGuid, ModName);
        }

        private static void AddSlider(
            ConfigEntry<float> entry,
            float min,
            float max,
            string formatString)
        {
            ModSettingsManager.AddOption(
                new SliderOption(
                    entry,
                    new SliderConfig
                    {
                        min = min,
                        max = max,
                        FormatString = formatString,
                    }),
                ModGuid,
                ModName);
        }
    }
}
