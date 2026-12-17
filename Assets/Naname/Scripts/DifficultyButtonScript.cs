using UnityEngine;
using UnityEngine.UI;

public class DifficultyButtonScript : MonoBehaviour
{
    [SerializeField] private MusicDataManager.Difficulty difficulty;

    [SerializeField] private Image background;

    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inActiveSprite;

    [SerializeField] private Button selfButton;

    public Button SelfButton => selfButton;

    public MusicDataManager.Difficulty Difficulty => difficulty;

    /// <summary>
    /// 選択時なら選択時の画像、そうでなければ非選択時の画像に切り替える
    /// </summary>
    public void SetSelected(bool isSelected)
    {
        selfButton = GetComponent<Button>();

        if (isSelected)
            background.sprite = activeSprite;

        else 
            background.sprite = inActiveSprite;
    }
}
