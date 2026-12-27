using System;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using RoR2;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FreeCam
{
    [BepInPlugin(Guid, ModName, ModVersion)]
    [BepInDependency(RiskOfOptionsGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public sealed class FreeCamPlugin : BaseUnityPlugin
    {
        public const string Guid = "com.nisile.freecam";
        public const string RiskOfOptionsGuid = "com.rune580.riskofoptions";
        public const string ModName = "FreeCam";
        public const string ModVersion = "1.0.0";

        internal static ManualLogSource Log { get; private set; }

        private readonly FreeCamCamera _camera = new FreeCamCamera();
        private FreeCamCameraProvider _provider;

        private CameraRigController _rig;
        private bool _active;
        private bool _frozen;
        private bool _stepping;
        private float _timeScaleBeforeFreeze = 1f;
        private bool _enableFadingBefore = true;

        // Interactable outline (ProximityHighlight and InteractionDriver's outline handler).
        private ProximityHighlight _proximityHighlight;
        private bool _proximityHighlightWasEnabled;
        private Action<OutlineHighlight> _suppressedInteractionOutline;
        private bool _outlineEnabled = true;
        private bool _outlineFailed;

        // Monster spawning (CombatDirector.cvDirectorCombatDisable).
        private bool _mobSpawnDisabled;
        private bool _mobSpawnFailed;

        // Photo backdrop (unlit green/blue screen quad).
        private readonly FreeCamChromaKey _chromaKey = new FreeCamChromaKey();

        // Debug overlay.
        private bool _debugEnabled;
        private GUIStyle _debugStyle;
        private readonly StringBuilder _debugText = new StringBuilder(1024);

        private void Awake()
        {
            Log = Logger;
            FreeCamConfig.Init(Config);
            _provider = ScriptableObject.CreateInstance<FreeCamCameraProvider>();
            _provider.Init(_camera);
            _debugEnabled = FreeCamConfig.DebugOverlay.Value;
            FreeCamConfig.DebugOverlay.SettingChanged += OnDebugOverlayChanged;

            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(RiskOfOptionsGuid))
            {
                try
                {
                    FreeCamRiskOfOptions.Register();
                    Log.LogInfo("RiskOfOptions integration enabled.");
                }
                catch (Exception e)
                {
                    Log.LogWarning($"RiskOfOptions integration failed: {e}");
                }
            }

            Log.LogInfo($"{ModName} {ModVersion} loaded. Toggle with {FreeCamConfig.ToggleKey.Value}, debug overlay with {FreeCamConfig.DebugKey.Value}.");
        }

        private void OnDebugOverlayChanged(object sender, EventArgs args)
        {
            _debugEnabled = FreeCamConfig.DebugOverlay.Value;
        }

        private void Update()
        {
            // Finish a pending single-frame step: the frame that ran with a real time scale
            // has now been simulated, so freeze the world again.
            if (_stepping)
            {
                _stepping = false;
                if (_frozen)
                {
                    Time.timeScale = 0f;
                }
            }

            if (IsShortcutPressed(FreeCamConfig.ToggleKey.Value))
            {
                if (_active)
                {
                    Disable();
                }
                else
                {
                    Enable();
                }
            }

            if (IsShortcutPressed(FreeCamConfig.DebugKey.Value))
            {
                _debugEnabled = !_debugEnabled;
                Log.LogInfo($"Debug overlay {(_debugEnabled ? "on" : "off")}.");
                if (_debugEnabled)
                {
                    LogDebugState();
                }
            }

            // The outline and monster-spawn switches are plain toggles: they work at any time,
            // and nothing flips them automatically when the free camera starts or stops.
            if (IsShortcutPressed(FreeCamConfig.OutlineKey.Value))
            {
                _outlineEnabled = !_outlineEnabled;
                ApplyOutlineSafely();
                Log.LogInfo($"Interactable outline {(_outlineEnabled ? "on" : "off")}.");
            }

            if (IsShortcutPressed(FreeCamConfig.MobSpawnKey.Value))
            {
                _mobSpawnDisabled = !_mobSpawnDisabled;
                ApplyMobSpawnSafely();
                Log.LogInfo($"Monster spawning {(_mobSpawnDisabled ? "disabled" : "enabled")}.");
            }

            if (IsShortcutPressed(FreeCamConfig.ChromaKeyKey.Value))
            {
                ToggleChromaKey();
            }

            if (IsShortcutPressed(FreeCamConfig.ChromaColorKey.Value))
            {
                if (_chromaKey.IsPlaced)
                {
                    _chromaKey.CycleColor();
                    Log.LogInfo($"Chroma key color: {_chromaKey.ColorName}.");
                }
            }

            _chromaKey.CleanupIfLost();

            // Keep both states applied: the player body is recreated on respawn and on stage
            // changes, and the fresh ProximityHighlight comes back enabled.
            ApplyOutlineSafely();
            ApplyMobSpawnSafely();

            if (!_active)
            {
                return;
            }

            // The rig is destroyed on stage changes and when returning to the main menu.
            if (!_rig || !_rig.sceneCam)
            {
                Disable();
                return;
            }

            if (IsShortcutPressed(FreeCamConfig.FreezeKey.Value))
            {
                ToggleFreeze();
            }

            if (_frozen && Run.instance == null)
            {
                Unfreeze();
            }

            if (_frozen && IsShortcutPressed(FreeCamConfig.StepKey.Value))
            {
                StartStep();
            }

            if (IsShortcutPressed(FreeCamConfig.RollResetKey.Value))
            {
                _camera.ResetRoll();
            }

            _camera.Update(Time.unscaledDeltaTime);

            // Re-assert the override: the game clears it when the camera target changes.
            // SetOverrideCam is a no-op when the provider is already ours.
            _rig.SetOverrideCam(_provider, 0f);

            // Keep character fade disabled (the rig resets this when it is recreated).
            _rig.enableFading = false;

            // While the world runs, CameraRigController.LateUpdate already copies our
            // GetCameraState onto the rig transform. It skips that when Time.deltaTime is 0
            // (frozen world or paused game), so only then do we drive the transform ourselves.
            // Writing it every frame fights the rig and makes the view wobble with the mouse.
            if (Time.deltaTime <= 0f)
            {
                _camera.ApplyTo(_rig);
            }
        }

        private void Enable()
        {
            if (!TryFindRig(out CameraRigController rig))
            {
                Log.LogWarning("No local camera found - enter a run first.");
                return;
            }

            _rig = rig;
            _camera.Reset(rig);

            // Stop the game fading character models out when the camera gets close to them
            // (CharacterModel.distanceFade / DitherModel). This is a per-rig switch, so it only
            // affects our camera and is restored when the free camera is turned off.
            _enableFadingBefore = rig.enableFading;
            rig.enableFading = false;

            _active = true;
            rig.SetOverrideCam(_provider, 0f);
            TryAutoFreeze();

            Log.LogInfo("FreeCam on.");
        }

        private void Disable()
        {
            _active = false;

            // Give the camera and control back first, even if something below throws.
            if (_rig && _rig.hasOverride && _rig.IsOverrideCam(_provider))
            {
                _rig.SetOverrideCam(null, 0f);
            }

            if (_rig)
            {
                _rig.enableFading = _enableFadingBefore;
            }

            Unfreeze();

            _rig = null;
            Log.LogInfo("FreeCam off.");
        }

        private void ToggleFreeze()
        {
            if (_frozen)
            {
                Unfreeze();
                return;
            }

            if (Run.instance == null)
            {
                Log.LogWarning("Freezing the world only works during a run.");
                return;
            }

            if (Run.instance.participatingPlayerCount > 1)
            {
                Log.LogWarning("Freezing the world is singleplayer only.");
                return;
            }

            if (Time.timeScale == 0f)
            {
                Log.LogWarning("The game is already paused.");
                return;
            }

            FreezeWorld();
        }

        /// <summary>Freezes the world right when the free camera is switched on.</summary>
        private void TryAutoFreeze()
        {
            if (Run.instance == null)
            {
                return;
            }

            if (Run.instance.participatingPlayerCount > 1)
            {
                Log.LogWarning("Multiplayer run: the world keeps running (freeze is singleplayer only).");
                return;
            }

            if (Time.timeScale == 0f)
            {
                return;
            }

            FreezeWorld();
        }

        private void FreezeWorld()
        {
            _timeScaleBeforeFreeze = Time.timeScale;
            Time.timeScale = 0f;
            _frozen = true;
            Log.LogInfo("World frozen.");
        }

        /// <summary>
        /// Lets exactly one frame run at the real time scale, then freezes again on the next
        /// frame. Advancing the game one frame at a time.
        /// </summary>
        private void StartStep()
        {
            if (_stepping)
            {
                return;
            }

            _stepping = true;
            Time.timeScale = _timeScaleBeforeFreeze > 0f ? _timeScaleBeforeFreeze : 1f;
        }

        private void Unfreeze()
        {
            _stepping = false;

            if (!_frozen)
            {
                return;
            }

            _frozen = false;
            Time.timeScale = _timeScaleBeforeFreeze > 0f ? _timeScaleBeforeFreeze : 1f;
            Log.LogInfo("World resumed.");
        }

        /// <summary>
        /// Runs the outline control but never lets it break the camera: if it throws once, the
        /// feature switches itself off for the rest of the session instead of spamming errors.
        /// </summary>
        private void ApplyOutlineSafely()
        {
            if (_outlineFailed)
            {
                return;
            }

            try
            {
                ApplyOutlineSetting();
            }
            catch (Exception e)
            {
                _outlineFailed = true;
                _outlineEnabled = false;
                _proximityHighlight = null;
                RestoreInteractionOutlineHandler();
                Log.LogError($"Interactable outline control failed and was turned off: {e}");
            }
        }

        /// <summary>
        /// Shows or hides the glow around interactables near the player.
        /// </summary>
        /// <remarks>
        /// Two pieces draw outlines: <see cref="ProximityHighlight"/> (everything in range,
        /// normally off outside the tutorial) and the static pre-render handler that
        /// <see cref="InteractionDriver"/> registers for the aimed interactable. The toggle never
        /// disables InteractionDriver - doing so breaks interacting with chests and shrines.
        /// Instead it only swaps that static handler out of OutlineHighlight's callback while
        /// the outline is off and restores it when the outline is turned back on.
        /// </remarks>
        private void ApplyOutlineSetting()
        {
            if (!_proximityHighlight)
            {
                ProximityHighlight found = FindProximityHighlight();
                if (found)
                {
                    _proximityHighlight = found;
                    _proximityHighlightWasEnabled = found.enabled;
                }
            }

            if (_proximityHighlight)
            {
                bool wanted = _outlineEnabled && _proximityHighlightWasEnabled;
                if (_proximityHighlight.enabled != wanted)
                {
                    _proximityHighlight.enabled = wanted;
                }
            }

            if (_outlineEnabled)
            {
                RestoreInteractionOutlineHandler();
            }
            else
            {
                SuppressInteractionOutline();
            }
        }

        private static bool IsInteractionDriverOutlineHandler(Action<OutlineHighlight> handler)
        {
            return handler != null && handler.Method.DeclaringType == typeof(InteractionDriver);
        }

        private void SuppressInteractionOutline()
        {
            Action<OutlineHighlight> handlers = OutlineHighlight.onPreRenderOutlineHighlight;
            if (handlers == null)
            {
                return;
            }

            Action<OutlineHighlight> kept = null;
            Action<OutlineHighlight> removed = null;
            foreach (Delegate entry in handlers.GetInvocationList())
            {
                var handler = (Action<OutlineHighlight>)entry;
                if (IsInteractionDriverOutlineHandler(handler))
                {
                    removed = (Action<OutlineHighlight>)Delegate.Combine(removed, handler);
                }
                else
                {
                    kept = (Action<OutlineHighlight>)Delegate.Combine(kept, handler);
                }
            }

            if (removed == null)
            {
                return;
            }

            OutlineHighlight.onPreRenderOutlineHighlight = kept;
            _suppressedInteractionOutline = removed;
        }

        private void RestoreInteractionOutlineHandler()
        {
            if (_suppressedInteractionOutline != null)
            {
                OutlineHighlight.onPreRenderOutlineHighlight =
                    (Action<OutlineHighlight>)Delegate.Combine(
                        OutlineHighlight.onPreRenderOutlineHighlight, _suppressedInteractionOutline);
            }

            _suppressedInteractionOutline = null;
        }

        private static ProximityHighlight FindProximityHighlight()
        {
            LocalUser localUser = LocalUserManager.GetFirstLocalUser();
            if (localUser == null)
            {
                return null;
            }

            // ProximityHighlight.Awake does GetComponent<CharacterMaster>(), so it sits on the
            // master GameObject. Check the body too, in case a mod moves it there.
            CharacterMaster master = localUser.cachedMaster;
            if (master)
            {
                ProximityHighlight onMaster = master.GetComponent<ProximityHighlight>();
                if (onMaster)
                {
                    return onMaster;
                }
            }

            CharacterBody body = localUser.cachedBody;
            return body ? body.GetComponent<ProximityHighlight>() : null;
        }

        /// <summary>
        /// Runs the spawn lock but never lets it break the camera: if it throws once, the
        /// feature switches itself off for the rest of the session instead of spamming errors.
        /// </summary>
        private void ApplyMobSpawnSafely()
        {
            if (_mobSpawnFailed)
            {
                return;
            }

            try
            {
                ApplyMobSpawnSetting();
            }
            catch (Exception e)
            {
                _mobSpawnFailed = true;
                _mobSpawnDisabled = false;
                Log.LogError($"Monster spawn control failed and was turned off: {e}");
            }
        }

        /// <summary>
        /// Turns monster spawning off/on through the game's own "Disables all combat directors"
        /// convar, which CombatDirector, SceneDirector and CampDirector all check. Existing
        /// monsters are left alone. This is a plain switch: nothing changes it on its own.
        /// </summary>
        private void ApplyMobSpawnSetting()
        {
            var convar = CombatDirector.cvDirectorCombatDisable;
            if (convar == null)
            {
                return;
            }

            if (convar.value == _mobSpawnDisabled)
            {
                return;
            }

            // The `value` setter is protected in the real RoR2.dll (the GameLibs stub ships it
            // public), so assigning it throws MethodAccessException at runtime. SetBool is the
            // public API and does the same thing.
            convar.SetBool(_mobSpawnDisabled);
        }

        /// <summary>
        /// True when the shortcut's main key went down this frame and its modifiers are held.
        /// </summary>
        /// <remarks>
        /// BepInEx's KeyboardShortcut.IsDown() also returns false while any mouse button is
        /// held (see its ModifierKeyTest / _modifierBlockKeyCodes), which makes the toggle
        /// unusable while running and shooting. Reading the keys directly avoids that.
        /// </remarks>
        private static bool IsShortcutPressed(KeyboardShortcut shortcut)
        {
            if (shortcut.MainKey == KeyCode.None || !Input.GetKeyDown(shortcut.MainKey))
            {
                return false;
            }

            foreach (KeyCode modifier in shortcut.Modifiers)
            {
                if (!Input.GetKey(modifier))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Puts a flat green/blue backdrop in front of the camera or removes it. It is fixed
        /// in the world once placed, so it works the same whether the free camera is on (use
        /// the flying camera to compose) or not (use the player camera in PhotoMode style).
        /// </summary>
        private void ToggleChromaKey()
        {
            if (_chromaKey.IsPlaced)
            {
                _chromaKey.Destroy();
                Log.LogInfo("Chroma key backdrop removed.");
                return;
            }

            Vector3 position;
            Quaternion rotation;
            float fov;
            float aspect;

            if (_active && _rig && _rig.sceneCam)
            {
                position = _camera.Position;
                rotation = _camera.Rotation;
                fov = _camera.Fov;
                aspect = _rig.sceneCam.aspect;
            }
            else if (TryFindRig(out CameraRigController rig))
            {
                position = rig.transform.position;
                rotation = rig.transform.rotation;
                fov = rig.sceneCam.fieldOfView;
                aspect = rig.sceneCam.aspect;
            }
            else
            {
                Log.LogWarning("No camera found - enter a run first.");
                return;
            }

            if (aspect <= 0f)
            {
                aspect = Screen.height > 0 ? (float)Screen.width / Screen.height : 1f;
            }

            float distance = FreeCamConfig.ChromaKeyDistance.Value;
            if (_chromaKey.Place(position, rotation, fov, aspect, distance))
            {
                Log.LogInfo($"Chroma key backdrop placed ({_chromaKey.ColorName}, {distance:0.##} m in front of the camera).");
            }
            else
            {
                Log.LogWarning("Chroma key backdrop could not be created: no usable shader found.");
            }
        }

        private static bool TryFindRig(out CameraRigController rig)
        {
            LocalUser localUser = LocalUserManager.GetFirstLocalUser();
            if (localUser != null && localUser.cameraRigController && localUser.cameraRigController.sceneCam)
            {
                rig = localUser.cameraRigController;
                return true;
            }

            var rigs = CameraRigController.readOnlyInstancesList;
            for (int i = 0; i < rigs.Count; i++)
            {
                if (rigs[i] && rigs[i].localUserViewer != null && rigs[i].sceneCam)
                {
                    rig = rigs[i];
                    return true;
                }
            }

            rig = null;
            return false;
        }

        /// <summary>
        /// Writes the same snapshot the overlay shows into the BepInEx log, so a bug report can
        /// be made from a single key press.
        /// </summary>
        private void LogDebugState()
        {
            Log.LogInfo("Debug state:\n" + BuildDebugText());
        }

        private string BuildDebugText()
        {
            _debugText.Clear();

            try
            {
                AppendDebugState();
            }
            catch (Exception e)
            {
                _debugText.Append("Snapshot failed: ").Append(e.GetType().Name)
                    .Append(": ").AppendLine(e.Message);
            }

            return _debugText.ToString();
        }

        private void AppendDebugState()
        {
            _debugText.Append("Frozen: ").Append(_frozen).AppendLine();
            _debugText.Append("Scene: ").AppendLine(SceneManager.GetActiveScene().name);

            Vector3 euler = _camera.Rotation.eulerAngles;
            _debugText.Append("Roll: ").Append(euler.z.ToString("0.0"))
                .Append("   FOV: ").Append(_camera.Fov.ToString("0.0"))
                .AppendLine();

            _debugText.Append("Outline: ").Append(_outlineEnabled ? "On" : "Off")
                .Append(_outlineFailed ? " (failed)" : string.Empty)
                .Append("   Mob Spawn: ").Append(_mobSpawnDisabled ? "Off" : "On")
                .AppendLine();
        }

        private void OnGUI()
        {
            if (!_debugEnabled)
            {
                return;
            }

            if (_debugStyle == null)
            {
                _debugStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    alignment = TextAnchor.UpperLeft,
                    wordWrap = false,
                };
            }

            string text = BuildDebugText();
            var rect = new Rect(10f, 10f, 460f, 120f);

            // Draw a black copy one pixel off to keep the text readable on bright stages.
            GUI.color = Color.black;
            GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), text, _debugStyle);
            GUI.color = Color.white;
            GUI.Label(rect, text, _debugStyle);
        }

        private void OnDestroy()
        {
            if (_active)
            {
                Disable();
            }

            if (FreeCamConfig.DebugOverlay != null)
            {
                FreeCamConfig.DebugOverlay.SettingChanged -= OnDebugOverlayChanged;
            }

            RestoreInteractionOutlineHandler();
            _chromaKey.Destroy();
            Unfreeze();

            if (_provider)
            {
                Destroy(_provider);
                _provider = null;
            }
        }
    }
}
