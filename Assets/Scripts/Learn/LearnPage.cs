using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 先逆推公式起點，再逐步播放正向公式。與遊戲共用方塊，不記錄成績。
public class LearnPage : MonoBehaviour
{
    public CubeRotator cube;
    public CameraOrbit orbit;
    public Text title, body, formula, step;
    public Button previous, next, demo, reset, left, right;
    int page;
    bool playing;

    void Start()
    {
        previous.onClick.AddListener(() => Show(page - 1));
        next.onClick.AddListener(() => Show(page + 1));
        demo.onClick.AddListener(() => {
            if (!playing && !orbit.IsBusy)
                StartCoroutine(Play());
        });
        reset.onClick.AddListener(() => Show(page));
        left.onClick.AddListener(() => {
            if (!playing)
                orbit.TurnLeft();
        });
        right.onClick.AddListener(() => {
            if (!playing)
                orbit.TurnRight();
        });
        Show(0);
    }

    void Show(int index)
    {
        if (playing || index < 0 || index >= LessonData.Titles.Length)
            return;
        page = index;
        title.text = LessonData.Titles[page];
        body.text = LessonData.Bodies[page];
        formula.text = LessonData.Formulas[page];
        step.text = $"{page+1} / {LessonData.Titles.Length}";
        orbit.ResetView();
        cube.Restore();
        SetControls(true);
    }

    void SetControls(bool active)
    {
        demo.interactable = reset.interactable = left.interactable = right.interactable = active;
        previous.interactable = active && page > 0;
        next.interactable = active && page < LessonData.Titles.Length - 1;
    }

    IEnumerator Play()
    {
        playing = true;
        SetControls(false);
        orbit.ResetView();
        cube.Restore();
        var moves = CubeMove.ParseFormula(LessonData.Formulas[page]);
        for (int i = moves.Count - 1; i >= 0; i--)
            cube.RequestMove(CubeMove.Inverse(moves[i]), false);
        yield return new WaitForSeconds(0.35f);
        for (int i = 0; i < moves.Count; i++)
        {
            step.text = $"{i+1} / {moves.Count}    {moves[i]}";
            cube.RequestMove(moves[i], true);
            while (cube.IsBusy)
                yield return null;
            yield return new WaitForSeconds(0.3f);
        }
        step.text = "示範完成";
        playing = false;
        SetControls(true);
    }
}
