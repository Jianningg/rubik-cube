using UnityEngine;
using UnityEngine.EventSystems;

// 起手位置決定整段手勢。從空白處拖過方塊也只會移動視角。
public class SwipeInput : MonoBehaviour
{
    public Camera cam;
    public CameraOrbit orbit;
    public GameController game;
    public LearnPage lesson;
    enum Gesture { None, Look, Slice }
    Gesture gesture;
    Sticker startTile;
    Vector2 start, last, tapPoint;
    float tapTime = -1, pressTime;
    bool dragged;
    int finger;

    bool Available => game ? game.CanSwipe : lesson && !lesson.Playing;

    void LateUpdate()
    {
        if (!Available || Input.touchCount > 1)
        {
            Cancel();
            return;
        }

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
                Begin(touch.position, touch.fingerId);
            else if (finger != touch.fingerId || touch.phase == TouchPhase.Canceled)
                Cancel();
            else if (touch.phase == TouchPhase.Ended)
                End(touch.position);
            else
                Move(touch.position);
        }
        else if (Input.GetMouseButtonDown(0))
            Begin(Input.mousePosition, -1);
        else if (Input.GetMouseButtonUp(0))
            End(Input.mousePosition);
        else if (Input.GetMouseButton(0))
            Move(Input.mousePosition);
        else if (gesture == Gesture.None)
            orbit.Coast(cam, Time.unscaledDeltaTime);
        else
            Cancel();
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused)
            Cancel();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused)
            Cancel();
    }

    void Cancel()
    {
        gesture = Gesture.None;
        tapTime = -1;
        orbit.StopMotion();
    }

    public void Begin(Vector2 point, int pointer)
    {
        gesture = Gesture.None;
        orbit.StopMotion();
        if (!Available || (EventSystem.current && EventSystem.current.IsPointerOverGameObject(pointer)))
        {
            tapTime = -1;
            return;
        }
        finger = pointer;
        start = last = point;
        pressTime = Time.unscaledTime;
        dragged = false;
        if (Physics.Raycast(cam.ScreenPointToRay(point), out RaycastHit hit))
        {
            tapTime = -1;
            startTile = hit.collider.GetComponent<Sticker>();
            if (game && startTile)
                gesture = Gesture.Slice;
        }
        else
            gesture = Gesture.Look;
    }

    public void Move(Vector2 point)
    {
        if (gesture != Gesture.Look || !Available)
            return;
        if (!dragged && Vector2.Distance(point, start) < cam.pixelWidth * 0.009f)
            return;
        dragged = true;
        tapTime = -1;
        orbit.Drag(cam, point - last, Time.unscaledDeltaTime);
        last = point;
    }

    public void End(Vector2 point)
    {
        if (!Available)
        {
            Cancel();
            return;
        }
        if (gesture == Gesture.Look)
        {
            Move(point);
            if (!dragged && Time.unscaledTime - pressTime < 0.28f)
            {
                if (Time.unscaledTime - tapTime < 0.34f && Vector2.Distance(point, tapPoint) < cam.pixelWidth * 0.08f)
                {
                    orbit.ResetView();
                    tapTime = -1;
                }
                else
                {
                    tapPoint = point;
                    tapTime = Time.unscaledTime;
                }
            }
        }
        else if (gesture == Gesture.Slice && startTile && Vector2.Distance(point, start) >= cam.pixelWidth * 0.028f)
            Turn(startTile.transform, point - start);
        gesture = Gesture.None;
    }

    void Turn(Transform tile, Vector2 swipe)
    {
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
