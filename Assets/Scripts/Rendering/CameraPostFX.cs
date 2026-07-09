using UnityEngine;

namespace SoldierGame.Rendering
{
    /// <summary>
    /// Drives the custom PostFX shader (bloom + colour grade + vignette) via
    /// OnRenderImage. Runs in the built-in render pipeline with no external
    /// packages, and is tuned for the bright, glossy hyper-casual look. Bloom is
    /// computed at half resolution for cheap mobile cost.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [ExecuteAlways]
    public class CameraPostFX : MonoBehaviour
    {
        [Header("Bloom")]
        [Range(0f, 2f)] public float threshold = 1.0f;
        [Range(0f, 1f)] public float softKnee = 0.6f;
        [Range(0f, 4f)] public float intensity = 1.15f;
        [Range(1, 4)] public int blurIterations = 3;
        [Range(1, 4)] public int downsample = 2;

        [Header("Grade")]
        [Range(0.5f, 2f)] public float exposure = 1.05f;
        [Range(0.5f, 2f)] public float contrast = 1.08f;
        [Range(0f, 2f)] public float saturation = 1.22f;
        public Color tint = new Color(1.02f, 1.0f, 0.98f, 1f);

        [Header("Vignette")]
        [Range(0f, 1f)] public float vignette = 0.35f;
        [Range(0f, 0.75f)] public float vignetteSoftness = 0.25f;

        private Material _mat;
        private Camera _cam;

        private void OnEnable()
        {
            _cam = GetComponent<Camera>();
            _cam.allowHDR = true; // needed for bright emissive to bloom nicely
            EnsureMaterial();
        }

        private void EnsureMaterial()
        {
            if (_mat != null) return;
            var shader = Shader.Find("Hidden/SoldierGame/PostFX");
            if (shader == null)
            {
                enabled = false;
                Debug.LogWarning("PostFX shader not found; disabling CameraPostFX.");
                return;
            }
            _mat = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            EnsureMaterial();
            if (_mat == null) { Graphics.Blit(src, dst); return; }

            _mat.SetFloat("_Threshold", threshold);
            _mat.SetFloat("_SoftKnee", softKnee);
            _mat.SetFloat("_Intensity", intensity);
            _mat.SetFloat("_Exposure", exposure);
            _mat.SetFloat("_Contrast", contrast);
            _mat.SetFloat("_Saturation", saturation);
            _mat.SetColor("_Tint", tint);
            _mat.SetFloat("_Vignette", vignette);
            _mat.SetFloat("_VignetteSoft", vignetteSoftness);

            int w = Mathf.Max(1, src.width >> downsample);
            int h = Mathf.Max(1, src.height >> downsample);
            var format = src.format;

            // Prefilter (bright pass) into half/quarter-res buffer.
            RenderTexture bright = RenderTexture.GetTemporary(w, h, 0, format);
            Graphics.Blit(src, bright, _mat, 0);

            // Ping-pong separable blur.
            RenderTexture a = bright;
            RenderTexture b = RenderTexture.GetTemporary(w, h, 0, format);
            for (int i = 0; i < blurIterations; i++)
            {
                _mat.SetVector("_BlurDir", new Vector2(1f, 0f));
                Graphics.Blit(a, b, _mat, 1);
                _mat.SetVector("_BlurDir", new Vector2(0f, 1f));
                Graphics.Blit(b, a, _mat, 1);
            }

            // Composite bloom + grade over the original.
            _mat.SetTexture("_BloomTex", a);
            Graphics.Blit(src, dst, _mat, 2);

            RenderTexture.ReleaseTemporary(a);
            RenderTexture.ReleaseTemporary(b);
        }
    }
}
