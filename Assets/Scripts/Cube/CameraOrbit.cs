using UnityEngine;

// 在相機的螢幕平面定義旋轉軸。繞方塊中心轉動支架，保留方塊世界座標。
public class CameraOrbit : MonoBehaviour
{
    Vector2 velocity;

    public void ResetView()
    {
        StopMotion();
        transform.localRotation = Quaternion.identity;
    }

    public void StopMotion() => velocity = Vector2.zero;

    public void Drag(Camera cam, Vector2 delta, float seconds)
    {
        Vector2 degrees = delta * (210f / cam.pixelWidth);
        Rotate(cam, degrees);
        if (seconds > 0)
        {
            var speed = Vector2.ClampMagnitude(degrees / seconds, 300f);
            velocity = Vector2.Lerp(velocity, speed, 1 - Mathf.Exp(-30f * seconds));
        }
    }

    public void Coast(Camera cam, float seconds)
    {
        if (velocity.sqrMagnitude < 1)
            return;
        // 放手後短暫滑行，指尖碰到畫面時可隨時煞停。
        float decay = Mathf.Exp(-11f * seconds);
        Rotate(cam, velocity * ((1 - decay) / 11f));
        velocity *= decay;
    }

    void Rotate(Camera cam, Vector2 degrees)
    {
        if (degrees.sqrMagnitude < 0.000001f)
            return;
        Vector3 axis = cam.transform.up * degrees.x - cam.transform.right * degrees.y;
        transform.rotation = Quaternion.AngleAxis(degrees.magnitude, axis) * transform.rotation;
    }
}
