using UnityEngine;
using UnityEngine.Splines;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// This class is used from the MainMenu scene to rotate the camera around the level before a game is started.
    /// </summary>
    public class CameraTrain : MonoBehaviour
    {
        public SplineContainer Spline;
        public Transform LookAt;

        void LateUpdate()
        {
            if (GameSettings.Instance.GameState == GlobalGameState.MainMenu)
            {
                if (MainGameObjectCamera.Instance != null)
                {
                    if (!MainGameObjectCamera.Instance.TryGetComponent(out SplineAnimate spline))
                    {
                        spline = MainGameObjectCamera.Instance.gameObject.AddComponent<SplineAnimate>();
                        spline.AnimationMethod = SplineAnimate.Method.Speed;
                        spline.MaxSpeed = 0.05f;
                        var container = GetComponent<SplineContainer>();
                        if (container == null)
                        {
                            // Nothing to animate along; bail out safely.
                            return;
                        }
                        spline.Container = container;
                        spline.Restart(true);
                    }
                    if (LookAt != null)
                        MainGameObjectCamera.Instance.transform.LookAt(LookAt);
                }
            }
            else
            {
                if (MainGameObjectCamera.Instance != null &&
                    MainGameObjectCamera.Instance.TryGetComponent(out SplineAnimate spline))
                {
                    Destroy(spline);
                }
            }
        }
    }
}
