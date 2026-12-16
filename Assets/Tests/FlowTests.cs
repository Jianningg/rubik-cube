using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// 在實際場景操作按鈕，確認鎖定、重玩和關卡切換。
public class FlowTests
{
    IEnumerator Load(string scene)
    {
        yield return SceneManager.LoadSceneAsync(scene);
        yield return null;
        Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
    }

    void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();

    [UnityTest]
    public IEnumerator NavigationAndReplay()
    {
        if (GoogleFormConfig.IsConfigured)
            Assert.Ignore("避免測試寫入真實表單");
        yield return Load("Main");
        Click("Help");
        yield return new WaitForSeconds(0.6f);
        Click("Next");
        Click("Next");
        yield return new WaitForSeconds(0.6f);
        Click("Start");
        yield return new WaitForSeconds(0.6f);
        var input = Object.FindObjectOfType<InputField>();
        input.text = "   ";
        Click("Confirm");
        Assert.IsNotNull(Object.FindObjectOfType<Popup>());
        Click("Dismiss");
        input.text = "1234567890123";
        Assert.AreEqual(10, input.text.Length);
        input.text = " 小明 ";
        Click("Confirm");
        yield return new WaitForSeconds(0.6f);
        Assert.AreEqual("小明", GameData.PlayerName);
        Click("Hard");
        yield return new WaitForSeconds(0.7f);
        Assert.AreEqual(6, GameData.ScrambleMoves);
        var game = Object.FindObjectOfType<GameController>();
        Click("Undo");
        Assert.AreEqual(0, GameData.MoveCount);
        for (int i = 0; i < 10; i++)
            Click("R");
        Assert.IsTrue(game.rotator.IsBusy);
        Assert.IsFalse(game.CanSwipe);
        Assert.IsFalse(game.timer.Running);
        yield return new WaitForSeconds(0.4f);
        Assert.IsTrue(game.timer.Running);
        Assert.AreEqual(1, GameData.MoveCount);
        Click("Undo");
        yield return new WaitForSeconds(0.4f);
        Assert.AreEqual(2, GameData.MoveCount);
        Click("Hint");
        Click("Restart");
        Assert.AreEqual(0, GameData.HintCount);
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.IsFalse(game.timer.Running);
        Click("Hint");
        Click("Flip");
        Assert.IsFalse(game.CanSwipe);
        yield return new WaitForSeconds(0.5f);
        for (int i = 0; i < 6; i++)
        {
            if (i > 0)
                Click("Hint");
            Click(game.hintText.text.Replace("下一步：", ""));
            yield return new WaitForSeconds(0.32f);
        }
        Assert.IsTrue(CubeSolvedChecker.IsSolved(game.rotator.transform));
        Click("Hint");
        Click("Restart");
        Click("F");
        Assert.AreEqual(6, GameData.MoveCount);
        Assert.AreEqual(6, GameData.HintCount);
        Assert.IsFalse(game.timer.Running);
        yield return new WaitForSeconds(1.4f);
        Assert.AreEqual("Result", SceneManager.GetActiveScene().name);
        Click("Level");
        yield return new WaitForSeconds(0.6f);
        Click("Easy");
        yield return new WaitForSeconds(0.6f);
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.AreEqual(0, GameData.HintCount);
        Assert.AreEqual(0, GameData.ElapsedSeconds);
        Assert.AreEqual(2, GameData.ScrambleMoves);
    }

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
            yield return new WaitForSeconds(0.45f);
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
        yield return new WaitForSeconds(8);
        Assert.AreEqual(24, turns);
        Assert.IsTrue(CubeSolvedChecker.IsSolved(cube.transform));
    }
}
