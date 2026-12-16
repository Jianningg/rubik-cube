using UnityEngine;
using UnityEngine.UI;

// 驗證並保存玩家輸入的姓名。
public class InfoPage : MonoBehaviour
{
    public InputField input;
    public Popup popup;
    public Button confirm, dismiss;
    public static bool IsValidName(string raw) => !string.IsNullOrWhiteSpace(raw);
    void Start()
    {
        input.characterLimit = 10;
        input.text = GameData.PlayerName;
        dismiss.onClick.AddListener(popup.Hide);
        confirm.onClick.AddListener(() => {
            if (!IsValidName(input.text))
            {
                popup.Show("請輸入姓名");
                return;
            }
            GameData.PlayerName = input.text.Trim();
            SceneLoader.Load("Level");
        });
    }
}
