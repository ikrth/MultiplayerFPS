using UnityEngine;
using System.Collections;
using LootLocker.Requests;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    public class PlayerManager : MonoBehaviour
    {
        public static bool IsLoggedIn = false;

        void Start()
        {
            StartCoroutine(LoginRoutine());
        }

        IEnumerator LoginRoutine()
        {
            bool done = false;

            LootLockerSDKManager.StartGuestSession((response) =>
            {
                if (response.success)
                {
                    Debug.Log("Successfully logged in");
                    PlayerPrefs.SetString("PlayerID", response.player_id.ToString());
                    IsLoggedIn = true;
                }
                else
                {
                    Debug.Log("Failed to log in");
                }
                done = true;
            });

            yield return new WaitWhile(() => done == false);
        }
    }
}
