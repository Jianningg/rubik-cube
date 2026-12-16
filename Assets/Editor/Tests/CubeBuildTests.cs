using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證生成方塊與判斷完成。
public class CubeBuildTests
{
    [Test]
    public void AllPartsUseThePackagedSurface()
    {
        var root = new GameObject("Cube");
        try
        {
            CubeBuilder.Build(root.transform);
            var material = Resources.Load<Material>("CubeSurface");
            Assert.AreEqual("CubeLab/CubeSurface", material.shader.name);
            Assert.IsFalse(UnityEditor.ShaderUtil.ShaderHasError(material.shader));
            var renderers = root.GetComponentsInChildren<MeshRenderer>();
            Assert.AreEqual(81, renderers.Length);
            var colors = new HashSet<Color>();
            var properties = new MaterialPropertyBlock();
            foreach (var part in renderers)
            {
                Assert.AreSame(material, part.sharedMaterial);
                part.GetPropertyBlock(properties);
                colors.Add(properties.GetColor("_Color"));
            }
            Assert.AreEqual(7, colors.Count);
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    [Test]
    public void Build_Makes27CubiesAnd54Stickers()
    {
        var root = new GameObject("Cube").transform;
        var c = CubeBuilder.Build(root);
        Assert.AreEqual(27, c.Count);
        Assert.AreEqual(54, root.GetComponentsInChildren<Sticker>().Length);
        Object.DestroyImmediate(root.gameObject);
    }
    [Test]
    public void NewCube_IsSolved()
    {
        var root = new GameObject("Cube").transform;
        CubeBuilder.Build(root);
        Assert.IsTrue(CubeSolvedChecker.IsSolved(root));
        Object.DestroyImmediate(root.gameObject);
    }
    [Test]
    public void IsSolved_FalseWhenOneFaceMixed()
    {
        var n = new[] { Vector3.up, Vector3.up };
        Assert.IsFalse(CubeSolvedChecker.IsSolved(n, new[] { 0, 1 }));
        Assert.IsTrue(CubeSolvedChecker.IsSolved(n, new[] { 2, 2 }));
    }
}
