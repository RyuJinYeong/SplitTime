using UnityEngine;

[CreateAssetMenu(menuName = "Timeless/StageList")]
public class StageList : ScriptableObject
{
    public string[] stageSceneNames;
}

public class StageLoader : MonoBehaviour
{
    public StageList stages;
    public void LoadStageByIndex(int i)
    {
        if (i < 0 || i >= stages.stageSceneNames.Length) return;
        RunManager.Instance.stageSceneName = stages.stageSceneNames[i];
        RunManager.Instance.StartNewRun();
    }
}
