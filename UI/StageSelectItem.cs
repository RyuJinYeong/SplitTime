using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StageSelectItem : MonoBehaviour
{
    [Header("UI")]
    public Button button;
    public TextMeshProUGUI stageText;

    public Image star1;
    public Image star2;
    public Image star3;

    public Sprite emptyStarSprite;
    public Sprite filledStarSprite;

    public GameObject lockObject; // 잠금 표시용

    string stageId;
    bool isUnlocked;

    public void Setup(string stageSceneName, int stageNumber, int starCount, bool unlocked)
    {
        stageId = stageSceneName;
        isUnlocked = unlocked;

        if (stageText)
            stageText.text = $"ST {stageNumber}";

        SetStar(star1, starCount >= 1);
        SetStar(star2, starCount >= 2);
        SetStar(star3, starCount >= 3);

        if (lockObject)
            lockObject.SetActive(!unlocked);

        if (button)
        {
            button.interactable = unlocked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClickStage);
        }
    }

    void SetStar(Image img, bool filled)
    {
        if (!img) return;
        img.sprite = filled ? filledStarSprite : emptyStarSprite;
    }

    void OnClickStage()
    {
        if (!isUnlocked) return;

        if (RunManager.Instance)
            RunManager.Instance.stageSceneName = stageId;

        SceneManager.LoadScene(stageId);
    }
}