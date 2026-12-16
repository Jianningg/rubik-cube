#if UNITY_EDITOR
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// 使用實際相機渲染兩種直式比例並確認按鈕沒有超出畫面。
public class ScreenTests
{
    [UnityTest]
    public IEnumerator PortraitPages()
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            Assert.Ignore("渲染測試需要圖形裝置");
        Directory.CreateDirectory("Builds/Preview");
        foreach (string scene in new[] { "Main", "Game", "Learn", "Level", "Info", "Help", "Result" })
        {
            if (scene == "Result" && GoogleFormConfig.IsConfigured)
                continue;
            GameData.PlayerName = scene == "Result" ? "小明" : "";
            GameData.Level = "簡易";
            GameData.ScrambleMoves = 2;
            yield return SceneManager.LoadSceneAsync(scene);
            yield return new WaitForSeconds(0.65f);
            var cam = Camera.main;
            var layout = Object.FindObjectOfType<PortraitLayout>();
            foreach (int width in new[] { 1080, 960 })
            {
                int height = width == 1080 ? 1920 : 1280;
                var rt = RenderTexture.GetTemporary(width, height, 24);
                cam.targetTexture = rt;
                layout.Apply();
                yield return null;
                yield return null;
                Capture(scene + width, cam, rt);
                if (scene == "Help")
                {
                    var pager = Object.FindObjectOfType<HelpPager>();
                    foreach (var sheet in pager.pages)
                        Assert.IsNotNull(sheet.GetComponentInChildren<RawImage>(true).texture);
                    pager.nextButton.onClick.Invoke();
                    Capture("HelpNext" + width, cam, rt);
                    pager.prevButton.onClick.Invoke();
                }
                foreach (var btn in Object.FindObjectsOfType<Button>())
                {
                    var corners = new Vector3[4];
                    btn.GetComponent<RectTransform>().GetWorldCorners(corners);
                    foreach (var corner in corners)
                    {
                        Vector3 v = cam.WorldToViewportPoint(corner);
                        Assert.That(v.x, Is.InRange(0f, 1f), scene + btn.name);
                        Assert.That(v.y, Is.InRange(0f, 1f), scene + btn.name);
                    }
                }
                if (scene == "Game" && width == 1080)
                {
                    var game = Object.FindObjectOfType<GameController>();
                    game.hintButton.onClick.Invoke();
                    game.flipButton.onClick.Invoke();
                    yield return new WaitForSeconds(0.45f);
                    Capture("Hint", cam, rt);
                }
                cam.targetTexture = null;
                RenderTexture.ReleaseTemporary(rt);
            }
        }
    }
    void Capture(string name, Camera cam, RenderTexture rt)
    {
        var old = RenderTexture.active;
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var texture = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        texture.Apply();
        File.WriteAllBytes("Builds/Preview/" + name + ".png", texture.EncodeToPNG());
        Object.Destroy(texture);
        RenderTexture.active = old;
    }
}
#endif
