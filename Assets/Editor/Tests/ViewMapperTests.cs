using NUnit.Framework;
using UnityEngine;

// 每個方向的提示滑動都必須還原成同一個世界轉法。
public class ViewMapperTests
{
    [TestCase(4, 4, -7)]
    [TestCase(-4, -4, 7)]
    [TestCase(7, 5, 9)]
    [TestCase(-9, 8, -6)]
    public void HintSwipeIsTheRequestedTurn(float x, float y, float z)
    {
        Vector3 eye = new Vector3(x, y, z).normalized;
        foreach (var move in CubeMove.AllMoves)
        {
            Assert.IsTrue(ViewMapper.HintPath(move, eye, out var a, out var b), move);
            var normal = CubeMove.FaceNormal(CubeMove.FaceFromNormal(a));
            Assert.Greater(Vector3.Dot(normal, eye), 0.24f);
            var position = a - normal * 0.525f;
            Assert.AreEqual(move, SwipeMath.SwipeToMove(normal, position, (b - a).normalized));
        }
    }

    [Test]
    public void EdgeOnHintsWaitForAVisibleNeighbor()
    {
        Assert.IsFalse(ViewMapper.HintPath("F", Vector3.back, out _, out _));
        Assert.IsFalse(ViewMapper.HintPath("M", Vector3.right, out _, out _));
        Assert.IsTrue(ViewMapper.HintPath("E", Vector3.right, out _, out _));
    }

    [TestCase(1, 0)]
    [TestCase(0, 1)]
    [TestCase(3, -4)]
    public void FreeOrbitRotatesPastThePolesAndCompletesAFullCircle(float x, float y)
    {
        var root = new GameObject("Orbit");
        try
        {
            var orbit = root.AddComponent<CameraOrbit>();
            var cam = new GameObject("Camera").AddComponent<Camera>();
            cam.transform.SetParent(root.transform, false);
            cam.transform.localRotation = Quaternion.Euler(22, -28, 0);
            var forward = cam.transform.forward;
            var delta = new Vector2(x, y).normalized * (cam.pixelWidth * 45f / 210f);
            for (int step = 1; step <= 8; step++)
            {
                orbit.Drag(cam, delta, 0.05f);
                if (step == 4)
                    Assert.Less(Vector3.Dot(forward, cam.transform.forward), -0.999f);
            }
            Assert.Greater(Vector3.Dot(forward, cam.transform.forward), 0.999f);
        }
        finally { Object.DestroyImmediate(root); }
    }
}
