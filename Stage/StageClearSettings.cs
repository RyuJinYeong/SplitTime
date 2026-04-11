using UnityEngine;

public class StageClearSettings : MonoBehaviour
{
    [Header("Stage Info")]
    public string stageId;
    public string displayName;

    [Header("3-Star Conditions")]
    public float timeStarSeconds = 30f;    // 시간제한
    public int splitStarMax = 2;           // 분리 횟수 제한
}