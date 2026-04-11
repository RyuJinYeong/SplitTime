using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class StageRecord
{
    public string stageId;
    public string displayName;

    public bool cleared;
    public bool earnedTimeStar;
    public bool earnedSplitStar;

    public int bestStars;
    public float bestTime = -1f;
    public int bestSplits = -1;
}

[Serializable]
public class GameProgressData
{
    public List<StageRecord> stages = new();
    public int totalStageCount;
}

[Serializable]
public class OverallRecordSummary
{
    public int clearedStageCount;
    public int totalStageCount;
    public int totalStars;
    public int maxStars;
    public float totalBestTime;
    public int totalBestSplits;
}

public static class SaveDataManager
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "progress.json");

    public static GameProgressData Load()
    {
        if (!File.Exists(SavePath))
            return new GameProgressData();

        string json = File.ReadAllText(SavePath);
        if (string.IsNullOrEmpty(json))
            return new GameProgressData();

        return JsonUtility.FromJson<GameProgressData>(json) ?? new GameProgressData();
    }

    public static void Save(GameProgressData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    public static void UpdateTotalStageCount(int totalStageCount)
    {
        var data = Load();

        if (data.totalStageCount != totalStageCount)
        {
            data.totalStageCount = totalStageCount;
            Save(data);
        }
    }

    public static StageRecord GetOrCreateStage(string stageId, string displayName = "")
    {
        var data = Load();
        var record = data.stages.Find(s => s.stageId == stageId);

        if (record == null)
        {
            record = new StageRecord
            {
                stageId = stageId,
                displayName = string.IsNullOrEmpty(displayName) ? stageId : displayName
            };
            data.stages.Add(record);
            Save(data);
        }

        return record;
    }

    public static StageRecord UpdateStageResult(
        string stageId,
        string displayName,
        float clearTime,
        int splits,
        bool cleared,
        bool gotTimeStar,
        bool gotSplitStar)
    {
        var data = Load();
        var record = data.stages.Find(s => s.stageId == stageId);

        if (record == null)
        {
            record = new StageRecord
            {
                stageId = stageId,
                displayName = string.IsNullOrEmpty(displayName) ? stageId : displayName
            };
            data.stages.Add(record);
        }

        record.cleared |= cleared;
        record.earnedTimeStar |= gotTimeStar;
        record.earnedSplitStar |= gotSplitStar;

        if (record.bestTime < 0f || clearTime < record.bestTime)
            record.bestTime = clearTime;

        if (record.bestSplits < 0 || splits < record.bestSplits)
            record.bestSplits = splits;

        record.bestStars =
            (record.cleared ? 1 : 0) +
            (record.earnedTimeStar ? 1 : 0) +
            (record.earnedSplitStar ? 1 : 0);

        Save(data);
        return record;
    }

    public static bool IsStageUnlocked(string stageId, string previousStageId)
    {
        if (string.IsNullOrEmpty(previousStageId))
            return true;

        var data = Load();
        var prev = data.stages.Find(s => s.stageId == previousStageId);
        return prev != null && prev.bestStars >= 1;
    }

    public static int GetStageStars(string stageId)
    {
        var data = Load();
        var record = data.stages.Find(s => s.stageId == stageId);
        return record != null ? record.bestStars : 0;
    }

    public static OverallRecordSummary GetOverallSummary()
    {
        var data = Load();
        var summary = new OverallRecordSummary();

        foreach (var record in data.stages)
        {
            if (!record.cleared)
                continue;

            summary.clearedStageCount++;
            summary.totalStars += record.bestStars;

            if (record.bestTime >= 0f)
                summary.totalBestTime += record.bestTime;

            if (record.bestSplits >= 0)
                summary.totalBestSplits += record.bestSplits;
        }

        summary.totalStageCount = data.totalStageCount;
        summary.maxStars = data.totalStageCount * 3;

        return summary;
    }
}