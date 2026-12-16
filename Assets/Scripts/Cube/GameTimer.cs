using UnityEngine;

// 第一步轉完後開始，以同一個整數秒數顯示及上傳。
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
    public static string Format(float seconds)
    {
        int s = ToWholeSeconds(seconds);
        return $"{s/60:00}:{s%60:00}";
    }
}
