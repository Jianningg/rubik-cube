using UnityEngine;

// 設定依裝置保存。紀錄用暱稱和關卡做索引，兩項最佳成績可來自不同局。
public class LocalProfile
{
    public static LocalProfile Current = new LocalProfile("CubeLab.v1.");
    readonly string prefix;

    public LocalProfile(string prefix) => this.prefix = prefix;

    public bool Sound
    {
        get => PlayerPrefs.GetInt(prefix + "Sound", 1) == 1;
        set => SetSwitch("Sound", value);
    }

    public bool Vibration
    {
        get => PlayerPrefs.GetInt(prefix + "Vibration", 0) == 1;
        set => SetSwitch("Vibration", value);
    }

    void SetSwitch(string key, bool enabled)
    {
        PlayerPrefs.SetInt(prefix + key, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    string RecordKey(string player, string level) =>
        prefix + Hash128.Compute(player.Trim() + "|" + level).ToString();

    public void Record(string player, string level, int moves, float seconds)
    {
        if (string.IsNullOrWhiteSpace(player) || moves <= 0 || seconds < 0)
            return;
        string key = RecordKey(player, level);
        int fastest = PlayerPrefs.GetInt(key + ".time", int.MaxValue);
        int fewest = PlayerPrefs.GetInt(key + ".moves", int.MaxValue);
        int time = Mathf.FloorToInt(seconds * 100);
        if (moves >= fewest && time >= fastest)
            return;
        PlayerPrefs.SetInt(key + ".time", Mathf.Min(fastest, time));
        PlayerPrefs.SetInt(key + ".moves", Mathf.Min(fewest, moves));
        PlayerPrefs.Save();
    }

    public string Best(string player, string level)
    {
        if (string.IsNullOrWhiteSpace(player))
            return "尚無紀錄";
        string key = RecordKey(player, level);
        int moves = PlayerPrefs.GetInt(key + ".moves", 0);
        int time = PlayerPrefs.GetInt(key + ".time", -1);
        if (moves <= 0 || time < 0)
            return "尚無紀錄";
        return $"最快 {GameTimer.FormatHundredths(time)}　最少 {moves} 步";
    }
}
