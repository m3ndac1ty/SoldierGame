using UnityEngine;
using SoldierGame.Combat;
using SoldierGame.Player;
using SoldierGame.Squad;
using SoldierGame.Levels;
using SoldierGame.UI;
using SoldierGame.Upgrades;
using SoldierGame.Rendering;

namespace SoldierGame.Core
{
    /// <summary>
    /// Single entry point that constructs the whole game at runtime and wires the
    /// systems together. The Main scene contains just one GameObject with this
    /// component, so pressing Play builds a fully playable game with zero manual
    /// scene setup. Swapping in authored prefabs/scenes later is a drop-in change.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Global")]
        public int targetFrameRate = 60;

        private void Awake()
        {
            // Mobile presentation defaults.
            Screen.orientation = ScreenOrientation.Portrait;
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Input.multiTouchEnabled = true;
        }

        private void Start()
        {
            var systems = new GameObject("Systems");

            // Core singletons.
            systems.AddComponent<GameManager>();
            systems.AddComponent<AudioManager>();
            systems.AddComponent<EffectsManager>();
            systems.AddComponent<CurrencyManager>();
            systems.AddComponent<UpgradeManager>();

            // Camera rig (rig follows the squad; child camera receives shake).
            BuildCamera(out var cameraController);
            BuildLight();

            // Squad + input.
            var squadGo = new GameObject("Squad");
            var input = squadGo.AddComponent<PlayerInputController>();
            var squad = squadGo.AddComponent<SquadController>();

            cameraController.target = squadGo.transform;

            // Managers that need references.
            var uiGo = new GameObject("UIManager");
            var ui = uiGo.AddComponent<UIManager>();

            var levelGo = new GameObject("LevelManager");
            var level = levelGo.AddComponent<LevelManager>();

            // Order matters: level first (so UI can query it), then UI.
            level.Init(squad, ui);
            ui.Init(level, squad);

            // Start on the menu.
            GameManager.Instance.SetState(GameState.Ready);
        }

        private Camera BuildCamera(out CameraController controller)
        {
            var rig = new GameObject("CameraRig");
            controller = rig.AddComponent<CameraController>();

            var camGo = new GameObject("MainCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(rig.transform, false);

            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = ColorPalette.Sky;
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 250f;
            cam.allowHDR = true;
            camGo.AddComponent<AudioListener>();

            // Glossy post-processing: bloom + colour grade + vignette.
            camGo.AddComponent<CameraPostFX>();

            // Feed the child camera to the effects manager for screen shake.
            // (EffectsManager was AddComponent'd just above, so its Awake has run.)
            EffectsManager.Instance?.SetCamera(camGo.transform);

            return cam;
        }

        private void BuildLight()
        {
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);   // warm key light
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.55f;                 // soft, not harsh
            light.shadowBias = 0.03f;
            light.shadowNormalBias = 0.4f;
            lightGo.transform.rotation = Quaternion.Euler(48f, -34f, 0f);

            // Soft shadow quality tuned for mobile depth without cost.
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.High;
            QualitySettings.shadowDistance = 70f;
            QualitySettings.shadowCascades = 2;

            // Gradient sky via the built-in procedural skybox.
            var skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                var sky = new Material(skyShader);
                if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", new Color(0.45f, 0.7f, 1f));
                if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", new Color(0.55f, 0.6f, 0.7f));
                if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", 0.85f);
                if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", 1.15f);
                RenderSettings.skybox = sky;
                RenderSettings.sun = light;
            }

            // Cool-to-warm ambient gradient + gentle depth fog.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.72f, 0.82f, 0.95f);
            RenderSettings.ambientEquatorColor = new Color(0.6f, 0.62f, 0.62f);
            RenderSettings.ambientGroundColor = new Color(0.4f, 0.4f, 0.42f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.72f, 0.85f, 1f);
            RenderSettings.fogStartDistance = 45f;
            RenderSettings.fogEndDistance = 160f;

            DynamicGI.UpdateEnvironment();
        }
    }
}
