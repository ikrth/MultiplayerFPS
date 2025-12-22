using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// This class handles the cursor visibility during the game and mobile specific ActionInputs.
    /// </summary>
    public class InputSystemManager : MonoBehaviour
    {
        /// <summary>
        /// IsMobile returns True if Mobile Inputs should be enabled, false otherwise.
        /// </summary>
        /// <remarks>
        /// This field is a Task&lt;bool&gt; instead of a simple bool to avoid issues with script initialization order in Unity.
        /// </remarks>
        /// <example>
        /// The following example shows how to use this value from any other Monobehaviour.
        /// <code>
        /// <![CDATA[
        /// public class Example : MonoBehaviour
        /// {
        ///     async void OnEnable()
        ///     {
        ///         var isMobile = await InputSystemBehaviour.IsMobile;
        ///         if (isMobile)
        ///         {
        ///             // Do something for mobile handling...
        ///         }
        ///     }
        /// }
        /// ]]>
        /// </code>
        /// </example>
        /// <seealso cref="Touchscreen"/>
        /// <seealso cref="MobileGamepadBehaviour"/>
        public static Task<bool> IsMobile => s_IsMobile.Task;
        public static bool IsMobileDevice { get; private set; }
        static TaskCompletionSource<bool> s_IsMobile;

        [Header("Mobile HUD Auto-Inject")]
        [Tooltip("Optional override for the mobile HUD UXML; if left empty the loader will try Resources/UI/Mobile/MobileHUD.")]
        [SerializeField]
        VisualTreeAsset m_MobileHud;

        [Tooltip("Optional panel settings for the mobile HUD; if empty, a runtime instance is created.")]
        [SerializeField]
        PanelSettings m_MobileHudPanelSettings;

        [SerializeField]
        Volume m_PostProcessingVolume;

        [Header("Debug"), Tooltip("This option is only used in Playmode in the Editor")]
        public bool ForceMobileInput;

        FPSInputActions.UIActions m_UIInputs;
        FPSInputActions.GameplayActions m_GameplayInputs;

        VolumeComponent m_DepthOfField;

        /// <summary>
        /// This method makes sure that <see cref="s_IsMobile"/> is initialized when the game is started.
        /// </summary>
        /// <remarks>
        /// The setup is done in this method rather than in static constructors to ensure that multiple
        /// editor Playmode sessions will be initialized properly if assembly reloading is not performed between sessions.
        /// </remarks>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void InitializeStatic() => s_IsMobile = new TaskCompletionSource<bool>();

        void Awake()
        {
#if UNITY_EDITOR
            if (ForceMobileInput)
#endif
#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
            {
                // On mobile, the GameInput Actions are filtered to only allow the Mobile Scheme the MobileGamepadController class is using.
                GameInput.Actions.Disable();
                GameInput.Actions.bindingMask = InputBinding.MaskByGroup(GameInput.Actions.MobileScheme.bindingGroup);
                GameInput.Actions.Enable();
                s_IsMobile.SetResult(true);
                IsMobileDevice = true;
                GameSettings.Instance.IsCurrentPlayerMobile = true;

                EnsureMobileHud();

#if UNITY_EDITOR
                    UnityEngine.Cursor.visible = true;
                    UnityEngine.Cursor.lockState = CursorLockMode.None;
#endif
            }
#endif
#if UNITY_EDITOR
            else
#endif
#if UNITY_EDITOR || (!UNITY_ANDROID && !UNITY_IOS)
            {
                s_IsMobile.SetResult(false);
                IsMobileDevice = false;
                GameSettings.Instance.IsCurrentPlayerMobile = false;
            }
#endif
        }

        void EnsureMobileHud()
        {
            if (FindFirstObjectByType<TouchScreenBehaviour>() != null)
                return;

            var hudAsset = m_MobileHud != null
                ? m_MobileHud
                : Resources.Load<VisualTreeAsset>("UI/Mobile/MobileHUD");

            if (hudAsset == null)
            {
                Debug.LogWarning("Mobile HUD asset not found. Ensure it exists at Resources/UI/Mobile/MobileHUD or assign it in InputSystemManager.");
                return;
            }

            var hudGo = new GameObject("MobileHUD (auto)");
            DontDestroyOnLoad(hudGo);

            var doc = hudGo.AddComponent<UIDocument>();
            doc.panelSettings = GetOrCreatePanelSettings();
            doc.visualTreeAsset = hudAsset;
            doc.sortingOrder = 1000;

            hudGo.AddComponent<TouchScreenBehaviour>();

            // Ensure a virtual gamepad device is present and wired to MobileGamepadState
            if (FindFirstObjectByType<MobileGamepadBehaviour>() == null)
            {
                var inputGo = new GameObject("MobileInput (auto)");
                DontDestroyOnLoad(inputGo);
                inputGo.AddComponent<MobileGamepadBehaviour>();
            }
        }

        PanelSettings GetOrCreatePanelSettings()
        {
            if (m_MobileHudPanelSettings != null)
                return m_MobileHudPanelSettings;

            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.name = "MobileHUD PanelSettings (runtime)";
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.match = 0.5f;
            panel.sortingOrder = 1000;
            return panel;
        }

        void Start()
        {
            m_UIInputs = GameInput.Actions.UI;
            m_GameplayInputs = GameInput.Actions.Gameplay;

            m_UIInputs.Disable();
            m_GameplayInputs.Disable();

            if (m_PostProcessingVolume != null && m_PostProcessingVolume.profile != null &&
                !m_PostProcessingVolume.profile.TryGet(typeof(DepthOfField), out m_DepthOfField))
                Debug.Log("Could not find Depth Of Field Post Processing Component, needed for UI Blur");
        }

        void LateUpdate()
        {
            var gameIsInUI = GameSettings.Instance.GameState != GlobalGameState.InGame ||
                             GameSettings.Instance.IsPauseMenuOpen ||
                             ConnectionSettings.Instance.GameConnectionState == GameConnectionState.Connecting;
            if (gameIsInUI && !m_UIInputs.enabled)
            {
                //Set virtual device state and style.
                MobileGamepadState.GetOrCreate.ButtonShoot = false;

                m_GameplayInputs.Disable();
                m_UIInputs.Enable();
            }
            if (!gameIsInUI && !m_GameplayInputs.enabled)
            {
                m_UIInputs.Disable();
                m_GameplayInputs.Enable();
            }

            if (!IsMobile.Result)
            {
                UnityEngine.Cursor.visible = gameIsInUI;
                UnityEngine.Cursor.lockState = UnityEngine.Cursor.visible
                    ? CursorLockMode.None
                    : CursorLockMode.Locked;
            }
            else
            {
                if (GameSettings.Instance.GameState != GlobalGameState.InGame)
                    MobileGamepadState.GetOrCreate.ButtonAim = false;
            }

            if (m_DepthOfField != null)
                m_DepthOfField.active = gameIsInUI;
        }
    }
}
