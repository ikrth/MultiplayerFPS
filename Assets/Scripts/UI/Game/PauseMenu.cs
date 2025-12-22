using Unity.Properties;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// PauseMenu functionality.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class PauseMenu : MonoBehaviour
    {
        static class UIElementNames
        {
            public const string LookSensitivitySlider = "LookSensitivitySlider";
            public const string ResumeButton = "ResumeButton";
            public const string MainMenuButton = "MainMenuButton";
            public const string QuitButton = "QuitButton";
            public const string InvertYAxis = "InvertYAxis";
        }

        Button m_ResumeButton;
        Button m_MainMenuButton;
        Button m_QuitButton;
        Button m_LeaderboardButton;
        VisualElement m_LeaderboardOverlay;
        ScrollView m_LeaderboardList;

        void OnEnable()
        {
            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null || uiDoc.rootVisualElement == null)
            {
                Debug.LogWarning("PauseMenu: UIDocument or rootVisualElement is missing; disabling component.", this);
                enabled = false;
                return;
            }
            var root = uiDoc.rootVisualElement;
            GameInput.Actions.Gameplay.TogglePauseMenu.performed += TogglePauseMenuVisibility;

            if (root != null)
            {
                root.SetBinding("style.display", new DataBinding
                {
                    dataSource = GameSettings.Instance,
                    dataSourcePath = new PropertyPath(GameSettings.PauseMenuStylePropertyName),
                    bindingMode = BindingMode.ToTarget,
                });
                var sensitivitySlider = root.Q<Slider>(UIElementNames.LookSensitivitySlider);
                if (sensitivitySlider != null)
                {
                    sensitivitySlider.SetBinding("value", new DataBinding
                    {
                        dataSource = GameSettings.Instance,
                        dataSourcePath = new PropertyPath(nameof(GameSettings.LookSensitivity)),
                        bindingMode = BindingMode.TwoWay,
                    });
                }
                var invertYAxis = root.Q<Toggle>(UIElementNames.InvertYAxis);
                if (invertYAxis != null)
                {
                    invertYAxis.SetBinding("value", new DataBinding
                    {
                        dataSource = GameSettings.Instance,
                        dataSourcePath = new PropertyPath(nameof(GameSettings.InvertYAxis)),
                        bindingMode = BindingMode.TwoWay,
                    });
                }
            }

            m_ResumeButton = root.Q<Button>(UIElementNames.ResumeButton);
            if (m_ResumeButton != null)
                m_ResumeButton.clicked += OnResumePressed;

            m_MainMenuButton = root.Q<Button>(UIElementNames.MainMenuButton);
            if (m_MainMenuButton != null)
            {
                m_MainMenuButton.clicked += OnMainMenuPressed;
                m_MainMenuButton.SetEnabled(GameManager.CanUseMainMenu);
            }

            m_QuitButton = root.Q<Button>(UIElementNames.QuitButton);
            if (m_QuitButton != null)
                m_QuitButton.clicked += OnQuitPressed;

            // Inject a Leaderboard button if not present
            EnsureLeaderboardUI(root);
            RefreshLeaderboard();
        }

        void OnDisable()
        {
            if (GameInput.Actions != null)
            {
                GameInput.Actions.Gameplay.TogglePauseMenu.performed -= TogglePauseMenuVisibility;
            }

            if (m_ResumeButton != null) m_ResumeButton.clicked -= OnResumePressed;
            if (m_MainMenuButton != null) m_MainMenuButton.clicked -= OnMainMenuPressed;
            if (m_QuitButton != null) m_QuitButton.clicked -= OnQuitPressed;

            LeaderboardService.Changed -= RefreshLeaderboard;
        }

        void TogglePauseMenuVisibility(InputAction.CallbackContext obj)
        {
            // UIToolkit does not have any focus by default which prevent keyboards to navigate the UI until a mouse click happens.
            // Forcing the focus here ensure that no mouse click is required before other devices inputs to interact with the main menu.
            if (EventSystem.current != null)
            {
                var raycaster = transform.parent != null ? transform.parent.GetComponentInChildren<PanelRaycaster>() : null;
                if (raycaster != null)
                    EventSystem.current.SetSelectedGameObject(raycaster.gameObject);
            }
            GameSettings.Instance.IsPauseMenuOpen = true;
        }

        static void OnResumePressed() => GameSettings.Instance.IsPauseMenuOpen = false;

        static void OnMainMenuPressed() => GameManager.Instance.ReturnToMainMenuAsync();

        static void OnQuitPressed() => GameManager.Instance.QuitAsync();

        void EnsureLeaderboardUI(VisualElement root)
        {
            if (m_LeaderboardButton == null)
            {
                m_LeaderboardButton = new Button(ToggleLeaderboard) { text = "Leaderboard" };
                // Slightly larger for easier tapping/clicking
                m_LeaderboardButton.style.width = 180;
                m_LeaderboardButton.style.height = 52;
                m_LeaderboardButton.style.fontSize = 20;
                m_LeaderboardButton.style.marginTop = 4;
                m_LeaderboardButton.style.marginBottom = 4;
                // Try to place alongside existing menu buttons
                var buttonParent = m_QuitButton?.parent ?? m_MainMenuButton?.parent ?? m_ResumeButton?.parent ?? root;
                var quitIndex = buttonParent.IndexOf(m_QuitButton);
                if (quitIndex >= 0)
                {
                    buttonParent.Insert(quitIndex, m_LeaderboardButton);
                }
                else
                {
                    buttonParent.Add(m_LeaderboardButton);
                }
            }

            if (m_LeaderboardOverlay == null)
            {
                m_LeaderboardOverlay = new VisualElement
                {
                    name = "LeaderboardOverlay"
                };
                m_LeaderboardOverlay.style.position = Position.Absolute;
                m_LeaderboardOverlay.style.left = 0;
                m_LeaderboardOverlay.style.top = 0;
                m_LeaderboardOverlay.style.right = 0;
                m_LeaderboardOverlay.style.bottom = 0;
                m_LeaderboardOverlay.style.backgroundColor = new Color(0, 0, 0, 0.55f);
                m_LeaderboardOverlay.style.display = DisplayStyle.None;

                var panel = new VisualElement();
                panel.style.position = Position.Absolute;
                panel.style.left = 0;
                panel.style.right = 0;
                panel.style.top = 0;
                panel.style.bottom = 0;
                panel.style.marginLeft = 80;
                panel.style.marginRight = 80;
                panel.style.marginTop = 80;
                panel.style.marginBottom = 80;
                panel.style.paddingLeft = 16;
                panel.style.paddingRight = 16;
                panel.style.paddingTop = 12;
                panel.style.paddingBottom = 12;
                panel.style.backgroundColor = new Color(0.08f, 0.08f, 0.08f, 0.92f);
                panel.style.flexDirection = FlexDirection.Column;
                // Use margins on children instead of gap (not available in older UI Toolkit versions)

                var header = new Label("Leaderboard");
                header.style.unityFontStyleAndWeight = FontStyle.Bold;
                header.style.fontSize = 18;
                header.style.marginBottom = 4;

                var closeBtn = new Button(ToggleLeaderboard) { text = "Close" };
                closeBtn.style.alignSelf = Align.FlexEnd;
                closeBtn.style.marginBottom = 4;

                m_LeaderboardList = new ScrollView();
                m_LeaderboardList.style.flexGrow = 1;
                m_LeaderboardList.style.marginTop = 4;

                panel.Add(header);
                panel.Add(closeBtn);
                panel.Add(m_LeaderboardList);

                m_LeaderboardOverlay.Add(panel);
                root.Add(m_LeaderboardOverlay);

                LeaderboardService.Changed += RefreshLeaderboard;
            }
        }

        void ToggleLeaderboard()
        {
            if (m_LeaderboardOverlay == null)
                return;
            var newDisplay = m_LeaderboardOverlay.style.display == DisplayStyle.Flex ? DisplayStyle.None : DisplayStyle.Flex;
            m_LeaderboardOverlay.style.display = newDisplay;
            if (newDisplay == DisplayStyle.Flex)
                RefreshLeaderboard();
        }

        void RefreshLeaderboard()
        {
            if (m_LeaderboardList == null)
                return;

            m_LeaderboardList.Clear();

            // Build leaderboard from ghost-synced FirstPersonPlayer components
            var world = Unity.Entities.World.DefaultGameObjectInjectionWorld;
            if (world == null)
            {
                m_LeaderboardList.Add(new Label("No world available."));
                return;
            }
            var em = world.EntityManager;
            using var query = em.CreateEntityQuery(typeof(Unity.Template.CompetitiveActionMultiplayer.FirstPersonPlayer));
            var players = query.ToComponentDataArray<Unity.Template.CompetitiveActionMultiplayer.FirstPersonPlayer>(Unity.Collections.Allocator.Temp);

            var sorted = new System.Collections.Generic.List<(string name, int score)>();
            for (int i = 0; i < players.Length; i++)
            {
                var p = players[i];
                sorted.Add((p.Name.ToString(), p.KillCount));
            }
            sorted.Sort((a, b) => b.score.CompareTo(a.score));

            int rank = 1;
            foreach (var entry in sorted)
            {
                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.justifyContent = Justify.SpaceBetween;
                row.style.marginBottom = 4;
                row.Add(new Label($"#{rank} {entry.name}"));
                row.Add(new Label(entry.score.ToString()));
                m_LeaderboardList.Add(row);
                rank++;
            }
            if (sorted.Count == 0)
            {
                m_LeaderboardList.Add(new Label("No players yet."));
            }
        }
    }
}
