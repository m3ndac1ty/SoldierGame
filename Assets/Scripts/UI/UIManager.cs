using System;
using UnityEngine;
using UnityEngine.UI;
using SoldierGame.Core;
using SoldierGame.Squad;
using SoldierGame.Levels;
using SoldierGame.Upgrades;

namespace SoldierGame.UI
{
    /// <summary>
    /// Builds and manages the entire mobile UI in code: HUD (squad count, coins,
    /// level, boss bar) plus Start, Win, Lose and Upgrade screens. Everything is
    /// generated at runtime so the game needs no authored Canvas or fonts.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private LevelManager _level;
        private SquadController _squad;

        private Canvas _canvas;
        private Font _font;
        private Sprite _white;

        // HUD
        private Text _countText;
        private Text _coinsText;
        private Text _levelText;
        private GameObject _bossBar;
        private RectTransform _bossFill;
        private Text _bossLabel;

        // Screens
        private GameObject _startScreen;
        private GameObject _winScreen;
        private GameObject _loseScreen;
        private GameObject _upgradeScreen;
        private Text _winInfoText;

        public void Init(LevelManager level, SquadController squad)
        {
            _level = level;
            _squad = squad;

            _font = ResolveFont();
            _white = BuildWhiteSprite();

            BuildCanvas();
            BuildHUD();
            BuildStartScreen();
            BuildWinScreen();
            BuildLoseScreen();
            BuildUpgradeScreen();

            // Subscriptions.
            _squad.OnCountChanged += (count, delta) => UpdateCount(count);
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnCoinsChanged += UpdateCoins;
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleState;

            UpdateCoins(CurrencyManager.Instance != null ? CurrencyManager.Instance.Coins : 0);
            UpdateLevel(_level.LevelNumber);
            ShowStart();
        }

        // ------------------------------------------------------------- state routing

        private void HandleState(GameState state)
        {
            if (state == GameState.Playing)
            {
                SetActive(_startScreen, false);
                SetActive(_winScreen, false);
                SetActive(_loseScreen, false);
                SetActive(_upgradeScreen, false);
                UpdateLevel(_level.LevelNumber);
            }
        }

        // --------------------------------------------------------------- HUD updates

        private void UpdateCount(int count)
        {
            if (_countText != null) _countText.text = count.ToString();
        }

        private void UpdateCoins(int coins)
        {
            if (_coinsText != null) _coinsText.text = "$ " + coins;
            RefreshUpgradeRows();
        }

        private void UpdateLevel(int levelNumber)
        {
            if (_levelText != null) _levelText.text = "LEVEL " + levelNumber;
        }

        public void ShowBossBar(string label)
        {
            SetActive(_bossBar, true);
            if (_bossLabel != null) _bossLabel.text = "BOSS";
            SetBossHealth(1f, 1f);
        }

        public void HideBossBar() => SetActive(_bossBar, false);

        public void SetBossHealth(float current, float max)
        {
            if (_bossFill == null) return;
            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            _bossFill.localScale = new Vector3(ratio, 1f, 1f);
        }

        // --------------------------------------------------------------- big screens

        public void ShowStart()
        {
            SetActive(_startScreen, true);
            SetActive(_winScreen, false);
            SetActive(_loseScreen, false);
            SetActive(_upgradeScreen, false);
            HideBossBar();
        }

        public void ShowWin(int remaining, int coins, float bonus)
        {
            SetActive(_winScreen, true);
            if (_winInfoText != null)
                _winInfoText.text = $"Squad: {remaining}\nBonus: x{bonus:0.#}\nCoins: +{coins}";
        }

        public void ShowLose()
        {
            SetActive(_loseScreen, true);
        }

        public void ShowUpgrades()
        {
            SetActive(_upgradeScreen, true);
            SetActive(_startScreen, false);
            RefreshUpgradeRows();
        }

        // ------------------------------------------------------------- canvas & HUD

        private void BuildCanvas()
        {
            var go = new GameObject("Canvas");
            go.transform.SetParent(transform, false);
            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();

            // An EventSystem is required for buttons to receive input.
            if (UnityEngine.EventSystems.EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        private void BuildHUD()
        {
            // Level (top-left)
            _levelText = CreateText(_canvas.transform, "LEVEL 1", 46, Color.white,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -40f), new Vector2(360f, 70f), TextAnchor.UpperLeft);

            // Coins (top-right)
            _coinsText = CreateText(_canvas.transform, "$ 0", 46, new Color(1f, 0.9f, 0.3f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-40f, -40f), new Vector2(360f, 70f), TextAnchor.UpperRight);

            // Squad count (top-centre, large)
            _countText = CreateText(_canvas.transform, "5", 90, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -110f), new Vector2(400f, 130f), TextAnchor.MiddleCenter);
            AddOutline(_countText);

            // Boss bar (below count, hidden by default)
            _bossBar = CreatePanel(_canvas.transform, new Color(0f, 0f, 0f, 0.35f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -230f), new Vector2(760f, 70f));

            var track = CreatePanel(_bossBar.transform, new Color(0.15f, 0.05f, 0.05f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(720f, 40f));

            var fill = CreatePanel(track.transform, ColorPalette.GateBad,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                Vector2.zero, new Vector2(720f, 40f));
            _bossFill = fill.GetComponent<RectTransform>();
            _bossFill.pivot = new Vector2(0f, 0.5f);

            _bossLabel = CreateText(_bossBar.transform, "BOSS", 34, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, 26f), new Vector2(300f, 40f), TextAnchor.MiddleCenter);

            SetActive(_bossBar, false);
        }

        // ---------------------------------------------------------------- start menu

        private void BuildStartScreen()
        {
            _startScreen = CreateFullscreen(new Color(0.1f, 0.14f, 0.22f, 0.75f));

            CreateText(_startScreen.transform, "SOLDIER RUSH", 88, Color.white,
                new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f),
                Vector2.zero, new Vector2(900f, 160f), TextAnchor.MiddleCenter);

            CreateText(_startScreen.transform, "Drag to move • Shoot • Pick the best gates • Grow your army • Beat the boss",
                34, new Color(1f, 1f, 1f, 0.85f),
                new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.6f),
                Vector2.zero, new Vector2(820f, 200f), TextAnchor.UpperCenter);

            CreateButton(_startScreen.transform, "PLAY", ColorPalette.GateGood,
                new Vector2(0.5f, 0.4f), new Vector2(0f, -0f), new Vector2(560f, 150f),
                () => { AudioManager.Instance?.PlayClick(); _level.StartRun(); });

            CreateButton(_startScreen.transform, "UPGRADES", new Color(0.25f, 0.5f, 0.9f),
                new Vector2(0.5f, 0.4f), new Vector2(0f, -180f), new Vector2(560f, 130f),
                () => { AudioManager.Instance?.PlayClick(); ShowUpgrades(); });
        }

        // ----------------------------------------------------------------- win/lose

        private void BuildWinScreen()
        {
            _winScreen = CreateFullscreen(new Color(0.1f, 0.25f, 0.14f, 0.8f));

            CreateText(_winScreen.transform, "VICTORY!", 96, new Color(0.5f, 1f, 0.6f),
                new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f),
                Vector2.zero, new Vector2(900f, 160f), TextAnchor.MiddleCenter);

            _winInfoText = CreateText(_winScreen.transform, "", 44, Color.white,
                new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f),
                Vector2.zero, new Vector2(700f, 260f), TextAnchor.UpperCenter);

            CreateButton(_winScreen.transform, "NEXT LEVEL", ColorPalette.GateGood,
                new Vector2(0.5f, 0.3f), new Vector2(0f, 0f), new Vector2(560f, 150f),
                () => { AudioManager.Instance?.PlayClick(); _level.StartRun(); });

            CreateButton(_winScreen.transform, "UPGRADES", new Color(0.25f, 0.5f, 0.9f),
                new Vector2(0.5f, 0.3f), new Vector2(0f, -180f), new Vector2(560f, 130f),
                () => { AudioManager.Instance?.PlayClick(); SetActive(_winScreen, false); ShowUpgrades(); });
        }

        private void BuildLoseScreen()
        {
            _loseScreen = CreateFullscreen(new Color(0.28f, 0.1f, 0.12f, 0.8f));

            CreateText(_loseScreen.transform, "DEFEATED", 92, new Color(1f, 0.5f, 0.5f),
                new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f),
                Vector2.zero, new Vector2(900f, 160f), TextAnchor.MiddleCenter);

            CreateText(_loseScreen.transform, "Your squad was wiped out.",
                40, new Color(1f, 1f, 1f, 0.85f),
                new Vector2(0.5f, 0.54f), new Vector2(0.5f, 0.54f), new Vector2(0.5f, 0.54f),
                Vector2.zero, new Vector2(760f, 100f), TextAnchor.MiddleCenter);

            CreateButton(_loseScreen.transform, "RETRY", ColorPalette.GateBad,
                new Vector2(0.5f, 0.34f), new Vector2(0f, 0f), new Vector2(560f, 150f),
                () => { AudioManager.Instance?.PlayClick(); _level.StartRun(); });

            CreateButton(_loseScreen.transform, "UPGRADES", new Color(0.25f, 0.5f, 0.9f),
                new Vector2(0.5f, 0.34f), new Vector2(0f, -180f), new Vector2(560f, 130f),
                () => { AudioManager.Instance?.PlayClick(); SetActive(_loseScreen, false); ShowUpgrades(); });
        }

        // ----------------------------------------------------------------- upgrades

        private UpgradeRow[] _rows;

        private class UpgradeRow
        {
            public UpgradeType type;
            public Text info;
            public Text buttonLabel;
            public Button button;
        }

        private void BuildUpgradeScreen()
        {
            _upgradeScreen = CreateFullscreen(new Color(0.12f, 0.14f, 0.2f, 0.95f));

            CreateText(_upgradeScreen.transform, "UPGRADES", 72, Color.white,
                new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.9f),
                Vector2.zero, new Vector2(700f, 120f), TextAnchor.MiddleCenter);

            var types = (UpgradeType[])Enum.GetValues(typeof(UpgradeType));
            _rows = new UpgradeRow[types.Length];

            float startY = 0.72f;
            float step = 0.13f;
            for (int i = 0; i < types.Length; i++)
            {
                float y = startY - i * step;
                var type = types[i];

                var rowPanel = CreatePanel(_upgradeScreen.transform, new Color(1f, 1f, 1f, 0.06f),
                    new Vector2(0.5f, y), new Vector2(0.5f, y), new Vector2(0.5f, y),
                    Vector2.zero, new Vector2(900f, 180f));

                var info = CreateText(rowPanel.transform, "", 36, Color.white,
                    new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                    new Vector2(40f, 0f), new Vector2(520f, 160f), TextAnchor.MiddleLeft);

                var row = new UpgradeRow { type = type, info = info };

                var btnGo = CreateButton(rowPanel.transform, "", ColorPalette.GateGood,
                    new Vector2(1f, 0.5f), new Vector2(-40f, 0f), new Vector2(300f, 130f),
                    () => { AudioManager.Instance?.PlayClick(); PurchaseUpgrade(row.type); });
                // Re-anchor the button to the right side of the row.
                var brt = btnGo.GetComponent<RectTransform>();
                brt.anchorMin = brt.anchorMax = new Vector2(1f, 0.5f);
                brt.pivot = new Vector2(1f, 0.5f);
                brt.anchoredPosition = new Vector2(-40f, 0f);

                row.button = btnGo.GetComponent<Button>();
                row.buttonLabel = btnGo.GetComponentInChildren<Text>();
                _rows[i] = row;
            }

            CreateButton(_upgradeScreen.transform, "BACK", new Color(0.6f, 0.6f, 0.65f),
                new Vector2(0.5f, 0.08f), new Vector2(0f, 0f), new Vector2(500f, 130f),
                () => { AudioManager.Instance?.PlayClick(); SetActive(_upgradeScreen, false); ShowStart(); });

            SetActive(_upgradeScreen, false);
        }

        private void PurchaseUpgrade(UpgradeType type)
        {
            if (UpgradeManager.Instance == null) return;
            UpgradeManager.Instance.TryPurchase(type);
            RefreshUpgradeRows();
        }

        private void RefreshUpgradeRows()
        {
            if (_rows == null || UpgradeManager.Instance == null) return;
            var um = UpgradeManager.Instance;

            foreach (var row in _rows)
            {
                if (row == null) continue;
                int level = um.GetLevel(row.type);
                float value = um.GetValue(row.type);
                row.info.text = $"{um.GetDisplayName(row.type)}\nLv {level}/{um.GetMaxLevel(row.type)}  •  {value:0.#}{um.GetUnit(row.type)}";

                if (um.IsMaxed(row.type))
                {
                    row.buttonLabel.text = "MAX";
                    row.button.interactable = false;
                }
                else
                {
                    int cost = um.GetNextCost(row.type);
                    row.buttonLabel.text = "$ " + cost;
                    row.button.interactable = CurrencyManager.Instance != null && CurrencyManager.Instance.CanAfford(cost);
                }
            }
        }

        // ------------------------------------------------------------- UI factory

        private Font ResolveFont() => FontProvider.Default;

        private Sprite BuildWhiteSprite()
        {
            var tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }

        private GameObject CreateFullscreen(Color color)
        {
            var go = CreatePanel(_canvas.transform, color,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private GameObject CreatePanel(Transform parent, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject("Panel", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.sprite = _white;
            img.color = color;
            return go;
        }

        private Text CreateText(Transform parent, string text, int fontSize, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPos, Vector2 size, TextAnchor alignment)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var t = go.AddComponent<Text>();
            t.font = _font;
            t.text = text;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = alignment;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private void AddOutline(Text t)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.6f);
            o.effectDistance = new Vector2(3f, -3f);
        }

        private GameObject CreateButton(Transform parent, string label, Color color,
            Vector2 anchor, Vector2 anchoredPos, Vector2 size, Action onClick)
        {
            var go = new GameObject("Button", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.sprite = _white;
            img.color = color;

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null) btn.onClick.AddListener(() => onClick());

            CreateText(go.transform, label, 44, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter);

            return go;
        }

        private void SetActive(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }
    }
}
