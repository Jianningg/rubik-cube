using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 將一層的九塊暫掛在樞紐上。動畫與瞬轉共用相同的收尾步驟。
public class CubeRotator : MonoBehaviour
{
    public float turnSeconds = 0.2f;
    public List<Transform> cubies;
    public bool IsBusy { get; private set; }
    public System.Action<string> MoveFinished;
    Transform pivot;

    public void Restore()
    {
        if (IsBusy)
            return;
        if (cubies == null || cubies.Count == 0)
            cubies = CubeBuilder.Build(transform);
        // 沿用生成時的順序還原，不受階層重新排序影響。
        for (int i = 0; i < cubies.Count; i++)
        {
            cubies[i].localPosition = new Vector3(i / 9 - 1, i / 3 % 3 - 1, i % 3 - 1);
            cubies[i].localRotation = Quaternion.identity;
        }
    }

    public bool RequestMove(string worldMove, bool animate)
    {
        if (IsBusy || System.Array.IndexOf(CubeMove.AllMoves, worldMove) < 0)
            return false;
        IsBusy = true;
        if (pivot == null)
        {
            pivot = new GameObject("Pivot").transform;
            pivot.SetParent(transform, false);
        }
        pivot.localRotation = Quaternion.identity;
        char layer = CubeMove.FaceOf(worldMove);
        var n = CubeMove.TurnAxis(layer);
        int coordinate = CubeMove.IsSlice(layer) ? 0 : 1;
        foreach (var t in cubies)
            if (Mathf.RoundToInt(Vector3.Dot(t.localPosition, n)) == coordinate)
                t.SetParent(pivot, true);
        var end = Quaternion.AngleAxis(CubeMove.IsPrime(worldMove) ? -90 : 90, n);
        if (animate)
            StartCoroutine(Animate(worldMove, end));
        else
            Finish(worldMove, end);
        return true;
    }

    IEnumerator Animate(string move, Quaternion end)
    {
        for (float elapsed = 0; elapsed < turnSeconds; elapsed += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0, 1, elapsed / turnSeconds);
            pivot.localRotation = Quaternion.Slerp(Quaternion.identity, end, t);
            yield return null;
        }
        Finish(move, end);
    }

    void Finish(string move, Quaternion end)
    {
        pivot.localRotation = end;
        while (pivot.childCount > 0)
        {
            var t = pivot.GetChild(0);
            t.SetParent(transform, true);
            Snap(t);
        }
        IsBusy = false;
        MoveFinished?.Invoke(move);
    }

    public static void Snap(Transform t)
    {
        var p = t.localPosition;
        t.localPosition = new Vector3(Mathf.Round(p.x), Mathf.Round(p.y), Mathf.Round(p.z));
        // 用正前和正上兩個方向重建旋轉，避免歐拉角的萬向鎖。
        var f = CubeMove.FaceFromNormal(t.localRotation * Vector3.forward);
        var u = CubeMove.FaceFromNormal(t.localRotation * Vector3.up);
        t.localRotation = Quaternion.LookRotation(CubeMove.FaceNormal(f), CubeMove.FaceNormal(u));
    }
}
