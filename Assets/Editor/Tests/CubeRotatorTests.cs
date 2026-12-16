using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證轉面 CubeRotator。
public class CubeRotatorTests : CubeFixture
{
    [Test]
    public void EveryMove_FourTimes_ReturnsSolved()
    {
        foreach (var m in CubeMove.AllMoves)
        {
            var r = NewCube();
            for (int i = 0; i < 4; i++)
                r.RequestMove(m, false);
            Assert.IsTrue(CubeSolvedChecker.IsSolved(r.transform), m);
            Kill(r);
        }
    }
    [Test]
    public void MoveThenInverse_ReturnsSolved()
    {
        foreach (var m in CubeMove.AllMoves)
        {
            var r = NewCube();
            r.RequestMove(m, false);
            Assert.IsFalse(CubeSolvedChecker.IsSolved(r.transform), m);
            r.RequestMove(CubeMove.Inverse(m), false);
            Assert.IsTrue(CubeSolvedChecker.IsSolved(r.transform), m);
            Kill(r);
        }
    }
    [Test]
    public void U_MovesFrontStickersToLeft()
    {
        var r = NewCube();
        r.RequestMove("U", false);
        Transform cubie = FindCubieAt(r, new Vector3(-1, 1, 0));
        Sticker s = FindStickerFacing(cubie, Vector3.left);
        Assert.AreEqual(4, s.colorId);
        Kill(r);
    }
    [Test]
    public void Sequence_ThenReverseInverse_ReturnsSolved()
    {
        var seq = new[] { "R", "U", "F'", "L", "D", "B'" };
        var r = NewCube();
        foreach (var m in seq)
            r.RequestMove(m, false);
        for (int i = seq.Length - 1; i >= 0; i--)
            r.RequestMove(CubeMove.Inverse(seq[i]), false);
        Assert.IsTrue(CubeSolvedChecker.IsSolved(r.transform));
        Kill(r);
    }
    [Test]
    public void Snap_FixesFloatDrift()
    {
        var t = new GameObject().transform;
        t.localPosition = new Vector3(0.9999f, -1.0001f, 0.0002f);
        t.localRotation = Quaternion.Euler(89.97f, 0.02f, 180.01f);
        CubeRotator.Snap(t);
        Assert.AreEqual(new Vector3(1, -1, 0), t.localPosition);
        Assert.AreEqual(0f, Quaternion.Angle(t.localRotation, Quaternion.Euler(90, 0, 180)), 0.01f);
        Object.DestroyImmediate(t.gameObject);
    }
}
