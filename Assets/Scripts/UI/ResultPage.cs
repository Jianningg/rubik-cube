using UnityEngine;
using UnityEngine.UI;

// 成績立即顯示，網路回覆只更新狀態文字。
public class ResultPage : MonoBehaviour
{
    public Text player, level, moves, time, hints, status;
    public GoogleFormUploader uploader;
    void Start()
    {
        player.text = GameData.PlayerName;
        level.text = GameData.Level;
        moves.text = GameData.MoveCount.ToString();
        time.text = GameTimer.Format(GameData.ElapsedSeconds);
        hints.text = $"使用提示 {GameData.HintCount} 次";
        status.text = "上傳中…";
        uploader.Send(GameData.PlayerName, GameData.Level, GameData.MoveCount,
                      GameTimer.ToWholeSeconds(GameData.ElapsedSeconds), (ok, message) => {
                          if (status)
                              status.text = message;
                      });
    }
}
