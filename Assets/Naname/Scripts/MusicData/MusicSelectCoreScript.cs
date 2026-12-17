using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MusicSelectCoreScript : MonoBehaviour
{
    [SerializeField] private MusicDataList musicDataList;
    [SerializeField] private MusicSelection currentSelection;

    [Header("難易度ボタン")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;

    [SerializeField] private DifficultyButtonScript[] difficultyButtons;

    [Header("曲情報")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI artistText;

    [Header("難易度ラベル")]
    [SerializeField] private TextMeshProUGUI easyLabelText;
    [SerializeField] private TextMeshProUGUI normalLabelText;
    [SerializeField] private TextMeshProUGUI hardLabelText;

    [Header("曲リスト")]
    [SerializeField] private GameObject songItemPrefab;
    [SerializeField] private Transform contentParent;

    [SerializeField] private BestScoreDisplayScript bestScoreDisplay;

    private readonly List<SongItemScript> items = new List<SongItemScript>();

    private int currentIndex = 0;
    private MusicDataManager.Difficulty currentDifficulty = MusicDataManager.Difficulty.Easy;
    private MusicData music;

    private void Start()
    {
        foreach (DifficultyButtonScript b in difficultyButtons)
        {
            b.SelfButton.onClick.AddListener(() => SelectDifficulty(b.Difficulty));
        }

        BuildSongList();
        RefreshPanel();
    }

    /// <summary>
    /// 難易度のボタンが押された時、現在の難易度を記録しボタンの見た目を変更する
    /// </summary>
    private void SelectDifficulty(MusicDataManager.Difficulty difficulty)
    {
        currentDifficulty = difficulty;

        foreach (DifficultyButtonScript b in difficultyButtons)
        {
            b.SetSelected(b.Difficulty == currentDifficulty);
        }

        Debug.Log($"[MusicSelect] 選択中の項目 / 曲：{music} / 難易度：{currentDifficulty}");

    }

    /// <summary>
    /// 画面を更新(セレクトシーン開始時や、曲選択時に別の曲のタイトルを押すとき)
    /// </summary>
    private void RefreshPanel()
    {
        if (musicDataList == null || musicDataList.allTracks == null || musicDataList.allTracks.Count == 0) return;

        music = musicDataList.allTracks[currentIndex];

        if (music == null) return;

        titleText.text = music.title;
        artistText.text = music.artist;

        PreviewSongScript.Instance.PlayPreviewSong(music);

        bool hasAudio = music.audioClip != null;    // 音源が無い曲はそもそも遊べない

        ApplyDifficultyText(easyButton, easyLabelText, "Easy", music.chartEasy, music.levelEasy, hasAudio);
        ApplyDifficultyText(normalButton, normalLabelText, "Normal", music.chartNormal, music.levelNormal, hasAudio);
        ApplyDifficultyText(hardButton, hardLabelText, "Hard", music.chartHard, music.levelHard, hasAudio);

        if (bestScoreDisplay != null)
            bestScoreDisplay.Refresh(music);

        Debug.Log($"[MusicSelect] 選択中の項目 / 曲：{music} / 難易度：{currentDifficulty}");

        ApplySelectSongSprite();
    }

    /// <summary>
    /// 各難易度の難易度レベルを適応
    /// </summary>
    private void ApplyDifficultyText(Button button, TextMeshProUGUI labelText, string difficultyName, TextAsset chart, int level, bool hasAudio)
    {
        labelText.text = $"{difficultyName}  Lv.{level}\nGame Start!";

        // 曲のリストが無かったらボタンを押せないようにする
        button.interactable = hasAudio && (chart != null);
    }

    /// <summary>
    /// 曲選択のリストを生成
    /// </summary>
    private void BuildSongList()
    {
        if (musicDataList == null || musicDataList.allTracks == null) return;        

        // 手で置いたテスト用アイテムが残っていても掃除する
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
        items.Clear();

        for (int i = 0; i < musicDataList.allTracks.Count; i++)
        {
            music = musicDataList.allTracks[i];

            if (music == null)
                continue;

            GameObject item = Instantiate(songItemPrefab, contentParent);
            SongItemScript songItem = item.GetComponent<SongItemScript>();

            if (songItem == null)
            {
                Debug.LogError("[Unassigned] songItemPrefabにSongItemScriptがアタッチされていません", this);
                Destroy(item);
                continue;
            }

            songItem.SetTitle(music.title);
            items.Add(songItem);

            int index = i;

            Button button = item.GetComponent<Button>();

            if (button != null)
                button.onClick.AddListener(() => SelectMusic(index));
        }
    }

    /// <summary>
    /// 現在選ばれている曲にだけ、「選曲中の背景画像」を適応する
    /// </summary>
    public void ApplySelectSongSprite()
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (i == currentIndex)
                items[i].SetSelected(true);

            else
                items[i].SetSelected(false);
        }
    }

    /// <summary>
    /// どの曲が選ばれているかを判別
    /// </summary>
    public void SelectMusic(int index)
    {
        if (musicDataList == null || musicDataList.allTracks == null) return;

        if (index < 0 || index >= musicDataList.allTracks.Count) return;

        currentIndex = index;
        RefreshPanel();
    }

    /// <summary>
    /// 今選択されているのが何の曲で、どの難易度なのかを判定した後、ゲームを開始する
    /// </summary>
    private void StartGame(MusicDataManager.Difficulty difficulty)
    {
        if (currentSelection == null || musicDataList == null || musicDataList.allTracks == null || currentIndex < 0 || currentIndex >= musicDataList.allTracks.Count) return;
                
        music = musicDataList.allTracks[currentIndex];

        if (music == null) return;

        // 共有の CurrentSelection に「今選ばれているもの」を書き込む
        currentSelection.musicData = music;
        currentSelection.difficulty = difficulty;

        SceneLoaderScript.Instance.LoadSceneWithFade("GameScene");
    }
}
