using UnityEngine;
using UnityEngine.UI;

// 包含預設隱藏的彈窗按鈕。
public class UIAutoAnim : MonoBehaviour
{
    void Awake()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
            if (!button.GetComponent<UIButtonAnim>())
                button.gameObject.AddComponent<UIButtonAnim>();
    }
}
