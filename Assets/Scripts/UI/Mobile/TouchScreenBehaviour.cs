using System;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// This class is managing the data binding between the TouchScreen.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class TouchScreenBehaviour : MonoBehaviour
    {
        static class UIElementNames
        {
            public const string JoystickMove = "JoystickMove";
            public const string JoystickLook = "JoystickLook";
            public const string ButtonMenu = "ButtonMenu";
            public const string ButtonJump = "ButtonJump";
            public const string ButtonShoot = "ButtonShoot";
            public const string ButtonAim = "ButtonAim";
            public const string PlayerContainer = "PlayerContainer";
            public const string ButtonUp = "ButtonUp";
            public const string ButtonDown = "ButtonDown";
            public const string SpectatorContainer = "SpectatorContainer";
        }

        VirtualJoystick m_JoystickLeft;
        VirtualJoystick m_JoystickRight;
        MobileGamepadState m_RuntimeState;

        async void OnEnable()
        {
            var isMobile = await InputSystemManager.IsMobile;
            if (!isMobile)
            {
                GetComponent<UIDocument>().enabled = false;
                return;
            }

            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null || uiDoc.rootVisualElement == null)
            {
                Debug.LogWarning("TouchScreenBehaviour: UIDocument or rootVisualElement missing; disabling component.", this);
                enabled = false;
                return;
            }
            var root = uiDoc.rootVisualElement;

#if UNITY_EDITOR
            // In the Editor, keep the HUD always visible for simpler testing
            root.style.display = DisplayStyle.Flex;
#elif UNITY_ANDROID || UNITY_IOS
            // On mobile platforms, always show controls
            root.style.display = DisplayStyle.Flex;
            Debug.Log("TouchScreenBehaviour: Mobile controls enabled (Android/iOS build)");
#else
            // On other platforms, bind to visibility property (shouldn't normally happen on PC builds)
            root.SetBinding("style.display", new DataBinding
            {
                dataSource = GameSettings.Instance,
                dataSourcePath = new PropertyPath(GameSettings.MobileControlsVisibilityPropertyName),
                bindingMode = BindingMode.ToTarget,
            });
#endif

            root.SetBinding("style.opacity", new DataBinding
            {
                dataSource = GameSettings.Instance,
                dataSourcePath = new PropertyPath(GameSettings.MobileControlsOpacityPropertyName),
                bindingMode = BindingMode.ToTarget,
            });

            m_RuntimeState = MobileGamepadState.GetOrCreate;

            // Bindings.
            root.dataSource = m_RuntimeState;
            var joystickMove = root.Q<VisualElement>(UIElementNames.JoystickMove);
            var joystickLook = root.Q<VisualElement>(UIElementNames.JoystickLook);
            if (joystickMove == null || joystickLook == null)
            {
                Debug.LogWarning("TouchScreenBehaviour: Missing joystick visual elements in UXML. Expected 'JoystickMove' and 'JoystickLook'.", this);
                enabled = false;
                return;
            }
            m_JoystickLeft = new VirtualJoystick(joystickMove, OnJoystickLeftMoved,
                m_RuntimeState.LeftJoystickTopName, m_RuntimeState.LeftJoystickLeftName);
            m_JoystickRight = new VirtualJoystick(joystickLook, OnJoystickRightMoved,
                m_RuntimeState.RightJoystickTopName, m_RuntimeState.RightJoystickLeftName);

            var buttonMenu = root.Q<PressedButton>(UIElementNames.ButtonMenu);
            if (buttonMenu != null) buttonMenu.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(MobileGamepadState.ButtonMenu)),
                bindingMode = BindingMode.ToSource,
            });

            var buttonJump = root.Q<PressedButton>(UIElementNames.ButtonJump);
            if (buttonJump != null) buttonJump.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(MobileGamepadState.ButtonJump)),
                bindingMode = BindingMode.ToSource,
            });

            var buttonShoot = root.Q<PressedButton>(UIElementNames.ButtonShoot);
            if (buttonShoot != null) buttonShoot.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(MobileGamepadState.ButtonShoot)),
                bindingMode = BindingMode.TwoWay,
            });

            var buttonAim = root.Q<Toggle>(UIElementNames.ButtonAim);
            if (buttonAim != null) buttonAim.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(MobileGamepadState.ButtonAim)),
                bindingMode = BindingMode.TwoWay,
            });

            var playerActions = root.Q<VisualElement>(UIElementNames.PlayerContainer);
            if (playerActions != null) playerActions.SetBinding("style.display", new DataBinding
            {
                dataSource = GameSettings.Instance,
                dataSourcePath = new PropertyPath(GameSettings.PlayerOnlyStylePropertyName),
                bindingMode = BindingMode.ToTarget,
            });

            var buttonUp = root.Q<PressedButton>(UIElementNames.ButtonUp);
            if (buttonUp != null) buttonUp.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(MobileGamepadState.ButtonUp)),
                bindingMode = BindingMode.ToSource,
            });

            var buttonDown = root.Q<PressedButton>(UIElementNames.ButtonDown);
            if (buttonDown != null) buttonDown.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(MobileGamepadState.ButtonDown)),
                bindingMode = BindingMode.ToSource,
            });

            var spectatorActions = root.Q<VisualElement>(UIElementNames.SpectatorContainer);
            if (spectatorActions != null) spectatorActions.SetBinding("style.display", new DataBinding
            {
                dataSource = GameSettings.Instance,
                dataSourcePath = new PropertyPath(GameSettings.SpectatorOnlyStylePropertyName),
                bindingMode = BindingMode.ToTarget,
            });
        }

        void OnJoystickLeftMoved(Vector2 position) => m_RuntimeState.LeftJoystick = position;
        void OnJoystickRightMoved(Vector2 position) => m_RuntimeState.RightJoystick = position;

        void OnDisable()
        {
            m_JoystickLeft?.Dispose();
            m_JoystickLeft = null;
            m_JoystickRight?.Dispose();
            m_JoystickRight = null;
        }

        /// <summary>
        /// This class handles a pointer capture and movement for a Joystick
        /// in the <see cref="TouchScreenBehaviour"/> UI panel.
        /// </summary>
        /// <remarks>
        /// The <see cref="IDisposable"/> interface is used to unregister the UI events callbacks
        /// and should be called in the UI <see cref="TouchScreenBehaviour"/> method.
        /// </remarks>
        /// <remarks>
        /// The Bindings on the visual elements are only reading from <see cref="MobileGamepadState"/>
        /// because in this particular case, the Pointer events handlers are writing the position to the data and the visual gets updated from it.
        /// </remarks>
        class VirtualJoystick : IDisposable
        {
            readonly VisualElement m_Root;
            readonly Action<Vector2> m_OnJoystickMoved;

            public VirtualJoystick(VisualElement root, Action<Vector2> onJoystickMoved, string topProperty, string leftProperty)
            {
                m_Root = root;
                m_OnJoystickMoved = onJoystickMoved;

                root.RegisterCallback<PointerDownEvent>(HandlePress);
                root.RegisterCallback<PointerMoveEvent>(HandleDrag);
                root.RegisterCallback<PointerUpEvent>(HandleRelease);

                var stick = root.Q<VisualElement>("Stick");
                stick.SetBinding("style.top", new DataBinding
                {
                    dataSourcePath = new PropertyPath(topProperty),
                    bindingMode = BindingMode.ToTarget,
                });
                stick.SetBinding("style.left", new DataBinding
                {
                    dataSourcePath = new PropertyPath(leftProperty),
                    bindingMode = BindingMode.ToTarget,
                });
            }

            public void Dispose()
            {
                m_Root.UnregisterCallback<PointerDownEvent>(HandlePress);
                m_Root.UnregisterCallback<PointerMoveEvent>(HandleDrag);
                m_Root.UnregisterCallback<PointerUpEvent>(HandleRelease);
            }

            void HandlePress(PointerDownEvent evt) => m_Root.CapturePointer(evt.pointerId);

            void HandleRelease(PointerUpEvent evt)
            {
                if (!m_Root.HasPointerCapture(evt.pointerId))
                    return;

                m_Root.ReleasePointer(evt.pointerId);
                m_OnJoystickMoved(Vector2.zero);
            }

            void HandleDrag(PointerMoveEvent evt)
            {
                if (!m_Root.HasPointerCapture(evt.pointerId))
                    return;

                var center = m_Root.contentRect.center;
                var width = m_Root.contentRect.width;
                var centerToPosition = ((Vector2)evt.localPosition - center) / width;

                if (centerToPosition.sqrMagnitude > 1)
                {
                    centerToPosition = centerToPosition.normalized;
                }

                m_OnJoystickMoved(centerToPosition);
            }
        }
    }
}
