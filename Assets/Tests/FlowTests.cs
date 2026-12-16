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
    LocalProfile previousProfile;
    const string TestPrefix = "CubeLab.PlayTests.";

    [SetUp]
    public void UseLocalResults()
    {
        previous = ResultPage.EditorAutoUpload;
        ResultPage.EditorAutoUpload = false;
        previousProfile = LocalProfile.Current;
        LocalProfile.Current = new LocalProfile(TestPrefix);
        GameData.ResetRound();
    }

    [TearDown]
    public void RestoreUploadChoice()
    {
        ResultPage.EditorAutoUpload = previous;
        LocalProfile.Current = previousProfile;
        foreach (string name in new[] { "小明|困難", "小明|簡易", "小明|自訂 99 步", "甲|自訂 2 步" })
        {
            string key = TestPrefix + Hash128.Compute(name);
            PlayerPrefs.DeleteKey(key + ".moves");
            PlayerPrefs.DeleteKey(key + ".time");
        }
        PlayerPrefs.DeleteKey(TestPrefix + "Sound");
        PlayerPrefs.DeleteKey(TestPrefix + "Vibration");
        PlayerPrefs.Save();
    }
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
        while ((game.rotator.IsBusy) && Time.realtimeSinceStartupAsDouble < deadline)
            yield return null;
        Assert.IsFalse(game.rotator.IsBusy);
    }

    void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();

    static void SwipeMove(GameController game, string move)
    {
        var input = game.GetComponent<SwipeInput>();
        var cam = input.cam;
        Physics.SyncTransforms();
        Assert.IsTrue(ViewMapper.HintPath(move, -cam.transform.forward, out var a, out var b), move);
        input.Begin(cam.WorldToScreenPoint(a), -999);
        input.End(cam.WorldToScreenPoint(b));
    }

    static void DragSpace(GameController game, Vector2 delta)
    {
        var input = game.GetComponent<SwipeInput>();
        var cam = input.cam;
        Vector2 start = new Vector2(0.05f * cam.pixelWidth, 0.82f * cam.pixelHeight);
        input.Begin(start, -999);
        input.Move(start + delta * cam.pixelWidth);
        input.End(start + delta * cam.pixelWidth);
    }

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
            game.PlayerMove("R");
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
        game.orbit.transform.rotation = Quaternion.Euler(0, 180, 0);
        Assert.IsTrue(game.CanSwipe);
        yield return Rest(game);
        for (int i = 0; i < 6; i++)
        {
            if (i > 0)
                Click("Hint");
            SwipeMove(game, game.arrow.Move);
            yield return Rest(game);
        }
        Assert.IsTrue(CubeSolvedChecker.IsSolved(game.rotator.transform));
        Click("Hint");
        Click("Restart");
        game.PlayerMove("F");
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
        SwipeMove(game, game.arrow.Move);
        Click("Level");
        yield return Rest(game);
        yield return null;
        Assert.IsFalse(game.CanSwipe);
        Assert.IsFalse(game.timer.Running);
        float paused = game.timer.Elapsed;
        game.PlayerMove("R");
        Click("Hint");
        Click("Undo");
        DragSpace(game, Vector2.right);
        yield return new WaitForSeconds(0.25f);
        Assert.AreEqual(paused, game.timer.Elapsed);
        Assert.AreEqual(1, GameData.MoveCount);
        Assert.AreEqual(1, GameData.HintCount);
        Assert.IsFalse(game.rotator.IsBusy);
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
    // 逐塊比較位置與方向，包含從畫面上看不到的面。
    static string Pose(GameController game)
    {
        var pose = new System.Text.StringBuilder();
        foreach (var block in game.rotator.cubies)
        {
            pose.Append(block.localPosition);
            pose.Append(Vector3Int.RoundToInt(block.localRotation * Vector3.up));
            pose.Append(Vector3Int.RoundToInt(block.localRotation * Vector3.forward));
        }
        return pose.ToString();
    }

    [UnityTest]
    public IEnumerator BackgroundAndDialogPauseIndependently()
    {
        yield return Load("Level");
        Click("Hard");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        game.SendMessage("OnApplicationPause", true);
        game.SendMessage("OnApplicationPause", false);
        Assert.IsFalse(game.timer.Running);
        game.PlayerMove("U");
        yield return Rest(game);
        yield return new WaitForSeconds(0.15f);
        game.SendMessage("OnApplicationFocus", false);
        game.SendMessage("OnApplicationPause", true);
        float pausedAt = game.timer.Elapsed;
        game.PlayerMove("R");
        yield return new WaitForSeconds(0.3f);
        Assert.AreEqual(pausedAt, game.timer.Elapsed);
        Assert.AreEqual(1, GameData.MoveCount);
        game.SendMessage("OnApplicationFocus", true);
        Assert.IsFalse(game.timer.Running);
        game.SendMessage("OnApplicationPause", false);
        Assert.IsTrue(game.timer.Running);
        yield return null;
        Assert.GreaterOrEqual(game.timer.Elapsed, pausedAt);
        Click("Home");
        game.SendMessage("OnApplicationPause", true);
        game.SendMessage("OnApplicationPause", false);
        Assert.IsFalse(game.timer.Running);
        Assert.IsTrue(game.dialog.activeSelf);
        Click("Continue");
        Assert.IsTrue(game.timer.Running);
        game.PlayerMove("L");
        game.SendMessage("OnApplicationPause", true);
        yield return Rest(game);
        Assert.IsFalse(game.timer.Running);
        game.SendMessage("OnApplicationPause", false);
        Assert.IsTrue(game.timer.Running);
    }

    [UnityTest]
    public IEnumerator FeedbackControlsSurviveSceneChanges()
    {
        yield return Load("Main");
        Assert.AreEqual(1, Object.FindObjectsOfType<AudioListener>().Length);
        Click("Sound");
        Click("Vibration");
        yield return Load("Main");
        var feedback = Object.FindObjectOfType<PlayFeedback>();
        Assert.AreEqual("音效　關", feedback.soundButton.GetComponentInChildren<Text>().text);
        Assert.AreEqual("震動　開", feedback.vibrationButton.GetComponentInChildren<Text>().text);
        var source = feedback.GetComponent<AudioSource>();
        feedback.OnTurn(true);
        Assert.IsFalse(source.isPlaying);
        Click("Sound");
        feedback.OnTurn(true);
        yield return null;
        Assert.IsTrue(source.isPlaying);
        Click("Sound");
        Assert.IsFalse(source.isPlaying);
    }

    [UnityTest]
    public IEnumerator SliceGesturesHintsAndUndoFollowTheView()
    {
        yield return Load("Level");
        Click("Easy");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        string original = Pose(game);
        foreach (string slice in new[] { "M", "E", "S" })
        {
            SwipeMove(game, slice);
            game.PlayerMove("U");
            yield return Rest(game);
            Assert.AreNotEqual(original, Pose(game));
            Click("Hint");
            Assert.AreEqual(slice + "'", game.arrow.Move);
            Click("Undo");
            yield return Rest(game);
            Assert.AreEqual(original, Pose(game));
        }
        Assert.AreEqual(6, GameData.MoveCount);
        SwipeMove(game, "M");
        yield return Rest(game);
        Click("Hint");
        game.orbit.transform.rotation = Quaternion.Euler(0, 90, 0);
        yield return Rest(game);
        Assert.AreEqual("M'", game.arrow.Move);
        SwipeMove(game, game.arrow.Move);
        yield return Rest(game);
        Assert.AreEqual(original, Pose(game));
        Assert.AreEqual(8, GameData.MoveCount);
        Click("Restart");
        Click("Same");
        Assert.AreEqual(original, Pose(game));
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.AreEqual(0, GameData.HintCount);
    }

    [UnityTest]
    public IEnumerator DragFromEmptySpaceNeverTurnsALayer()
    {
        yield return Load("Game");
        var game = Object.FindObjectOfType<GameController>();
        var original = Pose(game);
        DragSpace(game, new Vector2(0.70f, -0.50f));
        var after = game.orbit.transform.rotation;
        Assert.Greater(Quaternion.Angle(Quaternion.identity, after), 100);
        yield return new WaitForSeconds(0.1f);
        Assert.Greater(Quaternion.Angle(after, game.orbit.transform.rotation), 0.1f);
        Assert.AreEqual(original, Pose(game));
        Assert.IsFalse(game.timer.Running);
        Assert.AreEqual(0, GameData.MoveCount);
        DragSpace(game, Vector2.zero);
        DragSpace(game, Vector2.zero);
        Assert.AreEqual(Quaternion.identity, game.orbit.transform.rotation);
        game.orbit.transform.rotation = Quaternion.Euler(15, 25, 40);
        Click("Home");
        var locked = game.orbit.transform.rotation;
        DragSpace(game, Vector2.left);
        Assert.AreEqual(locked, game.orbit.transform.rotation);
        Click("Continue");
        Assert.AreEqual(0, GameData.MoveCount);
    }

    [UnityTest]
    public IEnumerator AllTurnsCanBeSwipedAtAnObliqueAngle()
    {
        yield return Load("Level");
        Click("Hard");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        var original = Pose(game);
        var cam = game.GetComponent<SwipeInput>().cam;
        game.orbit.transform.rotation = Quaternion.FromToRotation(-cam.transform.forward,
                                                                  new Vector3(-4, -7, 5).normalized);
        string lastTurn = null;
        game.rotator.MoveFinished += move => lastTurn = move;
        foreach (string move in CubeMove.AllMoves)
        {
            SwipeMove(game, move);
            yield return Rest(game);
            Assert.AreEqual(move, lastTurn);
            SwipeMove(game, CubeMove.Inverse(move));
            yield return Rest(game);
            Assert.AreEqual(CubeMove.Inverse(move), lastTurn);
            Assert.AreEqual(original, Pose(game));
        }
        Assert.AreEqual(36, GameData.MoveCount);
    }

    [UnityTest]
    public IEnumerator SamePuzzleAfterLongScramble()
    {
        yield return Load("Level");
        Click("Custom");
        Object.FindObjectOfType<InputField>().text = "99";
        Click("PlayCustom");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        var original = Pose(game);
        Click("Hint");
        var hint = game.arrow.Move;
        DragSpace(game, new Vector2(0.21f, 0.43f));
        yield return Rest(game);
        game.PlayerMove("F");
        yield return Rest(game);
        Click("Restart");
        Click("Same");
        Assert.AreEqual(original, Pose(game));
        Assert.AreEqual(Quaternion.identity, game.orbit.transform.rotation);
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.AreEqual(0, GameData.HintCount);
        Assert.IsFalse(game.timer.Running);
        Click("Hint");
        Assert.AreEqual(hint, game.arrow.Move);
        Click("Undo");
        Assert.IsFalse(game.rotator.IsBusy);
        Click("Restart");
        Click("ConfirmAction");
        Assert.AreNotEqual(original, Pose(game));
    }

    [UnityTest]
    public IEnumerator CustomSolveWinsOverExit()
    {
        GameData.PlayerName = "甲";
        yield return Load("Level");
        Click("Custom");
        Object.FindObjectOfType<InputField>().text = "2";
        Click("PlayCustom");
        yield return Arrive("Game");
        var game = Object.FindObjectOfType<GameController>();
        string original = Pose(game);
        for (int i = 0; i < 2; i++)
        {
            Click("Hint");
            SwipeMove(game, game.arrow.Move);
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
        Assert.That(result.best.text, Does.Contain("最少 2 步"));
        Click("Replay");
        Click("Replay");
        yield return Arrive("Game");
        var replay = Object.FindObjectOfType<GameController>();
        Assert.AreEqual(original, Pose(replay));
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.IsFalse(replay.timer.Running);
        Assert.IsFalse(GameData.ReplayRequested);
        Click("Level");
        Click("ConfirmAction");
        yield return Arrive("Level");
        Click("Custom");
        Assert.That(Object.FindObjectOfType<LevelPage>().feedback.text, Does.Contain("最少 2 步"));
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
            game.orbit.transform.rotation = Quaternion.Euler(0, (view + 1) * 90, view >= 3 ? 180 : 0);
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
