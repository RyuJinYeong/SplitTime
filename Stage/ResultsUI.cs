using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsUI : MonoBehaviour
{
    public TextMeshProUGUI currentUsed;
    public TextMeshProUGUI currentSplits;
    public TextMeshProUGUI bestUsed;
    public TextMeshProUGUI bestSplits;

    void Start()
    {
        var rm = RunManager.Instance;
        float used = rm.stageTotalTime - Mathf.Max(0, rm.remainingTime);
        int splits = rm.recordings.Count + 1;
        currentUsed.text = $"Time: {used:0.00}s";
        currentSplits.text = $"Splits: {splits}";

        string keyT = $"{rm.stageSceneName}_bestTime";
        string keyS = $"{rm.stageSceneName}_bestSplits";
        float bT = PlayerPrefs.GetFloat(keyT, used);
        int bS = PlayerPrefs.GetInt(keyS, splits);
        bestUsed.text = $"Best Time: {bT:0.00}s";
        bestSplits.text = $"Best Splits: {bS}";
    }

    public void Next() => SceneManager.LoadScene("MainMenu");
    public void Retry() => RunManager.Instance.StartNewRun();
}
