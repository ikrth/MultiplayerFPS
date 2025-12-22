using System;
using System.Collections.Generic;
using System.Linq;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    /// <summary>
    /// Simple in-memory leaderboard. Call RegisterPlayer for all known players and AddKill when a player gets a kill.
    /// </summary>
    public static class LeaderboardService
    {
        public readonly struct Entry
        {
            public readonly string Name;
            public readonly int Score;
            public Entry(string name, int score)
            {
                Name = name;
                Score = score;
            }
        }

        static readonly Dictionary<string, int> s_Scores = new(StringComparer.OrdinalIgnoreCase);
        public static event Action Changed;

        public static void RegisterPlayer(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return;
            if (!s_Scores.ContainsKey(playerName))
            {
                s_Scores[playerName] = 0;
                Changed?.Invoke();
            }
        }

        public static void AddKill(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return;

            if (!s_Scores.ContainsKey(playerName))
                s_Scores[playerName] = 0;

            s_Scores[playerName]++;
            Changed?.Invoke();
        }

        public static IReadOnlyList<Entry> GetSortedEntries()
        {
            return s_Scores
                .OrderByDescending(e => e.Value)
                .ThenBy(e => e.Key, StringComparer.OrdinalIgnoreCase)
                .Select(e => new Entry(e.Key, e.Value))
                .ToList();
        }

        /// <summary>
        /// Utility for clearing the leaderboard (for debugging/resets).
        /// </summary>
        public static void Reset()
        {
            s_Scores.Clear();
            Changed?.Invoke();
        }
    }
}