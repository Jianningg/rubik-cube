#if UNITY_EDITOR
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// 使用實際相機渲染兩種直式比例並確認按鈕沒有超出畫面。
public class ScreenTests : LocalPlayFixture
{
    [UnityTest]
    public IEnumerator PortraitPages()
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            Assert.Ignore("渲染測試需要圖形裝置");
        Directory.CreateDirectory("Builds/Preview");
        LocalProfile.Current.Record("小明", "簡易", 2, 0.75f);
        LocalProfile.Current.Record("小明", "自訂 99 步", 110, 132.25f);
        GameData.ResetRound();
        foreach (string scene in new[] { "Main", "Game", "Learn", "Level", "Info", "Help", "Result" })
        {
            GameData.PlayerName = scene == "Result" || scene == "Level" ? "小明" : "";
            GameData.Level = "簡易";
            GameData.ScrambleMoves = 2;
            if (scene == "Result")
            {
                GameData.MoveCount = 4;
                GameData.HintCount = 1;
                GameData.ElapsedSeconds = 3.5f;
                GameData.CompletedScramble = new System.Collections.Generic.List<string> { "R", "U" };
            }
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
                if (scene == "Learn")
                {
                    var lesson = Object.FindObjectOfType<LearnPage>();
                    lesson.next.onClick.Invoke();
                    lesson.next.onClick.Invoke();
                    Assert.AreEqual("中層轉動", lesson.title.text);
                    Capture("LearnMiddle" + width, cam, rt);
                    lesson.previous.onClick.Invoke();
                    lesson.previous.onClick.Invoke();
                }
                if (scene == "Level")
                {
                    var level = Object.FindObjectOfType<LevelPage>();
                    level.customButton.onClick.Invoke();
                    level.steps.text = "99";
                    yield return new WaitForSeconds(0.45f);
                    Capture("Custom" + width, cam, rt);
                    level.steps.text = "100";
                    yield return new WaitForSeconds(0.15f);
                    Capture("Invalid" + width, cam, rt);
                    level.cancelCustom.onClick.Invoke();
                }
                if (scene == "Game")
                {
                    var game = Object.FindObjectOfType<GameController>();
                    Assert.AreEqual(5, layout.page.GetComponentsInChildren<Button>().Length);
                    string original = game.levelText.text;
                    game.levelText.text = "自訂 99 步";
                    Capture("CustomGame" + width, cam, rt);
                    game.levelText.text = original;
                    game.levelButton.onClick.Invoke();
                    yield return new WaitForSeconds(0.45f);
                    var action = game.confirmButton.GetComponent<RectTransform>();
                    var nav = game.levelButton.GetComponent<RectTransform>();
                    Assert.Greater(nav.InverseTransformPoint(action.TransformPoint(action.rect.min)).y,
                                   nav.rect.yMax, "避免連點兩次回關卡就退出");
                    Capture("Exit" + width, cam, rt);
                    game.continueButton.onClick.Invoke();
                    game.restartButton.onClick.Invoke();
                    yield return new WaitForSeconds(0.45f);
                    Capture("Restart" + width, cam, rt);
                    game.continueButton.onClick.Invoke();
                }
                if (scene == "Help")
                {
                    var pager = Object.FindObjectOfType<HelpPager>();
                    foreach (var sheet in pager.pages)
                        Assert.IsNotNull(sheet.GetComponentInChildren<RawImage>(true).texture);
                    pager.nextButton.onClick.Invoke();
                    Capture("HelpNext" + width, cam, rt);
                    pager.prevButton.onClick.Invoke();
                }
                foreach (var btn in layout.page.GetComponentsInChildren<Button>(true))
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
                    game.orbit.transform.rotation = Quaternion.Euler(0, 90, 0);
                    yield return new WaitForSeconds(0.45f);
                    Capture("Hint", cam, rt);
                    var mesh = game.arrow.canvasRenderer.GetMesh();
                    Assert.IsNotNull(mesh);
                    Assert.GreaterOrEqual(mesh.vertexCount, 14);
                    Assert.IsTrue(game.arrow.rectTransform.rect.Contains(mesh.bounds.center), mesh.bounds.ToString());
                    Assert.Greater(mesh.bounds.size.magnitude, 100, mesh.bounds.ToString());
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
