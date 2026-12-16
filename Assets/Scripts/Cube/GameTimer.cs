using UnityEngine;

// 第一步轉完後開始。結算顯示百分秒，表單沿用整數秒。
public class GameTimer : MonoBehaviour
{
    public bool Running;
    public float Elapsed;
    double start;
    public void Begin()
    {
        Running = true;
        // 取消退出後從暫停那一秒繼續，包含未滿一秒的部分。
        start = Time.timeAsDouble - Elapsed;
    }
    void Update()
    {
        if (Running)
            Elapsed = (float)(Time.timeAsDouble - start);
    }
    public void Stop()
    {
        Update();
        Running = false;
    }
    public void ResetTimer()
    {
        Running = false;
        Elapsed = 0;
    }
    public static int ToWholeSeconds(float seconds) => Mathf.FloorToInt(seconds);
    public static string FormatPrecise(float seconds) => FormatHundredths(Mathf.FloorToInt(seconds * 100));
    public static string FormatHundredths(int time) => $"{time/6000:00}:{time/100%60:00}.{time%100:00}";
    public static string Format(float seconds)
    {
        int s = ToWholeSeconds(seconds);
        return $"{s/60:00}:{s%60:00}";
    }
}
