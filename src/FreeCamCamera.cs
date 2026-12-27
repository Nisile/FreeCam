using RoR2;
using UnityEngine;

namespace FreeCam
{
    /// <summary>
    /// The free camera's state and its input handling.
    ///
    /// This is deliberately plain math plus the legacy Input class: no extra Camera, no render
    /// passes, no per-frame allocations. The game's own camera is simply moved to this position,
    /// so the frame cost is the same as playing normally.
    /// </summary>
    internal sealed class FreeCamCamera
    {
        private const float MinFov = 20f;
        private const float MaxFov = 140f;
        private const float MinSpeedScale = 0.1f;
        private const float MaxSpeedScale = 20f;
        private const float MaxPitch = 89f;

        private Vector3 _position;
        private float _yaw;
        private float _pitch;
        private float _roll;
        private float _fov = 60f;
        private float _speedScale = 1f;

        internal Vector3 Position => _position;
        internal Quaternion Rotation => Quaternion.Euler(_pitch, _yaw, _roll);
        internal float Fov => _fov;

        /// <summary>Starts the free camera exactly where the game camera currently is.</summary>
        internal void Reset(CameraRigController rig)
        {
            // CameraState.position/rotation are written onto the rig's own transform
            // (CameraRigController.SetCameraState), so read them from there. Reading
            // sceneCam instead would double-count any local offset it has under the rig.
            Transform t = rig.transform;
            _position = t.position;

            Vector3 euler = t.eulerAngles;
            _yaw = euler.y;
            _pitch = NormalizePitch(euler.x);
            _roll = Mathf.Repeat(euler.z + 180f, 360f) - 180f;

            _fov = rig.sceneCam ? rig.sceneCam.fieldOfView : 60f;
            _speedScale = 1f;
        }

        internal void Update(float deltaTime)
        {
            UpdateLook();
            UpdatePosition(deltaTime);
            UpdateZoom();
        }

        /// <summary>Levels the camera again: drops the roll set with R + mouse back to 0.</summary>
        internal void ResetRoll()
        {
            _roll = 0f;
        }

        /// <summary>Writes the state onto the game camera.</summary>
        /// <remarks>
        /// This mirrors CameraRigController.SetCameraState, which writes to the rig's own
        /// transform. It is only needed when the rig is not updating itself - i.e. when
        /// Time.deltaTime is 0 (frozen world, paused game), because CameraRigController.LateUpdate
        /// bails out in that case. Doing it every frame as well fights the rig and makes the
        /// view wobble while the mouse moves.
        /// </remarks>
        internal void ApplyTo(CameraRigController rig)
        {
            rig.transform.SetPositionAndRotation(_position, Rotation);
            if (rig.sceneCam)
            {
                rig.sceneCam.fieldOfView = _fov;
            }
        }

        private void UpdateLook()
        {
            float mouseX = Input.GetAxisRaw("Mouse X");
            float mouseY = Input.GetAxisRaw("Mouse Y");

            // Hold R to roll the camera around its view axis (a "Dutch angle") instead of
            // looking around. Mouse to the right rolls one way, to the left the other.
            if (Input.GetKey(KeyCode.R))
            {
                float rollDelta = mouseX * FreeCamConfig.RollSensitivity.Value;
                if (!FreeCamConfig.InvertRoll.Value)
                {
                    rollDelta = -rollDelta;
                }

                _roll = Mathf.Repeat(_roll + rollDelta, 360f);
                return;
            }

            float sensitivity = FreeCamConfig.LookSensitivity.Value;
            _yaw = Mathf.Repeat(_yaw + mouseX * sensitivity, 360f);
            _pitch = Mathf.Clamp(
                _pitch + (FreeCamConfig.InvertY.Value ? mouseY : -mouseY) * sensitivity,
                -MaxPitch, MaxPitch);
        }

        private void UpdatePosition(float deltaTime)
        {
            Vector3 direction = Vector3.zero;

            if (Input.GetKey(KeyCode.W)) direction.z += 1f;
            if (Input.GetKey(KeyCode.S)) direction.z -= 1f;
            if (Input.GetKey(KeyCode.D)) direction.x += 1f;
            if (Input.GetKey(KeyCode.A)) direction.x -= 1f;
            if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.E)) direction.y += 1f;
            if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.Q)) direction.y -= 1f;

            if (direction.sqrMagnitude <= 0f)
            {
                return;
            }

            float speed = FreeCamConfig.BaseSpeed.Value * _speedScale;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                speed *= FreeCamConfig.BoostMultiplier.Value;
            }

            _position += Rotation * direction.normalized * (speed * deltaTime);
        }

        private void UpdateZoom()
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Approximately(scroll, 0f))
            {
                return;
            }

            // Alt + scroll changes the field of view, Shift + scroll changes the fly speed.
            // Ctrl stays free for "move down".
            if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
            {
                _fov = Mathf.Clamp(_fov - scroll * FreeCamConfig.FovStep.Value, MinFov, MaxFov);
            }
            else if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                _speedScale = Mathf.Clamp(
                    _speedScale * Mathf.Pow(1f + FreeCamConfig.ScrollSpeedStep.Value, scroll),
                    MinSpeedScale, MaxSpeedScale);
            }
        }

        private static float NormalizePitch(float angle)
        {
            return Mathf.Clamp(Mathf.Repeat(angle + 180f, 360f) - 180f, -MaxPitch, MaxPitch);
        }
    }
}
