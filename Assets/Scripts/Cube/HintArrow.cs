using UnityEngine;
using UnityEngine.UI;

// 直接把世界座標的轉動提示投影在貼紙上。箭頭只負責顯示，不攔截觸控。
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CanvasRenderer))]
public class HintArrow : MaskableGraphic
{
    public Camera cam;
    public Text caption;
    public string Move { get; private set; }
    Vector2 start, end;
    bool visible;

    public void Show(string move)
    {
        Move = move;
        Refresh();
    }

    void LateUpdate()
    {
        if (Move != null)
            Refresh();
    }

    void Refresh()
    {
        bool wasVisible = visible;
        visible = Move != null;
        if (visible)
        {
            if (ViewMapper.HintPath(Move, -cam.transform.forward, out Vector3 a, out Vector3 b))
            {
                // 正交相機下，畫布本地座標的 x、y 就是貼紙投影。
                Vector2 nextStart = rectTransform.InverseTransformPoint(a);
                Vector2 nextEnd = rectTransform.InverseTransformPoint(b);
                if (wasVisible && start == nextStart && end == nextEnd)
                    return;
                start = nextStart;
                end = nextEnd;
                caption.text = "沿著箭頭滑動色塊";
            }
            else
            {
                visible = false;
                caption.text = "拖曳空白處，讓提示的那一面露出來";
            }
        }
        else
            caption.text = "";
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (!visible)
            return;
        Vector2 dir = (end - start).normalized;
        Vector2 side = new Vector2(-dir.y, dir.x);
        Draw(mesh, dir, side, 8, new Color32(19, 30, 60, 255));
        Draw(mesh, dir, side, 0, Color.white);
    }

    void Draw(VertexHelper mesh, Vector2 dir, Vector2 side, float border, Color32 tint)
    {
        float head = Mathf.Min(64f, Vector2.Distance(start, end) * 0.35f);
        Vector2 tip = end + dir * (border * 1.7f);
        Vector2 neck = end - dir * (head + border);
        Vector2 wings = side * (head * 0.62f + border * 1.7f);
        Vector2 width = side * (13 + border);
        Vector2 tail = start - dir * border;
        int i = mesh.currentVertCount;
        mesh.AddVert(tail - width, tint, Vector2.zero);
        mesh.AddVert(tail + width, tint, Vector2.zero);
        mesh.AddVert(neck + width, tint, Vector2.zero);
        mesh.AddVert(neck - width, tint, Vector2.zero);
        mesh.AddVert(neck + wings, tint, Vector2.zero);
        mesh.AddVert(tip, tint, Vector2.zero);
        mesh.AddVert(neck - wings, tint, Vector2.zero);
        mesh.AddTriangle(i, i + 1, i + 2);
        mesh.AddTriangle(i, i + 2, i + 3);
        mesh.AddTriangle(i + 4, i + 5, i + 6);
    }
}
