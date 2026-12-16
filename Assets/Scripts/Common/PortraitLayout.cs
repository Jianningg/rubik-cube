using UnityEngine;

// 以安全區為準，把 1080 寬的版面置中。短螢幕收緊留白，長螢幕限制最大間距。
public class PortraitLayout : MonoBehaviour
{
    public RectTransform page;
    public Camera cam;
    public float cubeY, cubeSize;
    Vector3 basePosition;
    Rect lastSafe;
    Vector2 lastPixels;
    void Awake()
    {
        basePosition = cam.transform.localPosition;
        Apply();
    }
    void LateUpdate() => Apply();

    public void Apply()
    {
        var pixels = cam.pixelRect.size;
        var safe = cam.targetTexture ? cam.pixelRect : Screen.safeArea;
        if (safe.width <= 0 || safe.height <= 0)
            safe = cam.pixelRect;
        if (safe == lastSafe && pixels == lastPixels)
            return;
        lastSafe = safe;
        lastPixels = pixels;
        float scale = Mathf.Min(safe.width / 1080f, safe.height / 1700f);
        float height = Mathf.Min(2040, safe.height / scale);
        float canvasScale = Mathf.Sqrt(pixels.x / 1080f * pixels.y / 1920f);
        page.localScale = Vector3.one * (scale / canvasScale);
        page.sizeDelta = new Vector2(1080, height);
        page.anchoredPosition = (safe.center - pixels / 2) / canvasScale;

        // 相機向下平移，把原點投影到控制區上方；整個支架轉動時仍保持置中。
        if (cubeSize <= 0)
            return;
        float unit = scale * cubeSize / 4.9f;
        cam.orthographicSize = pixels.y / (2 * unit);
        Vector2 offset = safe.center - pixels / 2;
        offset.y += (0.5f - cubeY / 1920f) * height * scale;
        cam.transform.localPosition = basePosition - cam.transform.localRotation * (Vector3)(offset / unit);
    }
}
