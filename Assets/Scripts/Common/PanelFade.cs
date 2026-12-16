using System.Collections;
using UnityEngine;

// 場景主面板及彈窗每次開啟都淡入。
[RequireComponent(typeof(CanvasGroup))]
public class PanelFade : MonoBehaviour
{
    void OnEnable() => StartCoroutine(Fade());
    IEnumerator Fade()
    {
        var group = GetComponent<CanvasGroup>();
        group.alpha = 0;
        while (group.alpha < 1)
        {
            group.alpha = Mathf.Min(1, group.alpha + Time.unscaledDeltaTime / 0.4f);
            yield return null;
        }
    }
}
