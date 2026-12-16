using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證打亂 CubeScrambler。
public class ScramblerTests : CubeFixture
{
    [Test]
    public void RegularPuzzlesKeepOuterFaceScrambles()
    {
        foreach (string move in CubeScrambler.Generate(1000, new System.Random(3)))
            Assert.IsTrue(CubeMove.Faces.Contains(move[0].ToString()));
    }

    [Test]
    public void NewPuzzleSkipsTheSameSequence()
    {
        var cube = NewCube();
        try
        {
            var previous = CubeScrambler.Generate(2, new System.Random(17));
            var next = CubeScrambler.ScrambleCube(cube, 2, new System.Random(17), previous);
            CollectionAssert.AreNotEqual(previous, next);
        }
        finally
        {
            Kill(cube);
        }
    }

    [Test]
    public void Generate_HasRequestedLength()
    {
        foreach (int n in new[] { 2, 4, 6 })
            Assert.AreEqual(n, CubeScrambler.Generate(n, new System.Random(1)).Count);
    }
    [Test]
    public void Generate_AdjacentMovesDifferentAxis()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            var s = CubeScrambler.Generate(6, new System.Random(seed));
            for (int i = 1; i < s.Count; i++)
                Assert.AreNotEqual(CubeMove.AxisOf(s[i - 1]), CubeMove.AxisOf(s[i]));
        }
    }
    [Test]
    public void ScrambleCube_NeverSolved()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var r = NewCube();
            CubeScrambler.ScrambleCube(r, 2, new System.Random(seed));
            Assert.IsFalse(CubeSolvedChecker.IsSolved(r.transform));
            Kill(r);
        }
    }
}
