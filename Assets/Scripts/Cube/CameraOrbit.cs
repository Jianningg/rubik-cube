using System.Collections;
using UnityEngine;

// 相機跟著支架轉動，世界面的定義保持固定。
public class CameraOrbit : MonoBehaviour
{
    public float turnSeconds = 0.3f;
    public bool IsBusy { get; private set; }
    int yawIndex;
    bool flipped;
    public Quaternion TargetRotation =>
        Quaternion.Euler(0, 90 * yawIndex, 0) *
        (flipped ? Quaternion.AngleAxis(180, Vector3.forward) : Quaternion.identity);

    public void TurnLeft() => Turn(1);
    public void TurnRight() => Turn(-1);
    public void Flip() => Turn(0);
    void Turn(int steps)
    {
        if (IsBusy)
            return;
        if (steps == 0)
            flipped = !flipped;
        else
            yawIndex = (yawIndex + (flipped ? -steps : steps) + 4) % 4;
        StartCoroutine(Orbit());
    }
    IEnumerator Orbit()
    {
        IsBusy = true;
        var from = transform.rotation;
        var to = TargetRotation;
        for (float t = 0; t < turnSeconds; t += Time.deltaTime)
        {
            transform.rotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0, 1, t / turnSeconds));
            yield return null;
        }
        transform.rotation = to;
        IsBusy = false;
    }
    public void ResetView()
    {
        StopAllCoroutines();
        IsBusy = false;
        yawIndex = 0;
        flipped = false;
        transform.rotation = Quaternion.identity;
    }
}
