using NUnit.Framework;
using UnityEngine;

// 各難度重複使用同一個方塊，檢查打亂、誤轉、復原、提示和對齊。
public class RoundTests : CubeFixture
{
    [TestCase(2)]
    [TestCase(4)]
    [TestCase(6)]
    [TestCase(99)]
    public void HintsRestoreAfterMixedMoves(int count)
    {
        var cube = NewCube();
        var history = new MoveHistory();
        var random = new System.Random(20261216);
        try
        {
            for (int round = 0; round < (count == 99 ? 3 : 50); round++)
            {
                cube.Restore();
                Assert.IsTrue(CubeSolvedChecker.IsSolved(cube.transform));
                history.Reset(CubeScrambler.ScrambleCube(cube, count, random));
                Assert.IsFalse(CubeSolvedChecker.IsSolved(cube.transform));
                foreach (string m in new[] { "R", "F'", "D", "L'" })
                {
                    cube.RequestMove(m, false);
                    history.RecordPlayerMove(m);
                }
                cube.RequestMove(history.TakeUndoMove(), false);
                for (int i = 0; i < count + 4 && history.NextHint() != null; i++)
                {
                    var move = history.NextHint();
                    cube.RequestMove(move, false);
                    history.RecordPlayerMove(move);
                }
                Assert.IsNull(history.NextHint());
                Assert.IsTrue(CubeSolvedChecker.IsSolved(cube.transform));
                var positions = new System.Collections.Generic.HashSet<Vector3>();
                foreach (var t in cube.cubies)
                    Assert.IsTrue(positions.Add(t.localPosition), "兩塊重疊");
            }
        }
        finally
        {
            Kill(cube);
        }
    }
}
