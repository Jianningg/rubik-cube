using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證Undo 與提示。
public class MoveHistoryTests
{
    [Test]
    public void Hint_UndoesScrambleInReverse()
    {
        var h = new MoveHistory();
        h.Reset(new List<string> { "R", "U" });
        Assert.AreEqual("U'", h.NextHint());
        h.RecordPlayerMove("U'");
        Assert.AreEqual("R'", h.NextHint());
        h.RecordPlayerMove("R'");
        Assert.IsNull(h.NextHint());
    }
    [Test]
    public void Hint_AfterWrongMove_SaysUndoIt()
    {
        var h = new MoveHistory();
        h.Reset(new List<string> { "R" });
        h.RecordPlayerMove("F");
        Assert.AreEqual("F'", h.NextHint());
    }
    [Test]
    public void Undo_ReturnsInverseAndRestoresHint()
    {
        var h = new MoveHistory();
        h.Reset(new List<string> { "R", "U" });
        h.RecordPlayerMove("F");
        Assert.AreEqual("F'", h.TakeUndoMove());
        Assert.AreEqual("U'", h.NextHint());
    }
    [Test]
    public void Undo_EmptyReturnsNull()
    {
        var h = new MoveHistory();
        h.Reset(new List<string> { "R" });
        Assert.IsNull(h.TakeUndoMove());
        Assert.AreEqual("R'", h.NextHint());
    }
    [Test]
    public void FollowingHints_AlwaysEndsEmpty()
    {
        var h = new MoveHistory();
        h.Reset(new List<string> { "R", "U", "F", "L", "D", "B" });
        h.RecordPlayerMove("R");
        h.RecordPlayerMove("R");
        h.RecordPlayerMove("U'");
        int guard = 0;
        string m;
        while ((m = h.NextHint()) != null && guard++ < 50)
            h.RecordPlayerMove(m);
        Assert.IsNull(h.NextHint());
    }
}
