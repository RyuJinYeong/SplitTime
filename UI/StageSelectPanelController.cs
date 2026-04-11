using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelectPanelController : MonoBehaviour
{
    [Header("Prefab / Parent")]
    public Transform contentRoot;
    public StageSelectItem stageItemPrefab;

    [Header("Stage Settings")]
    [SerializeField] string stageScenePrefix = "StageScene_";

    int totalStageCount;

    public void BuildStageButtons()
    {
        if (!contentRoot || !stageItemPrefab) return;

        totalStageCount = DetectTotalStageCount();
        SaveDataManager.UpdateTotalStageCount(totalStageCount);

        for (int i = contentRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(contentRoot.GetChild(i).gameObject);
        }

        for (int i = 1; i <= totalStageCount; i++)
        {
            string stageId = $"{stageScenePrefix}{i}";
            string previousStageId = i > 1 ? $"{stageScenePrefix}{i - 1}" : "";

            int stars = SaveDataManager.GetStageStars(stageId);
            bool unlocked = SaveDataManager.IsStageUnlocked(stageId, previousStageId);

            var item = Instantiate(stageItemPrefab, contentRoot);
            item.Setup(stageId, i, stars, unlocked);
        }
    }

    int DetectTotalStageCount()
    {
        int count = 0;

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = Path.GetFileNameWithoutExtension(path);

            if (sceneName.StartsWith(stageScenePrefix))
                count++;
        }

        return count;
    }
}