using UnityEngine;
using UnityEngine.EventSystems;

// 按下時輕微縮小，放開時平滑恢復。
public class UIButtonAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    float target = 1;
    public void OnPointerDown(PointerEventData e) => target = 0.92f;
    public void OnPointerUp(PointerEventData e) => target = 1;
    void OnDisable()
    {
        target = 1;
        transform.localScale = Vector3.one;
    }
    void Update()
    {
        if (transform.localScale.x != target)
            transform.localScale =
                Vector3.one * Mathf.MoveTowards(transform.localScale.x, target, Time.unscaledDeltaTime);
    }
}
