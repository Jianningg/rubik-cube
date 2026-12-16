using System.Collections.Generic;
using UnityEngine;

// 建立三階方塊。只在外露面貼色片，以貼紙的碰撞盒接收滑動。
public static class CubeBuilder
{
    static readonly Color32[] Colors = { new Color32(252, 252, 255, 255), new Color32(255, 211, 39, 255),
                                         new Color32(255, 117, 22, 255),  new Color32(242, 48, 70, 255),
                                         new Color32(12, 208, 138, 255),  new Color32(38, 127, 255, 255),
                                         new Color32(23, 27, 44, 255) };

    static Transform Part(Transform parent, string name, Vector3 pos, Vector3 size, int id, Material surface)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = pos;
        part.transform.localScale = size;
        // 所有小塊共用隨安裝包帶入的材質，顏色由各自的屬性區塊指定。
        var renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = surface;
        var properties = new MaterialPropertyBlock();
        properties.SetColor("_Color", Colors[id]);
        renderer.SetPropertyBlock(properties);
        return part.transform;
    }

    public static List<Transform> Build(Transform root)
    {
        var surface = Resources.Load<Material>("CubeSurface");
        if (!surface || !surface.shader || !surface.shader.isSupported)
            throw new System.InvalidOperationException("無法載入方塊材質 CubeSurface");
        var result = new List<Transform>();
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                {
                    var p = new Vector3(x, y, z);
                    var cubie = Part(root, $"Cubie_{x}_{y}_{z}", p, Vector3.one * 0.95f, 6, surface);
                    cubie.GetComponent<BoxCollider>().enabled = false;
                    result.Add(cubie);
                    for (int i = 0; i < 6; i++)
                    {
                        char face = CubeMove.Faces[i];
                        Vector3 n = CubeMove.FaceNormal(face);
                        if (Vector3.Dot(p, n) != 1)
                            continue;
                        var tile =
                            Part(cubie, "Sticker_" + face, n * 0.5f, new Vector3(0.85f, 0.85f, 0.05f), i, surface);
                        tile.localRotation = Quaternion.FromToRotation(Vector3.forward, n);
                        tile.gameObject.AddComponent<Sticker>().colorId = i;
                    }
                }
        return result;
    }
}
