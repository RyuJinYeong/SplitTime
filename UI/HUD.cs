using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI splitText;

    void Update()
    {
        if (!RunManager.Instance) return;

        float elapsed = Mathf.Max(0f, RunManager.Instance.GetCurrentRunnerElapsed());
        timeText.text = $"{elapsed:0.0}s";

        splitText.text = $"Splits: {RunManager.Instance.GetCurrentSplitCount()}";
    }
}