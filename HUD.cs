using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [Header("UI Refs")]
    public TextMeshProUGUI timeText;      // 상단 중앙: 전체 남은 시간
    public TextMeshProUGUI splitText;     // 우측/좌측: Splits 카운트

    void Update()
    {
        if (!RunManager.Instance) return;

        float t = Mathf.Max(0, RunManager.Instance.remainingTime); 
        timeText.text = $"Left Time : {t:0.0}s";
        splitText.text = $"Splits: {RunManager.Instance.recordings.Count}";
    }

}
