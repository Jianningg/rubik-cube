using UnityEngine;

// 相機支架只做旋轉，換面後仍保留順逆時針。
public static class ViewMapper
{
    public static string RelativeToWorld(string relMove, Quaternion rig)
    {
        var n = rig * CubeMove.FaceNormal(CubeMove.FaceOf(relMove));
        return CubeMove.Make(CubeMove.FaceFromNormal(n), CubeMove.IsPrime(relMove));
    }
    public static string WorldToRelative(string worldMove,
                                         Quaternion rig) => RelativeToWorld(worldMove,
                                                                            Quaternion.Inverse(rig));
}
