using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;
using SoldierGame.Player;
using SoldierGame.Squad;
using SoldierGame.Gates;
using SoldierGame.Enemies;
using SoldierGame.Upgrades;
using SoldierGame.UI;

namespace SoldierGame.Levels
{
    /// <summary>
    /// Builds the level world (road, scenery, gates, barrels, enemies, boss) from a
    /// <see cref="LevelData"/> and drives level flow: starting a run, triggering the
    /// boss fight when the squad arrives, and handing win/lose to the UI. Rebuilds
    /// everything on restart so retries are clean.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Tooltip("How far before the boss the squad stops and the fight begins.")]
        public float bossStopDistance = 7f;

        [Tooltip("Optional authored level assets. If empty, LevelLibrary (code) is used.")]
        public Config.LevelConfigSO[] levelConfigs;

        private SquadController _squad;
        private UIManager _ui;

        private Transform _levelRoot;
        private LevelData _data;
        private Boss _boss;
        private bool _bossActivated;
        private int _levelIndex;

        public LevelData CurrentData => _data;
        public int LevelNumber => _levelIndex + 1;

        public void Init(SquadController squad, UIManager ui)
        {
            _squad = squad;
            _ui = ui;

            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleStateChanged;

            _levelIndex = SaveManager.GetLevelIndex() % LevelCount;
            _data = GetLevel(_levelIndex);
        }

        /// <summary>Number of available levels (authored assets take priority over code).</summary>
        private int LevelCount =>
            (levelConfigs != null && levelConfigs.Length > 0) ? levelConfigs.Length : Mathf.Max(1, LevelLibrary.Count);

        private LevelData GetLevel(int index)
        {
            if (levelConfigs != null && levelConfigs.Length > 0)
                return levelConfigs[Mathf.Clamp(index, 0, levelConfigs.Length - 1)].ToLevelData();
            return LevelLibrary.Get(index);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        // ------------------------------------------------------------- run lifecycle

        /// <summary>Resets the squad and builds fresh level content, then starts play.</summary>
        public void StartRun()
        {
            _levelIndex = SaveManager.GetLevelIndex() % LevelCount;
            _data = GetLevel(_levelIndex);

            ClearLevel();
            BuildEnvironment();
            BuildContent();

            // Place squad at the start and give it its upgraded starting size.
            _squad.transform.position = new Vector3(0f, 0f, 0f);
            _squad.SetMovementLocked(false);
            _bossActivated = false;

            float half = _data.roadWidth * 0.5f;
            _squad.laneHalfWidth = half - 0.8f;
            _squad.formationHalfWidth = Mathf.Min(3.2f, half - 1.2f);

            int startCount = UpgradeManager.Instance != null ? UpgradeManager.Instance.StartingSoldiers : 5;
            _squad.Init(startCount, _squad.GetComponent<PlayerInputController>());

            // Apply upgraded combat stats to the shooter.
            ApplyUpgradesToShooter();
            ApplyUpgradesToMovement();

            _ui.HideBossBar();
            GameManager.Instance.StartLevel();
        }

        private void ApplyUpgradesToShooter()
        {
            var shooter = _squad.Shooter;
            if (shooter == null || UpgradeManager.Instance == null) return;
            shooter.fireRate = UpgradeManager.Instance.FireRate;
            shooter.damagePerBullet = UpgradeManager.Instance.BulletDamage;
        }

        private void ApplyUpgradesToMovement()
        {
            if (UpgradeManager.Instance == null) return;
            _squad.runSpeed = UpgradeManager.Instance.MoveSpeed;
        }

        private void ClearLevel()
        {
            if (_levelRoot != null) Destroy(_levelRoot.gameObject);
            _levelRoot = new GameObject("LevelRoot").transform;
            _boss = null;
        }

        // ---------------------------------------------------------------- world build

        private void BuildEnvironment()
        {
            float half = _data.roadWidth * 0.5f;
            float startZ = -8f;
            float endZ = _data.length + 12f;
            float len = endZ - startZ;
            float midZ = (startZ + endZ) * 0.5f;

            // Water base (the danger below/around the bridge).
            var water = PrimitiveFactory.Create(PrimitiveType.Cube, "Water", ColorPalette.Water, _levelRoot);
            water.transform.localScale = new Vector3(60f, 0.5f, len);
            water.transform.position = new Vector3(0f, -0.6f, midZ);

            // Road / bridge.
            var road = PrimitiveFactory.Create(PrimitiveType.Cube, "Road", ColorPalette.Road, _levelRoot);
            road.transform.localScale = new Vector3(_data.roadWidth, 0.4f, len);
            road.transform.position = new Vector3(0f, -0.2f, midZ);

            // Centre stripe.
            var stripe = PrimitiveFactory.Create(PrimitiveType.Cube, "Stripe", ColorPalette.RoadStripe, _levelRoot);
            stripe.transform.localScale = new Vector3(0.25f, 0.42f, len);
            stripe.transform.position = new Vector3(0f, -0.19f, midZ);

            // Grass shoulders.
            for (int side = -1; side <= 1; side += 2)
            {
                var grass = PrimitiveFactory.Create(PrimitiveType.Cube, "Grass", ColorPalette.Grass, _levelRoot);
                grass.transform.localScale = new Vector3(6f, 0.45f, len);
                grass.transform.position = new Vector3(side * (half + 3f), -0.18f, midZ);
            }

            // Decorative "crocodiles" in the water as ambient danger.
            for (int i = 0; i < 8; i++)
            {
                float z = Mathf.Lerp(startZ + 6f, endZ - 6f, i / 7f);
                float x = (i % 2 == 0 ? -1f : 1f) * (half + 8f);
                var croc = PrimitiveFactory.Create(PrimitiveType.Capsule, "Croc", new Color(0.15f, 0.35f, 0.2f), _levelRoot);
                croc.transform.localScale = new Vector3(0.8f, 0.5f, 2.2f);
                croc.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                croc.transform.position = new Vector3(x, -0.1f, z);
            }

            // Finish arch behind the boss.
            var arch = PrimitiveFactory.Create(PrimitiveType.Cube, "Finish", ColorPalette.RoadStripe, _levelRoot);
            arch.transform.localScale = new Vector3(_data.roadWidth, 0.3f, 0.5f);
            arch.transform.position = new Vector3(0f, 0.05f, _data.length + 2f);
        }

        private void BuildContent()
        {
            // Gates.
            foreach (var row in _data.gateRows)
            {
                foreach (var choice in row.choices)
                {
                    var gate = Gate.Build(_levelRoot, choice.type, choice.value, choice.width);
                    gate.transform.position = new Vector3(choice.laneX, 0f, row.z);
                }
            }

            // Barrels.
            foreach (var b in _data.barrels)
            {
                var barrel = Barrel.Build(_levelRoot, b.health, _squad, b.rewardSoldiers);
                barrel.transform.position = new Vector3(b.laneX, 0f, b.z);
            }

            // Enemies.
            foreach (var e in _data.enemies)
            {
                var enemy = Enemy.Build(_levelRoot, e.health, e.contactDamage);
                enemy.transform.position = new Vector3(e.laneX, 0f, e.z);
            }

            // Boss at the finish line.
            _boss = Boss.Build(_levelRoot, _data.bossHealth, _squad,
                _data.bossAttackInterval, _data.bossAttackDamage);
            _boss.transform.position = new Vector3(0f, 0f, _data.length);
            _boss.OnHealthChanged += (h, m) => _ui.SetBossHealth(h, m);
        }

        // ---------------------------------------------------------------- boss trigger

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            if (_bossActivated || _boss == null) return;

            if (_squad.ForwardZ >= _data.length - bossStopDistance)
            {
                _bossActivated = true;
                _squad.SetMovementLocked(true);
                _boss.Activate();
                _ui.ShowBossBar(_data.name);
                EffectsManager.Instance?.AddTrauma(0.2f);
            }
        }

        // ------------------------------------------------------------------- outcomes

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Win) HandleWin();
            else if (state == GameState.Lose) HandleLose();
        }

        private void HandleWin()
        {
            int remaining = _squad.Count;
            float bonus = remaining >= 200 ? 3f : remaining >= 100 ? 2f : 1f;
            int coins = Mathf.RoundToInt(remaining * _data.coinsPerSoldier * bonus);

            CurrencyManager.Instance?.Add(coins);
            AudioManager.Instance?.PlayWin();

            // Advance to the next level for the next run.
            SaveManager.SetLevelIndex((_levelIndex + 1) % LevelCount);

            _ui.HideBossBar();
            _ui.ShowWin(remaining, coins, bonus);
        }

        private void HandleLose()
        {
            AudioManager.Instance?.PlayLose();
            _ui.HideBossBar();
            _ui.ShowLose();
        }
    }
}
