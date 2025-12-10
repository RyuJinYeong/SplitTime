using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelectMenu : MonoBehaviour
{
    [Tooltip("로드할 씬 이름 배열(버튼 인덱스로 접근)")]
    public string[] stageSceneNames;

    // 버튼 onClick에 이 메서드를 인자로 인덱스 전달 연결
    public void LoadStageByIndex(int index)
    {
        if (index < 0 || index >= stageSceneNames.Length) return;
        SceneManager.LoadScene(stageSceneNames[index]);
    }

    // 버튼에 직접 씬 이름을 넣고 싶다면:
    public void LoadStageByName(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
            SceneManager.LoadScene(sceneName);
    }
}
