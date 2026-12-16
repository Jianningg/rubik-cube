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
    public Button homeButton, levelButton, continueButton, confirmButton;
    public GameObject dialog;
    public Text question, warning, confirmLabel;
    enum Pending { None, Home, Level, Restart }
    Pending pending;
    enum State
    {
        Scrambling,
        Playing,
        Solved,
        Leaving
    }
    State state;
    readonly MoveHistory history = new MoveHistory();
    readonly System.Random rng = new System.Random();
    bool Busy => rotator.IsBusy || orbit.IsBusy;
    public bool CanSwipe => state == State.Playing && pending == Pending.None && !Busy;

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
        restartButton.onClick.AddListener(() => Ask(Pending.Restart));
        homeButton.onClick.AddListener(() => Ask(Pending.Home));
        levelButton.onClick.AddListener(() => Ask(Pending.Level));
        continueButton.onClick.AddListener(ContinueGame);
        confirmButton.onClick.AddListener(Confirm);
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
        if (Input.GetKeyDown(KeyCode.Escape))
            Back();
        // 等這一步計完分再顯示對話框。若已還原，直接結算。
        if (state == State.Playing && pending != Pending.None && !dialog.activeSelf && !Busy)
            ShowDialog();
        if (timer.Running)
            timeText.text = GameTimer.Format(timer.Elapsed);
    }

    // Android 返回鍵和編輯器 Esc 共用，第二次返回只取消對話框。
    public void Back()
    {
        if (pending == Pending.None)
            Ask(Pending.Level);
        else
            ContinueGame();
    }

    void Ask(Pending action)
    {
        if (state != State.Playing || pending != Pending.None)
            return;
        pending = action;
        if (!Busy)
            ShowDialog();
    }

    void ShowDialog()
    {
        timer.Stop();
        timeText.text = GameTimer.Format(timer.Elapsed);
        bool restart = pending == Pending.Restart;
        string title = pending == Pending.Home ? "回首頁" : pending == Pending.Level ? "回關卡" : "重來";
        question.text = $"確定要{title}嗎？";
        warning.text = restart ? $"本局進度將清除，重新打亂 {GameData.ScrambleMoves} 步。"
                               : "本局進度將清除，不會上傳成績。";
        confirmLabel.text = title;
        dialog.SetActive(true);
    }

    void ContinueGame()
    {
        if (state != State.Playing || pending == Pending.None)
            return;
        pending = Pending.None;
        if (!dialog.activeSelf)
            return;
        dialog.SetActive(false);
        if (GameData.MoveCount > 0)
            timer.Begin();
    }

    void Confirm()
    {
        if (!dialog.activeSelf || state != State.Playing)
            return;
        if (pending == Pending.Restart)
        {
            pending = Pending.None;
            dialog.SetActive(false);
            Restart();
        }
        else if (SceneLoader.TryLoad(pending == Pending.Home ? "Main" : "Level"))
        {
            state = State.Leaving;
            GameData.ResetRound();
        }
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
