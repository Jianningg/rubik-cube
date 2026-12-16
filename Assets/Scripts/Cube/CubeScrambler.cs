using System.Collections.Generic;
using System.Linq;

// 隨機挑選不同軸的相鄰步驟，保留實際採用的打亂順序。
public static class CubeScrambler
{
    public static List<string> Generate(int count, System.Random rng)
    {
        var moves = new List<string>();
        int previous = -1;
        while (moves.Count < count)
        {
            // 保留原先的關卡難度與打亂分布，中層由玩家自由操作。
            string move = CubeMove.OuterMoves[rng.Next(CubeMove.OuterMoves.Length)];
            if (CubeMove.AxisOf(move) == previous)
                continue;
            moves.Add(move);
            previous = CubeMove.AxisOf(move);
        }
        return moves;
    }

    public static List<string> ScrambleCube(CubeRotator rotator, int count, System.Random rng,
                                            List<string> previous = null)
    {
        if (count < 1)
            throw new System.ArgumentOutOfRangeException(nameof(count));
        if (rotator.IsBusy)
            throw new System.InvalidOperationException("請等方塊停止轉動");
        while (true)
        {
            var moves = Generate(count, rng);
            // 換新題時，避免短關卡剛好又抽到上一組。
            if (previous != null && moves.SequenceEqual(previous))
                continue;
            foreach (var move in moves)
                rotator.RequestMove(move, false);
            if (!CubeSolvedChecker.IsSolved(rotator.transform))
                return moves;
            for (int i = count - 1; i >= 0; i--)
                rotator.RequestMove(CubeMove.Inverse(moves[i]), false);
        }
    }
}
