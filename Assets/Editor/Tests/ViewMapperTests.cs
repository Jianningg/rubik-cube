using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證視角與換算 ViewMapper、CameraOrbit。
public class ViewMapperTests
{
    [Test]
    public void Identity_MapsSame()
    {
        foreach (var m in CubeMove.AllMoves)
            Assert.AreEqual(m, ViewMapper.RelativeToWorld(m, Quaternion.identity));
    }
    [Test]
    public void Yaw90_FrontIsLeft()
    {
        Assert.AreEqual("L'", ViewMapper.RelativeToWorld("F'", Quaternion.Euler(0, 90, 0)));
        Assert.AreEqual("U", ViewMapper.RelativeToWorld("U", Quaternion.Euler(0, 90, 0)));
    }
    [Test]
    public void Flip_SwapsUpDownAndLeftRight()
    {
        var q = Quaternion.AngleAxis(180, Vector3.forward);
        Assert.AreEqual("D", ViewMapper.RelativeToWorld("U", q));
        Assert.AreEqual("L'", ViewMapper.RelativeToWorld("R'", q));
        Assert.AreEqual("F", ViewMapper.RelativeToWorld("F", q));
    }
    [Test]
    public void WorldToRelative_IsInverse()
    {
        var q = Quaternion.Euler(0, 270, 0) * Quaternion.AngleAxis(180, Vector3.forward);
        foreach (var m in CubeMove.AllMoves)
            Assert.AreEqual(m, ViewMapper.WorldToRelative(ViewMapper.RelativeToWorld(m, q), q));
    }
}
