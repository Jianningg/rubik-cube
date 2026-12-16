using UnityEngine;
using UnityEngine.EventSystems;

// 只從非 UI 上的貼紙開始拖曳，途中若有其他操作即取消追蹤。
public class SwipeInput : MonoBehaviour
{
    public Camera cam;
    public GameController game;
    Sticker startTile;
    Vector2 start;
    int finger;

    void LateUpdate()
    {
        if (!game.CanSwipe || Input.touchCount > 1)
        {
            startTile = null;
            return;
        }
        Vector2 point = Input.mousePosition;
        if (Input.GetMouseButtonDown(0))
        {
            startTile = null;
            finger = Input.touchCount > 0 ? Input.GetTouch(0).fingerId : -1;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(finger))
                return;
            if (Physics.Raycast(cam.ScreenPointToRay(point), out RaycastHit hit))
            {
                startTile = hit.collider.GetComponent<Sticker>();
                start = point;
            }
        }
        if (!startTile)
            return;
        if (Input.touchCount > 0 &&
            (Input.GetTouch(0).fingerId != finger || Input.GetTouch(0).phase == TouchPhase.Canceled))
        {
            startTile = null;
            return;
        }
        if (!Input.GetMouseButtonUp(0))
            return;
        var tile = startTile.transform;
        startTile = null;
        Vector2 swipe = point - start;
        if (swipe.magnitude < 30)
            return;

        // 將面上的兩條軸投影到畫面，選最接近手勢的方向。
        var n = CubeSolvedChecker.StickerNormal(tile);
        var t1 = n.x == 0 ? Vector3.right : Vector3.up;
        var t2 = Vector3.Cross(n, t1);
        var p = tile.position;
        var origin = cam.WorldToScreenPoint(p);
        var drag = SwipeMath.PickWorldDrag(swipe, t1, cam.WorldToScreenPoint(p + t1) - origin, t2,
                                           cam.WorldToScreenPoint(p + t2) - origin);
        var move = SwipeMath.SwipeToMove(n, tile.parent.localPosition, drag);
        if (move != null)
            game.PlayerMove(move);
    }
}
