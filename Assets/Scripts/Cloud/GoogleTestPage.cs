using UnityEngine;
using UnityEngine.UI;

// 開發用的單次寫入測試，不在正式選單中出現。
public class GoogleTestPage : MonoBehaviour
{
    public Button send;
    public Text status;
    public GoogleFormUploader uploader;
    void Start()
    {
        send.onClick.AddListener(() => {
            send.interactable = false;
            status.text = "上傳中…";
            uploader.Send("測試", "簡易", 1, 1, (ok, message) => {
                if (!status)
                    return;
                status.text = message;
                send.interactable = true;
            });
        });
    }
}
