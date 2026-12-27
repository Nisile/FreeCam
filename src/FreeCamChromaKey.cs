using UnityEngine;
using UnityEngine.Rendering;

namespace FreeCam
{
    /// <summary>
    /// A flat, unlit, pure-colour quad ("green screen") placed in the world in front of the
    /// camera so it ends up behind the subject in a photo and can be keyed out later
    /// (Photoshop Color Range / Magic Wand, OBS chroma key, etc.).
    ///
    /// It is a plain primitive with no collider, no shadows and no script, so it neither
    /// blocks gameplay nor costs anything until the key is pressed.
    /// </summary>
    internal sealed class FreeCamChromaKey
    {
        // Photo-backdrop palette: two greens, two blues and magenta.
        private static readonly Color[] Colors =
        {
            new Color(0f, 1f, 0f, 1f),           // #00FF00
            new Color(0f, 177f / 255f, 64f / 255f, 1f),  // #00B140
            new Color(0f, 0f, 1f, 1f),           // #0000FF
            new Color(0f, 71f / 255f, 187f / 255f, 1f),  // #0047BB
            new Color(1f, 0f, 1f, 1f),           // #FF00FF
        };

        private static readonly string[] ColorNames =
        {
            "#00FF00",
            "#00B140",
            "#0000FF",
            "#0047BB",
            "#FF00FF",
        };

        // Unlit/Color is the ideal flat colour shader; Sprites/Default is built into every
        // Unity player's always-included shaders, so it is the reliable fallback.
        private static readonly string[] ShaderNames =
        {
            "Unlit/Color",
            "Sprites/Default",
            "UI/Default",
            "Standard",
        };

        private GameObject _backdrop;
        private Material _material;
        private int _colorIndex;

        internal bool IsPlaced => _backdrop != null;
        internal string ColorName => ColorNames[_colorIndex];
        private Color CurrentColor => Colors[_colorIndex];

        /// <summary>
        /// Steps to the next palette colour: #00FF00, #00B140, #0000FF, #0047BB, #FF00FF
        /// and back to the start.
        /// </summary>
        internal void CycleColor()
        {
            _colorIndex = (_colorIndex + 1) % Colors.Length;
            ApplyColor();
        }

        /// <summary>
        /// Places the quad in front of the camera, facing it and sized to cover the frame at
        /// the chosen distance. It then stays in the world so the camera can be flown around
        /// to compose the shot.
        /// </summary>
        internal bool Place(
            Vector3 cameraPosition,
            Quaternion cameraRotation,
            float verticalFov,
            float aspect,
            float distance)
        {
            Destroy();

            Shader shader = FindShader();
            if (shader == null)
            {
                return false;
            }

            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "FreeCamChromaKey";

            // No collider: the backdrop must not block movement, shots or interaction.
            Collider collider = quad.GetComponent<Collider>();
            if (collider)
            {
                Object.Destroy(collider);
            }

            MeshRenderer renderer = quad.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

            Material material = new Material(shader)
            {
                name = "FreeCamChromaKey (runtime)",
            };
            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", CurrentColor);
            }
            renderer.sharedMaterial = material;

            float distanceSafe = Mathf.Max(distance, 0.1f);
            float aspectSafe = aspect > 0f ? aspect : 1f;
            // Sized to cover the frame at the chosen distance with a 15% margin, tripled:
            // the canvas is 3x bigger than the original screen-covering size.
            float height = 2f * distanceSafe * Mathf.Tan(verticalFov * 0.5f * Mathf.Deg2Rad) * 1.15f * 3f;

            // Unity's Quad is 1x1 in the XY plane with its visible side facing local -Z,
            // so the camera's own rotation makes it face the camera head-on.
            quad.transform.SetPositionAndRotation(
                cameraPosition + cameraRotation * Vector3.forward * distanceSafe,
                cameraRotation);
            quad.transform.localScale = new Vector3(height * aspectSafe, height, 1f);

            _backdrop = quad;
            _material = material;
            return true;
        }

        /// <summary>
        /// Drops runtime objects left behind after the backdrop GameObject was destroyed
        /// by a scene change.
        /// </summary>
        internal void CleanupIfLost()
        {
            if (_backdrop == null && _material != null)
            {
                Object.Destroy(_material);
                _material = null;
            }
        }

        internal void Destroy()
        {
            if (_backdrop != null)
            {
                Object.Destroy(_backdrop);
            }

            if (_material != null)
            {
                Object.Destroy(_material);
            }

            _backdrop = null;
            _material = null;
        }

        private void ApplyColor()
        {
            if (_material != null && _material.HasProperty("_Color"))
            {
                _material.SetColor("_Color", CurrentColor);
            }
        }

        private static Shader FindShader()
        {
            for (int i = 0; i < ShaderNames.Length; i++)
            {
                Shader shader = Shader.Find(ShaderNames[i]);
                if (shader != null)
                {
                    return shader;
                }
            }

            return null;
        }
    }
}
