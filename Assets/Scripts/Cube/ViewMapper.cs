using UnityEngine;

// 從能帶動這一層的四個面中，找出最朝向玩家的面，給出可直接滑動的起點與終點。
public static class ViewMapper
{
    public static bool HintPath(string move, Vector3 toEye, out Vector3 from, out Vector3 to)
    {
        char layer = CubeMove.FaceOf(move);
        Vector3 axis = CubeMove.TurnAxis(layer);
        Vector3 projected = toEye - Vector3.Dot(toEye, axis) * axis;
        Vector3 face = CubeMove.FaceNormal(CubeMove.FaceFromNormal(projected));
        from = to = Vector3.zero;
        // 正對轉軸時相鄰面太窄，先請玩家調整視角。
        if (Vector3.Dot(face, toEye) < 0.25f || Mathf.Abs(Vector3.Dot(face, axis)) > 0.5f)
            return false;
        Vector3 center = face * 1.525f + (CubeMove.IsSlice(layer) ? Vector3.zero : axis);
        Vector3 drag = Vector3.Cross(axis, face) * (CubeMove.IsPrime(move) ? -1 : 1);
        from = center - drag;
        to = center + drag;
        return true;
    }
}
