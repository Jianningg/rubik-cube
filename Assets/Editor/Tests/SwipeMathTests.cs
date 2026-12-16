using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證手指滑動轉面。
public class SwipeMathTests
{
    static readonly Vector3 Front = new Vector3(0, 0, -1);
    [Test]
    public void FrontRightColumn_Up_IsR()
    {
        Assert.AreEqual("R", SwipeMath.SwipeToMove(Front, new Vector3(1, 0, -1), Vector3.up));
    }
    [Test]
    public void FrontLeftColumn_Up_IsLPrime()
    {
        Assert.AreEqual("L'", SwipeMath.SwipeToMove(Front, new Vector3(-1, 1, -1), Vector3.up));
    }
    [Test]
    public void FrontTopRow_Right_IsUPrime()
    {
        Assert.AreEqual("U'", SwipeMath.SwipeToMove(Front, new Vector3(0, 1, -1), Vector3.right));
    }
    [Test]
    public void TopFrontRow_Right_IsF()
    {
        Assert.AreEqual("F", SwipeMath.SwipeToMove(Vector3.up, new Vector3(0, 1, -1), Vector3.right));
    }
    [Test]
    public void MiddleColumnAndRow_FollowDrag()
    {
        Assert.AreEqual("M'", SwipeMath.SwipeToMove(Front, Front, Vector3.up));
        Assert.AreEqual("M", SwipeMath.SwipeToMove(Front, Front + Vector3.up, Vector3.down));
        Assert.AreEqual("E", SwipeMath.SwipeToMove(Front, Front, Vector3.right));
        Assert.AreEqual("E'", SwipeMath.SwipeToMove(Front, Front + Vector3.right, Vector3.left));
        Assert.AreEqual("S", SwipeMath.SwipeToMove(Vector3.up, Vector3.up, Vector3.right));
        Assert.AreEqual("S'", SwipeMath.SwipeToMove(Vector3.right, Vector3.right, Vector3.up));
        Assert.IsNull(SwipeMath.SwipeToMove(Front, Front, Vector3.zero));
    }
    [Test]
    public void PickWorldDrag_ChoosesCloserAxis()
    {
        Assert.AreEqual(Vector3.up,
                        SwipeMath.PickWorldDrag(new Vector2(5, 100), Vector3.right, new Vector2(50, 0),
                                                Vector3.up, new Vector2(0, 40)));
        Assert.AreEqual(Vector3.down,
                        SwipeMath.PickWorldDrag(new Vector2(0, -80), Vector3.right, new Vector2(50, 0),
                                                Vector3.up, new Vector2(0, 40)));
    }
}
