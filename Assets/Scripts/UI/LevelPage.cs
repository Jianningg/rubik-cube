using UnityEngine;
using UnityEngine.UI;

// 將難度與打亂步數一起傳給下一頁。
public class LevelPage : MonoBehaviour
{
    public Button easyButton, mediumButton, hardButton, learnButton;
    void Start()
    {
        easyButton.onClick.AddListener(() => Play("簡易", 2));
        mediumButton.onClick.AddListener(() => Play("中等", 4));
        hardButton.onClick.AddListener(() => Play("困難", 6));
        learnButton.onClick.AddListener(() => SceneLoader.Load("Learn"));
    }
    void Play(string level, int count)
    {
        if (!SceneLoader.TryLoad("Game"))
            return;
        GameData.Level = level;
        GameData.ScrambleMoves = count;
    }
}
