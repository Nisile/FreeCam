using RoR2;
using UnityEngine;

namespace FreeCam
{
    /// <summary>
    /// Handed to the game camera rig while the free camera is active.
    ///
    /// This is the game's own mechanism for taking over the camera (cutscenes, spectator mode),
    /// so blocking player input and hiding the HUD need no patches at all:
    ///   * CameraRigController.LateUpdate pulls the camera state from here every frame;
    ///   * PlayerCharacterMasterController.CanSendBodyInput asks IsUserControlAllowed(),
    ///     so moving/firing/aiming through the player is disabled;
    ///   * HUD.UpdateHudVisibility asks IsHudAllowed().
    ///
    /// It must derive from UnityEngine.Object: CameraModePlayerBasic.CollectLookInputInternal
    /// casts the provider to UnityEngine.Object (the game's own providers are MonoBehaviours),
    /// and a plain C# class makes that cast throw InvalidCastException every frame.
    /// </summary>
    internal sealed class FreeCamCameraProvider : ScriptableObject, ICameraStateProvider
    {
        private FreeCamCamera _camera;

        internal void Init(FreeCamCamera camera)
        {
            _camera = camera;
            hideFlags = HideFlags.HideAndDontSave;
        }

        public void GetCameraState(CameraRigController cameraRigController, ref CameraState cameraState)
        {
            cameraState.position = _camera.Position;
            cameraState.rotation = _camera.Rotation;
            cameraState.fov = _camera.Fov;
        }

        public bool IsUserLookAllowed(CameraRigController cameraRigController)
        {
            return false;
        }

        public bool IsUserControlAllowed(CameraRigController cameraRigController)
        {
            return false;
        }

        public bool IsHudAllowed(CameraRigController cameraRigController)
        {
            return !FreeCamConfig.HideHud.Value;
        }
    }
}
