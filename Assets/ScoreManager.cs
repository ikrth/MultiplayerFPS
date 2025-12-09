using UnityEngine;
using System.Collections;          // Needed for IEnumerator
using System.Collections.Generic;
using LootLocker.Requests;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Leaderboard Settings")]
    public string leaderboardKey = "globalhighscore";
    public string memberID = "";

    public int currentScore = 0;
    public List<int> currentScoreEntries = new List<int>();

    public float submitInterval = 3f; // auto submit every 3 seconds

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject); // destroy duplicate
            return;
        }
    }

    void Start()
    {
        StartCoroutine(WaitForLoginAndEnableAutoSubmit());
    }

    IEnumerator WaitForLoginAndEnableAutoSubmit()
    {
        yield return new WaitUntil(() => Unity.Template.CompetitiveActionMultiplayer.PlayerManager.IsLoggedIn);

        memberID = PlayerPrefs.GetString("PlayerID", "0");
        Debug.Log($"Player logged in with ID: {memberID}");

        StartCoroutine(AutoSubmitLoop());
    }

    IEnumerator AutoSubmitLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(submitInterval);

            if (currentScore > 0 && memberID != "0")
            {
                AutoSubmit();
            }
        }
    }

    public void AddScore(int points = 1)
    {
        currentScore += points;
        currentScoreEntries.Add(currentScore);

        if (currentScoreEntries.Count > 50)
            currentScoreEntries.RemoveAt(0);

        Debug.Log("Score updated: " + currentScore);
    }

    public void AutoSubmit()
    {
        if (memberID == "0") return;

        LootLockerSDKManager.SubmitScore(
            leaderboardKey,
            currentScore,
            memberID,
            (response) =>
            {
                if (response.success)
                    Debug.Log("Auto score submit!");
                else
                    Debug.LogWarning("Auto submit failed: " + response.errorData);
            }
        );
    }

    public void SubmitScore()
    {
        AutoSubmit();
    }
}
