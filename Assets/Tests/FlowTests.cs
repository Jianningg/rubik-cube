using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// 自動測試期間關閉成績上傳，結束後還原使用者原本的選項。
public abstract class LocalPlayFixture
{
#if UNITY_EDITOR
    bool previous;

    [SetUp]
    public void UseLocalResults()
    {
        previous = ResultPage.EditorAutoUpload;
        ResultPage.EditorAutoUpload = false;
    }

    [TearDown]
    public void RestoreUploadChoice() => ResultPage.EditorAutoUpload = previous;
#endif
}

// 在實際場景操作按鈕，確認鎖定、重玩和關卡切換。
public class FlowTests : LocalPlayFixture
{
    IEnumerator Load(string scene)
    {
        yield return SceneManager.LoadSceneAsync(scene);
        yield return null;
        Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
    }

    // 等到非同步場景載入並跑完 Start。超時仍要讓測試失敗。
    IEnumerator Arrive(string scene)
    {
        double deadline = Time.realtimeSinceStartupAsDouble + 6;
        while (SceneManager.GetActiveScene().name != scene && Time.realtimeSinceStartupAsDouble < deadline)
            yield return null;
        Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
        yield return null;
    }

    IEnumerator Rest(GameController game)
    {
        double deadline = Time.realtimeSinceStartupAsDouble + 4;
        while ((game.rotator.IsBusy || game.orbit.IsBusy) && Time.realtimeSinceStartupAsDouble < deadline)
            yield return null;
        Assert.IsFalse(game.rotator.IsBusy || game.orbit.IsBusy);
    }

    void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();

    [UnityTest]
    public IEnumerator NavigationAndReplay()
    {
#if !UNITY_EDITOR
        if (GoogleFormConfig.IsConfigured)
            Assert.Ignore("避免在裝置自動測試時寫入真實表單");
#endif
        yield return Load("Main");
        Click("Help");
        yield return Arrive("Help");
        Click("Next");
        Click("Next");
        yield return Arrive("Main");
        Click("Start");
        yield return Arrive("Info");
        var input = Object.FindObjectOfType<InputField>();
        input.text = "   ";
        Click("Confirm");
        Assert.IsNotNull(Object.FindObjectOfType<Popup>());
        Click("Dismiss");
        input.text = "1234567890123";
        Assert.AreEqual(10, input.text.Length);
        input.text = " 小明 ";
        Click("Confirm");
        yield return Arrive("Level");
        Assert.AreEqual("小明", GameData.PlayerName);
        Click("Hard");
        yield return Arrive("Game");
        Assert.AreEqual(6, GameData.ScrambleMoves);
        var game = Object.FindObjectOfType<GameController>();
        Click("Undo");
        Assert.AreEqual(0, GameData.MoveCount);
        for (int i = 0; i < 10; i++)
            Click("R");
        Assert.IsTrue(game.rotator.IsBusy);
        Assert.IsFalse(game.CanSwipe);
        Assert.IsFalse(game.timer.Running);
        yield return Rest(game);
        Assert.IsTrue(game.timer.Running);
        Assert.AreEqual(1, GameData.MoveCount);
        Click("Undo");
        yield return Rest(game);
        Assert.AreEqual(2, GameData.MoveCount);
        Click("Hint");
        Click("Restart");
        Assert.AreEqual(1, GameData.HintCount);
        Click("ConfirmAction");
        Assert.AreEqual(0, GameData.HintCount);
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.IsFalse(game.timer.Running);
        Click("Hint");
        Click("Flip");
        Assert.IsFalse(game.CanSwipe);
        yield return Rest(game);
        for (int i = 0; i < 6; i++)
        {
            if (i > 0)
                Click("Hint");
            Click(game.hintText.text.Replace("下一步：", ""));
            yield return Rest(game);
        }
        Assert.IsTrue(CubeSolvedChecker.IsSolved(game.rotator.transform));
        Click("Hint");
        Click("Restart");
        Click("F");
        Assert.AreEqual(6, GameData.MoveCount);
        Assert.AreEqual(6, GameData.HintCount);
        Assert.IsFalse(game.timer.Running);
        yield return Arrive("Result");
        var result = Object.FindObjectOfType<ResultPage>();
#if UNITY_EDITOR
        Assert.AreEqual("本機試玩，未上傳", result.status.text);
#endif
        Assert.AreEqual("小明", result.player.text);
        Assert.AreEqual("困難", result.level.text);
        Assert.AreEqual("6", result.moves.text);
        Assert.AreEqual("使用提示 6 次", result.hints.text);
        Assert.IsTrue(GameObject.Find("Home").GetComponent<Button>().interactable);
        Assert.IsTrue(GameObject.Find("Level").GetComponent<Button>().interactable);
        Click("Level");
        yield return Arrive("Level");
        Click("Easy");
        yield return Arrive("Game");
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.AreEqual(0, GameData.HintCount);
        Assert.AreEqual(0, GameData.ElapsedSeconds);
        Assert.AreEqual(2, GameData.ScrambleMoves);
    }

    [UnityTest]
    public IEnumerator CustomRoundAndExit()
    {
        yield return Load("Level");
        Assert.AreEqual("轉面示範", GameObject.Find("Learn").GetComponentInChildren<Text>().text);
        Click("Custom");
        var field = Object.FindObjectOfType<InputField>();
        var start = GameObject.Find("PlayCustom").GetComponent<Button>();
        foreach (string invalid in new[] { "", "1", "0", "-2", "2.5", "12a", "100", "999999999999" })
        {
            field.text = invalid;
            Assert.IsFalse(start.interactable, invalid);
            Click("PlayCustom");
        }
        field.text = "2";
        Assert.IsFalse(GameObject.Find("Minus").GetComponent<Button>().interactable);
        Click("Plus");
        Assert.AreEqual("3", field.text);
        Click("CancelCustom");
        Click("Custom");
        field.text = "99";
        Assert.IsFalse(GameObject.Find("Plus").GetComponent<Button>().interactable);
        Click("PlayCustom");
        Click("Easy");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        Assert.AreEqual("自訂 99 步", game.levelText.text);
        Assert.AreEqual(99, GameData.ScrambleMoves);
        Click("Home");
        Click("Continue");
        Assert.IsFalse(game.timer.Running);
        game.Back();
        Assert.AreEqual("回關卡", game.confirmLabel.text);
        Assert.IsTrue(game.dialog.activeSelf);
        game.Back();
        Assert.IsTrue(game.CanSwipe);
        Assert.IsFalse(game.timer.Running);
        Click("Hint");
        Click(game.hintText.text.Replace("下一步：", ""));
        Click("Level");
        yield return Rest(game);
        yield return null;
        Assert.IsFalse(game.CanSwipe);
        Assert.IsFalse(game.timer.Running);
        float paused = game.timer.Elapsed;
        Click("R");
        Click("Hint");
        Click("Undo");
        Click("Right");
        yield return new WaitForSeconds(0.25f);
        Assert.AreEqual(paused, game.timer.Elapsed);
        Assert.AreEqual(1, GameData.MoveCount);
        Assert.AreEqual(1, GameData.HintCount);
        Assert.IsFalse(game.orbit.IsBusy || game.rotator.IsBusy);
        Click("Continue");
        Assert.IsTrue(game.CanSwipe && game.timer.Running);
        yield return new WaitForSeconds(0.2f);
        Assert.Greater(game.timer.Elapsed, paused);
        float before = game.timer.Elapsed;
        Click("Restart");
        Click("Continue");
        yield return null;
        Assert.GreaterOrEqual(game.timer.Elapsed, before);
        Assert.AreEqual(1, GameData.MoveCount);
        Click("Restart");
        Click("ConfirmAction");
        Assert.AreEqual(99, GameData.ScrambleMoves);
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.IsFalse(game.timer.Running);
        Click("Hint");
        Click("Level");
        Click("Home");
        Click("ConfirmAction");
        yield return Arrive("Level");
        Assert.AreEqual(0, GameData.HintCount);
        Click("Custom");
        Assert.AreEqual("99", Object.FindObjectOfType<InputField>().text);
        Click("CancelCustom");
        Click("Medium");
        yield return Arrive("Game");
        Assert.AreEqual(4, GameData.ScrambleMoves);
        Click("Home");
        Click("ConfirmAction");
        yield return Arrive("Main");
    }

#if UNITY_EDITOR
    [UnityTest]
    public IEnumerator CustomSolveWinsOverExit()
    {
        yield return Load("Level");
        Click("Custom");
        Object.FindObjectOfType<InputField>().text = "2";
        Click("PlayCustom");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        for (int i = 0; i < 2; i++)
        {
            Click("Hint");
            Click(game.hintText.text.Replace("下一步：", ""));
            if (i == 1)
                Click("Home");
            yield return Rest(game);
        }
        Assert.IsNull(GameObject.Find("ConfirmAction"));
        yield return Arrive("Result");
        var result = Object.FindObjectOfType<ResultPage>();
        Assert.AreEqual("自訂 2 步", result.level.text);
        Assert.AreEqual("2", result.moves.text);
        Assert.AreEqual("本機試玩，未上傳", result.status.text);
    }
#endif

    [UnityTest]
    public IEnumerator StickersReceiveRaysWithoutUIBlocking()
    {
        yield return Load("Game");
        var game = Object.FindObjectOfType<GameController>();
        var cam = Camera.main;
        var events = UnityEngine.EventSystems.EventSystem.current;
        for (int view = 0; view < 8; view++)
        {
            Physics.SyncTransforms();
            int count = 0;
            foreach (var sticker in game.rotator.GetComponentsInChildren<Sticker>())
            {
                Vector3 normal = CubeSolvedChecker.StickerNormal(sticker.transform);
                if (Vector3.Dot(normal, -cam.transform.forward) < 0)
                    continue;
                var screen = cam.WorldToScreenPoint(sticker.transform.position);
                Assert.IsTrue(Physics.Raycast(cam.ScreenPointToRay(screen), out RaycastHit hit));
                Assert.AreEqual(sticker, hit.collider.GetComponent<Sticker>());
                var pointer = new UnityEngine.EventSystems.PointerEventData(events) { position = screen };
                var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
                events.RaycastAll(pointer, hits);
                Assert.IsEmpty(hits);
                count++;
            }
            Assert.AreEqual(27, count);
            Click(view == 3 ? "Flip" : "Left");
            yield return Rest(game);
        }
    }

    [UnityTest]
    public IEnumerator DemoIgnoresRepeatedPlay()
    {
        yield return Load("Learn");
        int turns = 0;
        var cube = Object.FindObjectOfType<CubeRotator>();
        cube.MoveFinished += m => turns++;
        Click("Demo");
        Click("Demo");
        double deadline = Time.realtimeSinceStartupAsDouble + 16;
        var demo = GameObject.Find("Demo").GetComponent<Button>();
        while (!demo.interactable && Time.realtimeSinceStartupAsDouble < deadline)
            yield return null;
        Assert.IsTrue(demo.interactable);
        Assert.AreEqual(24, turns);
        Assert.IsTrue(CubeSolvedChecker.IsSolved(cube.transform));
    }
}
