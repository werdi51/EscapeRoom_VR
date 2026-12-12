using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string player_name = "Игрок";
    public float finish_time;
    public string date = "";

    public LeaderboardEntry()
    {
    }

    public LeaderboardEntry(string playerName, float time, DateTime when)
    {
        player_name = string.IsNullOrWhiteSpace(playerName) ? "Игрок" : playerName.Trim();
        finish_time = Mathf.Max(0f, time);
        date = when.ToString("yyyy-MM-ddTHH:mm:ss");
    }

    public DateTime ParsedDate
    {
        get
        {
            DateTime parsed;
            if (DateTime.TryParse(date, out parsed))
                return parsed;
            return DateTime.MinValue;
        }
    }

    public string TimeText
    {
        get
        {
            int total = Mathf.FloorToInt(Mathf.Max(0f, finish_time));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
    }

    public string DateText
    {
        get
        {
            DateTime d = ParsedDate;
            return d == DateTime.MinValue ? "—" : d.ToString("dd.MM.yyyy");
        }
    }
}

[Serializable]
public class LeaderboardFile
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

public static class LeaderboardStore
{
    public const int MaxEntries = 10;

    public static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "leaderboard.json"); }
    }

    public static List<LeaderboardEntry> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new List<LeaderboardEntry>();

            string json = File.ReadAllText(FilePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<LeaderboardEntry>();

            LeaderboardFile file = JsonUtility.FromJson<LeaderboardFile>(json);
            List<LeaderboardEntry> entries = file != null && file.entries != null
                ? file.entries
                : new List<LeaderboardEntry>();

            foreach (LeaderboardEntry entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.player_name))
                    entry.player_name = "Игрок";
            }

            Sort(entries);
            return entries;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Не удалось прочитать таблицу лидеров: " + e.Message);
            return new List<LeaderboardEntry>();
        }
    }

    public static void Save(List<LeaderboardEntry> entries)
    {
        try
        {
            LeaderboardFile file = new LeaderboardFile();
            file.entries = entries ?? new List<LeaderboardEntry>();
            string json = JsonUtility.ToJson(file, true);
            File.WriteAllText(FilePath, json);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Не удалось сохранить таблицу лидеров: " + e.Message);
        }
    }

    public static void Add(string playerName, float finishTime)
    {
        List<LeaderboardEntry> entries = Load();
        entries.Add(new LeaderboardEntry(playerName, finishTime, DateTime.Now));
        Sort(entries);

        if (entries.Count > MaxEntries)
            entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);

        Save(entries);
    }

    public static void RemoveAt(int index)
    {
        List<LeaderboardEntry> entries = Load();
        if (index < 0 || index >= entries.Count)
            return;

        entries.RemoveAt(index);
        Save(entries);
    }

    public static void Clear()
    {
        Save(new List<LeaderboardEntry>());
    }

    private static void Sort(List<LeaderboardEntry> entries)
    {
        entries.Sort(delegate (LeaderboardEntry a, LeaderboardEntry b)
        {
            int byTime = a.finish_time.CompareTo(b.finish_time);
            if (byTime != 0)
                return byTime;

            return a.ParsedDate.CompareTo(b.ParsedDate);
        });
    }
}
