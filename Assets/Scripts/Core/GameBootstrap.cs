using UnityEngine;
using SoldierGame.Combat;
using SoldierGame.Player;
using SoldierGame.Squad;
using SoldierGame.Levels;
using SoldierGame.UI;
using SoldierGame.Upgrades;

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
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColorPalette.Sky;
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            camGo.AddComponent<AudioListener>();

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
            light.color = Color.white;
            light.intensity = 1.0f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientLight = new Color(0.7f, 0.7f, 0.75f);
        }
    }
}
