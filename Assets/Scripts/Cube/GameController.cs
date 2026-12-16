using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// 集中管理輸入、回合狀態、提示和結算。
public class GameController : MonoBehaviour
{
    public CubeRotator rotator;
    public CameraOrbit orbit;
    public Transform movePanel;
    public Button leftButton, rightButton, flipButton, restartButton, undoButton, hintButton;
    public Text statusText, moveText, timeText, hintText, levelText;
    public GameTimer timer;
    enum State
    {
        Scrambling,
        Playing,
        Solved
    }
    State state;
    readonly MoveHistory history = new MoveHistory();
    readonly System.Random rng = new System.Random();
    public bool CanSwipe => state == State.Playing && !rotator.IsBusy && !orbit.IsBusy;

    void Start()
    {
        foreach (var button in movePanel.GetComponentsInChildren<Button>())
        {
            string relative = button.name;
            button.onClick.AddListener(
                () => PlayerMove(ViewMapper.RelativeToWorld(relative, orbit.TargetRotation)));
        }
        leftButton.onClick.AddListener(() => View(orbit.TurnLeft));
        rightButton.onClick.AddListener(() => View(orbit.TurnRight));
        flipButton.onClick.AddListener(() => View(orbit.Flip));
        restartButton.onClick.AddListener(() => {
            if (CanSwipe)
                Restart();
        });
        undoButton.onClick.AddListener(Undo);
        hintButton.onClick.AddListener(Hint);
        rotator.MoveFinished += Finished;
        Restart();
    }

    void Restart()
    {
        state = State.Scrambling;
        orbit.ResetView();
        rotator.Restore();
        GameData.ResetRound();
        timer.ResetTimer();
        history.Reset(CubeScrambler.ScrambleCube(rotator, GameData.ScrambleMoves, rng));
        levelText.text = GameData.Level;
        moveText.text = "0";
        timeText.text = "00:00";
        statusText.text = "滑動色塊或按下方按鈕";
        hintText.text = "";
        state = State.Playing;
    }

    void View(System.Action turn)
    {
        if (!CanSwipe)
            return;
        turn();
        // 提示留在畫面時也要跟著視角更新。
        if (hintText.text != "")
            ShowHint();
    }

    public void PlayerMove(string worldMove)
    {
        if (!CanSwipe || !rotator.RequestMove(worldMove, true))
            return;
        history.RecordPlayerMove(worldMove);
        ClearHint();
    }

    void Undo()
    {
        if (!CanSwipe)
            return;
        string move = history.TakeUndoMove();
        if (move == null)
            return;
        rotator.RequestMove(move, true);
        ClearHint();
    }

    void Hint()
    {
        if (!CanSwipe || history.NextHint() == null)
            return;
        GameData.HintCount++;
        ShowHint();
    }
    void ShowHint()
    {
        statusText.text = "";
        hintText.text = "下一步：" + ViewMapper.WorldToRelative(history.NextHint(), orbit.TargetRotation);
    }
    void ClearHint()
    {
        statusText.text = "";
        hintText.text = "";
    }

    void Update()
    {
        if (timer.Running)
            timeText.text = GameTimer.Format(timer.Elapsed);
    }

    void Finished(string move)
    {
        if (state != State.Playing)
            return;
        if (!timer.Running)
            timer.Begin();
        GameData.MoveCount++;
        moveText.text = GameData.MoveCount.ToString();
        if (!CubeSolvedChecker.IsSolved(rotator.transform))
            return;
        state = State.Solved;
        timer.Stop();
        GameData.ElapsedSeconds = timer.Elapsed;
        timeText.text = GameTimer.Format(timer.Elapsed);
        statusText.text = "完成！";
        StartCoroutine(ShowResult());
    }

    IEnumerator ShowResult()
    {
        yield return new WaitForSeconds(1);
        SceneLoader.Load("Result");
    }
}
