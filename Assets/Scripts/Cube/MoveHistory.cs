using System.Collections.Generic;

// 玩家紀錄用於復原，回家路徑另含打亂步驟。
public class MoveHistory
{
    readonly Stack<string> player = new Stack<string>();
    readonly Stack<string> path = new Stack<string>();
    public void Reset(List<string> scramble)
    {
        player.Clear();
        path.Clear();
        foreach (var move in scramble)
            path.Push(move);
    }
    void Apply(string move)
    {
        if (move == NextHint())
            path.Pop();
        else
            path.Push(move);
    }
    public void RecordPlayerMove(string worldMove)
    {
        player.Push(worldMove);
        Apply(worldMove);
    }
    public string TakeUndoMove()
    {
        if (player.Count == 0)
            return null;
        var move = CubeMove.Inverse(player.Pop());
        Apply(move);
        return move;
    }
    public string NextHint() => path.Count == 0 ? null : CubeMove.Inverse(path.Peek());
}
