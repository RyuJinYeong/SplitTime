using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance { get; private set; }

    [Header("Clear")]
    public float clearFreezeTime = 0f; // 이제 안 쓰거나 0으로

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnGoalReached(GameObject player)
    {
        StartCoroutine(ClearRoutine(player));
    }

    IEnumerator ClearRoutine(GameObject player)
    {
        var move = player.GetComponent<PlayerMovement>();
        if (move) move.SetControlEnabled(false);

        var rb = player.GetComponent<Rigidbody2D>();
        var col = player.GetComponent<Collider2D>();

        if (rb)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }

        if (col) col.enabled = false;

        var rm = RunManager.Instance;
        var stageSettings = FindFirstObjectByType<StageClearSettings>();

        string stageId = (stageSettings && !string.IsNullOrEmpty(stageSettings.stageId))
            ? stageSettings.stageId
            : SceneManager.GetActiveScene().name;

        string displayName = (stageSettings && !string.IsNullOrEmpty(stageSettings.displayName))
            ? stageSettings.displayName
            : stageId;

        float clearTime = rm ? rm.GetCurrentRunnerElapsed() : 0f;
        int splitCount = rm ? rm.GetCurrentSplitCount() : 0;

        bool gotClearStar = true;
        bool gotTimeStar = stageSettings && clearTime <= stageSettings.timeStarSeconds;
        bool gotSplitStar = stageSettings && splitCount <= stageSettings.splitStarMax;

        int stars = 0;
        if (gotClearStar) stars++;
        if (gotTimeStar) stars++;
        if (gotSplitStar) stars++;

        SaveDataManager.UpdateStageResult(
            stageId,
            displayName,
            clearTime,
            splitCount,
            gotClearStar,
            gotTimeStar,
            gotSplitStar
        );

        var data = new ResultData
        {
            title = $"{displayName} Clear!",
            stageName = displayName,
            splits = splitCount,
            currentRunTime = clearTime,
            starCount = stars
        };

        UIManager.Instance.ShowResults(data);

        yield return null;
    }
}