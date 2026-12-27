using BepInEx.Configuration;
using UnityEngine;

namespace FreeCam
{
    /// <summary>
    /// All tunables, bound to BepInEx/config/com.nisile.freecam.cfg on first launch.
    /// </summary>
    internal static class FreeCamConfig
    {
        internal static ConfigEntry<KeyboardShortcut> ToggleKey;
        internal static ConfigEntry<KeyboardShortcut> FreezeKey;
        internal static ConfigEntry<KeyboardShortcut> StepKey;
        internal static ConfigEntry<KeyboardShortcut> RollResetKey;
        internal static ConfigEntry<KeyboardShortcut> OutlineKey;
        internal static ConfigEntry<KeyboardShortcut> MobSpawnKey;
        internal static ConfigEntry<KeyboardShortcut> DebugKey;
        internal static ConfigEntry<KeyboardShortcut> ChromaKeyKey;
        internal static ConfigEntry<KeyboardShortcut> ChromaColorKey;
        internal static ConfigEntry<float> ChromaKeyDistance;
        internal static ConfigEntry<float> BaseSpeed;
        internal static ConfigEntry<float> BoostMultiplier;
        internal static ConfigEntry<float> LookSensitivity;
        internal static ConfigEntry<bool> InvertY;
        internal static ConfigEntry<float> RollSensitivity;
        internal static ConfigEntry<bool> InvertRoll;
        internal static ConfigEntry<float> ScrollSpeedStep;
        internal static ConfigEntry<float> FovStep;
        internal static ConfigEntry<bool> HideHud;
        internal static ConfigEntry<bool> DebugOverlay;

        internal static void Init(ConfigFile config)
        {
            ToggleKey = config.Bind(
                "Controls", "ToggleKey", new KeyboardShortcut(KeyCode.F6),
                "Turns the free camera on and off.");

            FreezeKey = config.Bind(
                "Controls", "FreezeKey", new KeyboardShortcut(KeyCode.F7),
                "Toggles the world freeze while the free camera is on. The world is frozen automatically when the free camera turns on. Singleplayer only (in multiplayer the world keeps running).");

            StepKey = config.Bind(
                "Controls", "StepKey", new KeyboardShortcut(KeyCode.RightArrow),
                "While the world is frozen, advances the game by one frame (physics/update step).");

            RollResetKey = config.Bind(
                "Controls", "RollResetKey", new KeyboardShortcut(KeyCode.F),
                "Levels the camera again: resets the roll set with R + mouse back to 0.");

            OutlineKey = config.Bind(
                "Controls", "OutlineKey", new KeyboardShortcut(KeyCode.UpArrow),
                "Toggles the outline around interactables near the player. Works at any time; entering or leaving the free camera does not change it.");

            MobSpawnKey = config.Bind(
                "Controls", "MobSpawnKey", new KeyboardShortcut(KeyCode.DownArrow),
                "Toggles monster spawning. Works at any time; entering or leaving the free camera does not change it.");

            DebugKey = config.Bind(
                "Controls", "DebugKey", new KeyboardShortcut(KeyCode.F8),
                "Toggles the compact debug overlay (scene, camera roll/FOV and the outline/spawn state). Works even when the free camera is off.");

            ChromaKeyKey = config.Bind(
                "Controls", "ChromaKeyKey", new KeyboardShortcut(KeyCode.F9),
                "Places or removes a flat chroma-key backdrop (green/blue/magenta screen) in front of the camera for photos. Works at any time; the backdrop stays in the world where it was placed, so the camera can be moved around it.");

            ChromaColorKey = config.Bind(
                "Controls", "ChromaColorKey", new KeyboardShortcut(KeyCode.F10),
                "Cycles an existing chroma-key backdrop through #00FF00, #00B140, #0000FF, #0047BB and #FF00FF.");

            ChromaKeyDistance = config.Bind(
                "ChromaKey", "Distance", 4f,
                new ConfigDescription("How far in front of the camera the chroma-key backdrop is placed, in metres. It is sized to three times the frame at that distance.",
                    new AcceptableValueRange<float>(0.5f, 50f)));

            BaseSpeed = config.Bind(
                "Movement", "BaseSpeed", 8f,
                new ConfigDescription("Camera speed in metres per second.",
                    new AcceptableValueRange<float>(0.1f, 200f)));

            BoostMultiplier = config.Bind(
                "Movement", "BoostMultiplier", 4f,
                new ConfigDescription("Speed while Shift is held.",
                    new AcceptableValueRange<float>(1f, 20f)));

            LookSensitivity = config.Bind(
                "Movement", "LookSensitivity", 2.5f,
                new ConfigDescription("Mouse look sensitivity.",
                    new AcceptableValueRange<float>(0.1f, 20f)));

            InvertY = config.Bind(
                "Movement", "InvertY", false,
                "Invert vertical mouse look.");

            ScrollSpeedStep = config.Bind(
                "Movement", "ScrollSpeedStep", 0.2f,
                new ConfigDescription("How much one scroll notch changes the speed (0.2 = +20%). Hold Shift while scrolling. Hold Alt while scrolling to change the field of view instead.",
                    new AcceptableValueRange<float>(0.05f, 1f)));

            RollSensitivity = config.Bind(
                "Movement", "RollSensitivity", 2.5f,
                new ConfigDescription("How fast holding R and moving the mouse rolls the camera around its view axis.",
                    new AcceptableValueRange<float>(0.1f, 20f)));

            InvertRoll = config.Bind(
                "Movement", "InvertRoll", false,
                "Swap the roll direction for R + mouse.");

            FovStep = config.Bind(
                "Camera", "FovStep", 5f,
                new ConfigDescription("How much one scroll notch changes the field of view (hold Alt).",
                    new AcceptableValueRange<float>(0.5f, 30f)));

            HideHud = config.Bind(
                "Camera", "HideHud", true,
                "Hide the HUD (including the crosshair) while the free camera is on.");

            DebugOverlay = config.Bind(
                "Debug", "DebugOverlay", false,
                "Show the debug overlay as soon as the mod loads. Toggle it at runtime with DebugKey.");
        }
    }
}
