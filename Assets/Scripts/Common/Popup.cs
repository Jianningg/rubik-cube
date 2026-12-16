using UnityEngine;
using UnityEngine.UI;

// 需要玩家確認的提示，遮罩會擋住下方按鈕。
public class Popup : MonoBehaviour
{
    public Text messageText;
    public void Show(string message)
    {
        messageText.text = message;
        gameObject.SetActive(true);
    }
    public void Hide() => gameObject.SetActive(false);
}
