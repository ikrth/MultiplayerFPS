

using UnityEngine;
using TMPro;
using LootLocker.Requests;
using System.Collections;
using System.Collections.Generic;
using Unity.Template.CompetitiveActionMultiplayer; // needed for PlayerManager

public class LeaderboardDisplay : MonoBehaviour
{
    public TMP_Text scoreEntryPrefab;
    public Transform contentParent;
    public int maxEntries = 10;

    private List<TMP_Text> spawnedEntries = new List<TMP_Text>();

    void OnEnable()
    {
        StartCoroutine(WaitAndFetch());
    }

    IEnumerator WaitAndFetch()
    {
        // Wait until player is logged in
        yield return new WaitUntil(() => PlayerManager.IsLoggedIn);
        FetchLeaderboard();
    }

    public void FetchLeaderboard()
    {
        string leaderboardKey = ScoreManager.Instance.leaderboardKey; // use string key

        LootLockerSDKManager.GetScoreList(leaderboardKey, maxEntries, 0, (response) =>
        {
            if (!response.success)
            {
                Debug.LogWarning("Failed to fetch leaderboard: " + response.errorData);
                return;
            }

            foreach (var e in spawnedEntries)
                Destroy(e.gameObject);
            spawnedEntries.Clear();

            for (int i = 0; i < response.items.Length; i++)
            {
                var item = response.items[i];

                TMP_Text entry = Instantiate(scoreEntryPrefab, contentParent);
                entry.gameObject.SetActive(true);

                entry.text = $"{i + 1}. {item.member_id} — {item.score}";

                spawnedEntries.Add(entry);
            }
        });
    }
}
