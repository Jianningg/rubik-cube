using UnityEngine;

// 以實際的場景物件驗證轉動與貼紙位置。
public abstract class CubeFixture
{
    protected CubeRotator NewCube()
    {
        var cube = new GameObject("Cube").AddComponent<CubeRotator>();
        cube.cubies = CubeBuilder.Build(cube.transform);
        return cube;
    }
    protected void Kill(CubeRotator r) => Object.DestroyImmediate(r.gameObject);
    protected Transform FindCubieAt(CubeRotator r, Vector3 pos) => r.cubies.Find(t => t.localPosition == pos);
    protected Sticker FindStickerFacing(Transform t, Vector3 dir)
    {
        foreach (var s in t.GetComponentsInChildren<Sticker>())
            if (CubeSolvedChecker.StickerNormal(s.transform) == dir)
                return s;
        return null;
    }
}
