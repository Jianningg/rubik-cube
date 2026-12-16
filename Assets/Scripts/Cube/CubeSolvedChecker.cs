using UnityEngine;

// 以貼紙相對於小方塊的位置判定朝向，逐面比對顏色。
public static class CubeSolvedChecker
{
    public static Vector3 StickerNormal(Transform sticker)
    {
        var n = sticker.position - sticker.parent.position;
        return CubeMove.FaceNormal(CubeMove.FaceFromNormal(n));
    }

    public static bool IsSolved(Vector3[] normals, int[] colorIds)
    {
        if (normals.Length == 0 || normals.Length != colorIds.Length)
            return false;
        int[] colors = { -1, -1, -1, -1, -1, -1 };
        for (int i = 0; i < normals.Length; i++)
        {
            int index = CubeMove.Faces.IndexOf(CubeMove.FaceFromNormal(normals[i]));
            if (colors[index] != -1 && colors[index] != colorIds[i])
                return false;
            colors[index] = colorIds[i];
        }
        return true;
    }

    public static bool IsSolved(Transform root)
    {
        var tiles = root.GetComponentsInChildren<Sticker>();
        if (tiles.Length != 54)
            return false;
        var normals = new Vector3[54];
        var colors = new int[54];
        for (int i = 0; i < 54; i++)
        {
            normals[i] = StickerNormal(tiles[i].transform);
            colors[i] = tiles[i].colorId;
        }
        return IsSolved(normals, colors);
    }
}
