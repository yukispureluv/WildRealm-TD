using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace WildRealm
{
    public enum GameDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    public static class GameMenuState
    {
        private const string MusicVolumeKey = "WildRealm.MusicVolume";
        private const string DifficultyKey = "WildRealm.Difficulty";

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicVolumeKey, 0.75f);
            set
            {
                float clamped = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(MusicVolumeKey, clamped);
                PlayerPrefs.Save();
                AudioListener.volume = clamped;
            }
        }

        public static GameDifficulty Difficulty
        {
            get => (GameDifficulty)PlayerPrefs.GetInt(DifficultyKey, (int)GameDifficulty.Easy);
            set
            {
                PlayerPrefs.SetInt(DifficultyKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static int StartingGold
        {
            get
            {
                switch (Difficulty)
                {
                    case GameDifficulty.Easy:
                        return 200;
                    case GameDifficulty.Hard:
                        return 100;
                    default:
                        return 150;
                }
            }
        }

        public static int StartingLives
        {
            get
            {
                switch (Difficulty)
                {
                    case GameDifficulty.Easy:
                        return 25;
                    case GameDifficulty.Hard:
                        return 12;
                    default:
                        return 20;
                }
            }
        }

        public static float EnemyHealthMultiplier
        {
            get
            {
                switch (Difficulty)
                {
                    case GameDifficulty.Easy:
                        return 0.85f;
                    case GameDifficulty.Hard:
                        return 1.3f;
                    default:
                        return 1f;
                }
            }
        }

        public static float EnemySpeedMultiplier
        {
            get
            {
                switch (Difficulty)
                {
                    case GameDifficulty.Easy:
                        return 0.9f;
                    case GameDifficulty.Hard:
                        return 1.15f;
                    default:
                        return 1f;
                }
            }
        }

        public static float EnemyRewardMultiplier
        {
            get
            {
                switch (Difficulty)
                {
                    case GameDifficulty.Easy:
                        return 1.15f;
                    case GameDifficulty.Hard:
                        return 0.9f;
                    default:
                        return 1f;
                }
            }
        }

        public static float SpawnIntervalMultiplier
        {
            get
            {
                switch (Difficulty)
                {
                    case GameDifficulty.Easy:
                        return 1.1f;
                    case GameDifficulty.Hard:
                        return 0.85f;
                    default:
                        return 1f;
                }
            }
        }
    }

    public class MainMenuController : MonoBehaviour
    {
        private Canvas canvas;
        private GameObject rootPanel;
        private GameObject mainPanel;
        private GameObject difficultyPanel;
        private GameObject levelOverviewPanel;
        private GameObject settingsPanel;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Object.FindFirstObjectByType<MainMenuController>() != null)
                return;

            GameObject controllerObject = new GameObject("MainMenuController");
            controllerObject.AddComponent<MainMenuController>();
        }

        private void Awake()
        {
            AudioListener.volume = GameMenuState.MusicVolume;
            EnsureEventSystem();
            BuildMenu();
            Time.timeScale = 0f;
        }

        private void OnDestroy()
        {
            if (Time.timeScale == 0f)
                Time.timeScale = 1f;
        }

        private void BuildMenu()
        {
            GameObject canvasObject = new GameObject("MainMenuCanvas");
            canvasObject.transform.SetParent(transform, false);

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            rootPanel = CreatePanel("Root", canvas.transform, new Color(0.1f, 0.16f, 0.12f, 0.92f));
            StretchRect(rootPanel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            CreateBackground(rootPanel.transform);

            mainPanel = CreateCenteredPanel("MainPanel", rootPanel.transform, new Vector2(760f, 700f));
            difficultyPanel = CreateCenteredPanel("DifficultyPanel", rootPanel.transform, new Vector2(760f, 620f));
            levelOverviewPanel = CreateCenteredPanel("LevelOverviewPanel", rootPanel.transform, new Vector2(760f, 620f));
            settingsPanel = CreateCenteredPanel("SettingsPanel", rootPanel.transform, new Vector2(760f, 620f));

            BuildMainPanel();
            BuildDifficultyPanel();
            BuildLevelOverviewPanel();
            BuildSettingsPanel();

            ShowPanel(mainPanel);
        }

        private void BuildMainPanel()
        {
            VerticalLayoutGroup layout = mainPanel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.padding = new RectOffset(60, 60, 50, 50);
            layout.spacing = 24;
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = mainPanel.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            CreateLogo(mainPanel.transform);
            CreateText("Subtitle", mainPanel.transform, "Verteidige den Bauernhof mit deinen Eichhoernchen.", 24, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.92f, 0.95f, 0.9f));
            CreateSpacer(mainPanel.transform, 24f);

            CreateMenuButton(mainPanel.transform, "Neues Spiel", () => ShowPanel(difficultyPanel));
            CreateMenuButton(mainPanel.transform, "Level Uebersicht", () => ShowPanel(levelOverviewPanel));
            CreateMenuButton(mainPanel.transform, "Einstellungen", () => ShowPanel(settingsPanel));
        }

        private void BuildDifficultyPanel()
        {
            VerticalLayoutGroup layout = difficultyPanel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.padding = new RectOffset(60, 60, 50, 50);
            layout.spacing = 20;
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;

            CreateText("DifficultyTitle", difficultyPanel.transform, "Schwierigkeit waehlen", 44, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(1f, 0.93f, 0.72f));
            CreateText("DifficultyInfo", difficultyPanel.transform, "Waehle aus, wie hart die Farm verteidigt werden soll.", 22, FontStyle.Normal, TextAnchor.MiddleCenter, Color.white);
            CreateSpacer(difficultyPanel.transform, 20f);

            CreateMenuButton(difficultyPanel.transform, "Easy", () => StartGame(GameDifficulty.Easy), new Color(0.45f, 0.74f, 0.41f));
            CreateMenuButton(difficultyPanel.transform, "Medium", () => StartGame(GameDifficulty.Medium), new Color(0.89f, 0.67f, 0.24f));
            CreateMenuButton(difficultyPanel.transform, "Hard", () => StartGame(GameDifficulty.Hard), new Color(0.82f, 0.33f, 0.28f));
            CreateSpacer(difficultyPanel.transform, 16f);
            CreateMenuButton(difficultyPanel.transform, "Zurueck", () => ShowPanel(mainPanel), new Color(0.35f, 0.38f, 0.44f));
        }

        private void BuildLevelOverviewPanel()
        {
            VerticalLayoutGroup layout = levelOverviewPanel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.padding = new RectOffset(60, 60, 50, 50);
            layout.spacing = 18;
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;

            CreateText("LevelsTitle", levelOverviewPanel.transform, "Level Uebersicht", 44, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(1f, 0.93f, 0.72f));
            CreateText("LevelsInfo", levelOverviewPanel.transform, "Aktuell verfuegbar:", 24, FontStyle.Normal, TextAnchor.MiddleCenter, Color.white);
            CreateMenuButton(levelOverviewPanel.transform, "Level 1 - Farm", () => ShowPanel(difficultyPanel), new Color(0.52f, 0.68f, 0.33f));
            CreateText("LevelsHint", levelOverviewPanel.transform, "Weitere Level koennen spaeter hier ergaenzt werden.", 20, FontStyle.Italic, TextAnchor.MiddleCenter, new Color(0.86f, 0.88f, 0.82f));
            CreateSpacer(levelOverviewPanel.transform, 16f);
            CreateMenuButton(levelOverviewPanel.transform, "Zurueck", () => ShowPanel(mainPanel), new Color(0.35f, 0.38f, 0.44f));
        }

        private void BuildSettingsPanel()
        {
            VerticalLayoutGroup layout = settingsPanel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.padding = new RectOffset(60, 60, 50, 50);
            layout.spacing = 18;
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;

            CreateText("SettingsTitle", settingsPanel.transform, "Einstellungen", 44, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(1f, 0.93f, 0.72f));
            CreateText("MusicLabel", settingsPanel.transform, "Musiklautstaerke", 26, FontStyle.Normal, TextAnchor.MiddleCenter, Color.white);

            Slider slider = CreateSlider(settingsPanel.transform, GameMenuState.MusicVolume);
            slider.onValueChanged.AddListener(SetMusicVolume);

            Text valueText = CreateText("MusicValue", settingsPanel.transform, $"{Mathf.RoundToInt(GameMenuState.MusicVolume * 100f)}%", 22, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.92f, 0.95f, 0.9f));
            slider.onValueChanged.AddListener(value => valueText.text = $"{Mathf.RoundToInt(value * 100f)}%");

            CreateSpacer(settingsPanel.transform, 16f);
            CreateMenuButton(settingsPanel.transform, "Zurueck", () => ShowPanel(mainPanel), new Color(0.35f, 0.38f, 0.44f));
        }

        private void StartGame(GameDifficulty difficulty)
        {
            GameMenuState.Difficulty = difficulty;
            Time.timeScale = 1f;
            rootPanel.SetActive(false);

            // Difficulty wird zur Laufzeit gewählt, daher müssen Gold und Leben sofort neu initialisiert werden.
            CurrencyManager.Instance?.ResetGoldToDifficulty();
            HUDController hud = Object.FindFirstObjectByType<HUDController>();
            hud?.ResetLivesToDifficulty();
        }

        private void SetMusicVolume(float value)
        {
            GameMenuState.MusicVolume = value;
        }

        private void ShowPanel(GameObject panelToShow)
        {
            mainPanel.SetActive(panelToShow == mainPanel);
            difficultyPanel.SetActive(panelToShow == difficultyPanel);
            levelOverviewPanel.SetActive(panelToShow == levelOverviewPanel);
            settingsPanel.SetActive(panelToShow == settingsPanel);
        }

        private void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
                return;

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private void CreateBackground(Transform parent)
        {
            GameObject backdrop = CreatePanel("Backdrop", parent, new Color(0.19f, 0.34f, 0.2f, 1f));
            StretchRect(backdrop.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            CreateDecorStripe(parent, new Vector2(0.5f, 0.85f), new Vector2(1200f, 80f), new Color(0.69f, 0.28f, 0.2f, 0.9f));
            CreateDecorStripe(parent, new Vector2(0.5f, 0.2f), new Vector2(1500f, 120f), new Color(0.48f, 0.34f, 0.2f, 0.95f));
            CreateDecorStripe(parent, new Vector2(0.2f, 0.55f), new Vector2(280f, 480f), new Color(0.55f, 0.69f, 0.29f, 0.6f));
            CreateDecorStripe(parent, new Vector2(0.8f, 0.48f), new Vector2(320f, 420f), new Color(0.55f, 0.69f, 0.29f, 0.55f));
        }

        private void CreateLogo(Transform parent)
        {
            GameObject logoRoot = new GameObject("LogoRoot", typeof(RectTransform), typeof(LayoutElement));
            logoRoot.transform.SetParent(parent, false);

            LayoutElement element = logoRoot.GetComponent<LayoutElement>();
            element.preferredHeight = 190f;

            RectTransform rootRect = logoRoot.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(0f, 190f);

            GameObject plaqueShadow = CreatePanel("PlaqueShadow", logoRoot.transform, new Color(0f, 0f, 0f, 0.22f));
            RectTransform shadowRect = plaqueShadow.GetComponent<RectTransform>();
            shadowRect.anchorMin = new Vector2(0.5f, 0.5f);
            shadowRect.anchorMax = new Vector2(0.5f, 0.5f);
            shadowRect.pivot = new Vector2(0.5f, 0.5f);
            shadowRect.sizeDelta = new Vector2(560f, 150f);
            shadowRect.anchoredPosition = new Vector2(8f, -8f);

            GameObject plaque = CreatePanel("Plaque", logoRoot.transform, new Color(0.45f, 0.27f, 0.12f));
            RectTransform plaqueRect = plaque.GetComponent<RectTransform>();
            plaqueRect.anchorMin = new Vector2(0.5f, 0.5f);
            plaqueRect.anchorMax = new Vector2(0.5f, 0.5f);
            plaqueRect.pivot = new Vector2(0.5f, 0.5f);
            plaqueRect.sizeDelta = new Vector2(560f, 150f);

            Outline plaqueOutline = plaque.AddComponent<Outline>();
            plaqueOutline.effectColor = new Color(0.82f, 0.65f, 0.32f, 0.9f);
            plaqueOutline.effectDistance = new Vector2(5f, -5f);

            // The PNG can be imported either as Sprite (2D/UI) or plain Texture.
            // Support both so the logo always shows up.
            Sprite logoSprite = Resources.Load<Sprite>("wildrealm_td_logo");
            Texture2D logoTexture = Resources.Load<Texture2D>("wildrealm_td_logo");

            if (logoSprite != null)
            {
                GameObject logoImageGO = new GameObject("LogoImage", typeof(RectTransform), typeof(Image));
                // Ensure we parent to a Transform (not GameObject) to avoid CS1503.
                logoImageGO.transform.SetParent(logoRoot.transform, false);

                RectTransform rt = logoImageGO.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -2f);
                rt.sizeDelta = new Vector2(540f, 120f);

                Image img = logoImageGO.GetComponent<Image>();
                img.sprite = logoSprite;
                img.preserveAspect = true;
                img.color = Color.white;
            }
            else if (logoTexture != null)
            {
                GameObject logoImageGO = new GameObject("LogoImage", typeof(RectTransform), typeof(RawImage));
                // Ensure we parent to a Transform (not GameObject) to avoid CS1503.
                logoImageGO.transform.SetParent(logoRoot.transform, false);

                RectTransform rt = logoImageGO.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -2f);
                rt.sizeDelta = new Vector2(540f, 120f);

                RawImage img = logoImageGO.GetComponent<RawImage>();
                img.texture = logoTexture;
                img.color = Color.white;
                img.uvRect = new Rect(0f, 0f, 1f, 1f);
            }
            else
            {
                // Fallback: show title text if the logo asset isn't available yet.
                CreateText("LogoFallbackTitle", logoRoot.transform, "WILDREALM TD", 58, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(1f, 0.88f, 0.44f));
            }
        }

        private void CreateDecorStripe(Transform parent, Vector2 anchor, Vector2 size, Color color)
        {
            GameObject stripe = CreatePanel("Decor", parent, color);
            RectTransform rect = stripe.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
        }

        private GameObject CreateCenteredPanel(string name, Transform parent, Vector2 size)
        {
            GameObject panel = CreatePanel(name, parent, new Color(0.13f, 0.18f, 0.14f, 0.94f));
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;

            Outline outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.35f);
            outline.effectDistance = new Vector2(6f, -6f);

            return panel;
        }

        private GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private Button CreateMenuButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            return CreateMenuButton(parent, label, onClick, new Color(0.44f, 0.56f, 0.3f));
        }

        private Button CreateMenuButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick, Color color)
        {
            GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0f, 72f);

            Image image = buttonObject.GetComponent<Image>();
            image.color = color;

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            button.onClick.AddListener(onClick);

            Text text = CreateText("Label", buttonObject.transform, label, 30, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white);
            StretchRect(text.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            return button;
        }

        private Text CreateText(string name, Transform parent, string value, int fontSize, FontStyle fontStyle, TextAnchor alignment, Color color)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            Text text = textObject.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = alignment;
            text.color = color;

            RectTransform rect = text.rectTransform;
            rect.sizeDelta = new Vector2(0f, fontSize + 24f);
            return text;
        }

        private Slider CreateSlider(Transform parent, float initialValue)
        {
            GameObject sliderRoot = new GameObject("MusicSlider", typeof(RectTransform));
            sliderRoot.transform.SetParent(parent, false);
            RectTransform sliderRect = sliderRoot.GetComponent<RectTransform>();
            sliderRect.sizeDelta = new Vector2(520f, 40f);

            GameObject background = CreatePanel("Background", sliderRoot.transform, new Color(0.22f, 0.24f, 0.27f));
            RectTransform bgRect = background.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0f, 0.35f);
            bgRect.anchorMax = new Vector2(1f, 0.65f);
            bgRect.offsetMin = new Vector2(10f, 0f);
            bgRect.offsetMax = new Vector2(-10f, 0f);

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderRoot.transform, false);
            RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0f, 0.35f);
            fillAreaRect.anchorMax = new Vector2(1f, 0.65f);
            fillAreaRect.offsetMin = new Vector2(10f, 0f);
            fillAreaRect.offsetMax = new Vector2(-10f, 0f);

            GameObject fill = CreatePanel("Fill", fillArea.transform, new Color(0.78f, 0.59f, 0.24f));
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            StretchRect(fillRect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            GameObject handleSlideArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleSlideArea.transform.SetParent(sliderRoot.transform, false);
            RectTransform handleAreaRect = handleSlideArea.GetComponent<RectTransform>();
            StretchRect(handleAreaRect, Vector2.zero, Vector2.one, new Vector2(10f, 0f), new Vector2(-10f, 0f));

            GameObject handle = CreatePanel("Handle", handleSlideArea.transform, new Color(0.96f, 0.93f, 0.82f));
            RectTransform handleRect = handle.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(28f, 46f);

            Slider slider = sliderRoot.AddComponent<Slider>();
            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.normalizedValue = initialValue;

            return slider;
        }

        private void CreateSpacer(Transform parent, float height)
        {
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(parent, false);
            spacer.GetComponent<LayoutElement>().preferredHeight = height;
        }

        private void StretchRect(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
