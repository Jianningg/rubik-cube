using UnityEngine;
using UnityEngine.UI;

// 首頁可分別開關音效及震動。遊戲只在玩家的轉面完成時回饋。
[RequireComponent(typeof(AudioSource))]
public class PlayFeedback : MonoBehaviour
{
    public Button soundButton, vibrationButton;
    AudioSource source;
    AudioClip turn, solved;
    LocalProfile Profile => LocalProfile.Current;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        if (!soundButton)
            return;
        soundButton.onClick.AddListener(() => {
            Profile.Sound = !Profile.Sound;
            Refresh();
            if (Profile.Sound)
                Play(false);
            else
                source.Stop();
        });
        vibrationButton.onClick.AddListener(() => {
            Profile.Vibration = !Profile.Vibration;
            Refresh();
            if (Profile.Vibration)
                Vibrate(false);
        });
        Refresh();
    }

    void Refresh()
    {
        ShowSwitch(soundButton, "音效", Profile.Sound);
        ShowSwitch(vibrationButton, "震動", Profile.Vibration);
    }

    static void ShowSwitch(Button button, string label, bool enabled)
    {
        button.image.color = enabled ? (Color)new Color32(103, 250, 211, 255) : Color.white;
        var text = button.GetComponentInChildren<Text>();
        text.color = new Color32(24, 37, 74, 255);
        text.text = label + (enabled ? "　開" : "　關");
    }

    public void OnTurn(bool completed)
    {
        if (Profile.Sound)
            Play(completed);
        if (Profile.Vibration)
            Vibrate(completed);
    }

    void Play(bool completed)
    {
        if (completed && !solved)
            solved = Chime("Solved", 0.25f, 523.25f, 659.25f, 784f, 1046.5f);
        if (!completed && !turn)
            turn = Chime("Turn", 0.085f, 440f);
        source.PlayOneShot(completed ? solved : turn, 0.35f);
    }

    // 短促的單音和過關上行和弦。每個音淡入、衰減，避免首尾爆音。
    static AudioClip Chime(string name, float duration, params float[] notes)
    {
        const int rate = 44100;
        int length = Mathf.RoundToInt(duration * rate);
        int interval = rate / 10;
        float[] samples = new float[length + (notes.Length - 1) * interval];
        for (int note = 0; note < notes.Length; note++)
        {
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float phase = 2 * Mathf.PI * notes[note] * t;
                float envelope = Mathf.Min(1, t / 0.004f) * Mathf.Pow(1 - i / (float)length, 3);
                float tone = 0.62f * Mathf.Sin(phase) + 0.15f * Mathf.Sin(phase * 2);
                samples[note * interval + i] += envelope * tone;
            }
        }
        var clip = AudioClip.Create(name, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    void OnDestroy()
    {
        if (turn)
            Destroy(turn);
        if (solved)
            Destroy(solved);
    }

    static void Vibrate(bool completed)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!SystemInfo.supportsVibration)
            return;
        try
        {
            // Android 8 以上可指定脈衝長度，連續轉面時避免長震動。
            using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
            using (var effect = new AndroidJavaClass("android.os.VibrationEffect"))
            using (var pulse = effect.CallStatic<AndroidJavaObject>("createOneShot", completed ? 70L : 18L, -1))
                vibrator.Call("vibrate", pulse);
        }
        catch (AndroidJavaException)
        {
            // 使用 Unity 內建的備援，僅在過關時發出長震動。
            if (completed)
                Handheld.Vibrate();
        }
#endif
    }
}
