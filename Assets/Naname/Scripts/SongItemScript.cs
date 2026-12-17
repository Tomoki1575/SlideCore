using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SongItemScript : MonoBehaviour
{
    [Header("行の背景画像をアタッチ")]
    [SerializeField] private Image background;

    [Header("ランクバッヂの画像をアタッチ")]
    [SerializeField] private Image rankBadge;

    [Header("曲名のテキストをアタッチ")]
    [SerializeField] private TextMeshProUGUI titleLabel;

    [Header("選択時の画像をアタッチ")]
    [SerializeField] private Sprite selectedSprite;

    [Header("非選択時の画像をアタッチ")]
    [SerializeField] private Sprite unselectedSprite;

    private void Awake()
    {
        if (background == null || titleLabel == null || selectedSprite == null || unselectedSprite == null)
            Debug.LogError("[Unassigned] SongItemScript の参照が設定されていません。", this);
    }

    /// <summary>
    /// 曲名が表示された状態になる
    /// </summary>
    public void SetTitle(string title)
    {
        titleLabel.text = title;
    }

    /// <summary>
    /// 選択中なら選択時の画像、そうでなければ非選択時の画像に切り替わる。
    /// </summary>
    public void SetSelected(bool isSelect)
    {
        if (isSelect)
            background.sprite = selectedSprite;

        else
            background.sprite = unselectedSprite;
    }
}
