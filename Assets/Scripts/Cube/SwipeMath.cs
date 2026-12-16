using UnityEngine;

// 從貼紙所在位置及手指方向，推算被拖曳的外層。
public static class SwipeMath
{
    public static string SwipeToMove(Vector3 faceNormal, Vector3 cubiePos, Vector3 worldDrag)
    {
        var axis = Vector3.Cross(faceNormal, worldDrag);
        int layer = Mathf.RoundToInt(Vector3.Dot(cubiePos, axis));
        if (layer == 0)
            return null;
        return CubeMove.Make(CubeMove.FaceFromNormal(axis * layer), layer < 0);
    }

    public static Vector3 PickWorldDrag(Vector2 swipe, Vector3 t1, Vector2 screenT1, Vector3 t2,
                                        Vector2 screenT2)
    {
        float a = Vector2.Dot(swipe, screenT1.normalized);
        float b = Vector2.Dot(swipe, screenT2.normalized);
        return Mathf.Abs(a) > Mathf.Abs(b) ? t1 * Mathf.Sign(a) : t2 * Mathf.Sign(b);
    }
}
