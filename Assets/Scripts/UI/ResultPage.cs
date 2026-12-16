using UnityEngine;
using UnityEngine.UI;

// 成績立即顯示，網路回覆只更新狀態文字。
public class ResultPage : MonoBehaviour
{
    public Text player, level, moves, time, hints, status;
    public Text best;
    public Button replay;
    public GoogleFormUploader uploader;
#if UNITY_EDITOR
    // 每次重開編輯器預設只在本機試玩。此選項不影響 GoogleTest 或 Android。
    const string UploadMenu = "Cube Lab/自動上傳遊戲成績";
    const string UploadKey = "CubeLab.UploadResults";

    public static bool EditorAutoUpload
    {
        get => UnityEditor.SessionState.GetBool(UploadKey, false);
        set => UnityEditor.SessionState.SetBool(UploadKey, value);
    }

    [UnityEditor.MenuItem(UploadMenu)]
    static void ToggleUpload() => EditorAutoUpload = !EditorAutoUpload;

    [UnityEditor.MenuItem(UploadMenu, true)]
    static bool CheckUploadMenu()
    {
        UnityEditor.Menu.SetChecked(UploadMenu, EditorAutoUpload);
        return true;
    }
#endif

    void Start()
    {
        best.text = LocalProfile.Current.Best(GameData.PlayerName, GameData.Level);
        replay.interactable = GameData.CompletedScramble != null;
        replay.onClick.AddListener(() => {
            if (GameData.CompletedScramble != null && SceneLoader.TryLoad("Game"))
                GameData.ReplayRequested = true;
        });
        player.text = GameData.PlayerName;
        level.text = GameData.Level;
        moves.text = GameData.MoveCount.ToString();
        time.text = GameTimer.FormatPrecise(GameData.ElapsedSeconds);
        hints.text = $"使用提示 {GameData.HintCount} 次";
#if UNITY_EDITOR
        if (!EditorAutoUpload)
        {
            status.text = "本機試玩，未上傳";
            return;
        }
#endif
        status.text = "上傳中…";
        uploader.Send(GameData.PlayerName, GameData.Level, GameData.MoveCount,
                      GameTimer.ToWholeSeconds(GameData.ElapsedSeconds), (ok, message) => {
                          if (status)
                              status.text = message;
                      });
    }
}
