using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證轉面記號 CubeMove。
public class CubeMoveTests
{
    [Test]
    public void Inverse_FlipsPrime()
    {
        Assert.AreEqual("R'", CubeMove.Inverse("R"));
        Assert.AreEqual("U", CubeMove.Inverse("U'"));
    }
    [Test]
    public void AxisOf_GroupsOppositeFaces()
    {
        Assert.AreEqual(CubeMove.AxisOf("L"), CubeMove.AxisOf("R'"));
        Assert.AreNotEqual(CubeMove.AxisOf("U"), CubeMove.AxisOf("F"));
    }
    [Test]
    public void FaceFromNormal_RoundsNoisyVector()
    {
        Assert.AreEqual('F', CubeMove.FaceFromNormal(new Vector3(0.01f, -0.02f, -0.99f)));
    }
    [Test]
    public void FaceNormal_RoundTrips()
    {
        foreach (char f in "UDLRFB")
            Assert.AreEqual(f, CubeMove.FaceFromNormal(CubeMove.FaceNormal(f)));
    }
    [Test]
    public void ParseFormula_ExpandsDouble()
    {
        CollectionAssert.AreEqual(new[] { "R", "U", "U", "R'" }, CubeMove.ParseFormula("R U2 R'"));
    }
}
