using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// 自訂步數只在真正開始時記住，取消不改變上一局的設定。
public class LevelPage : MonoBehaviour
{
    public const int MinSteps = 2, MaxSteps = 99;
    static int lastSteps = 10;
    public Button easyButton, mediumButton, hardButton, learnButton, customButton;
    public GameObject customDialog;
    public InputField steps;
    public Button minus, plus, playCustom, cancelCustom;
    public Text feedback;
    public Text easyBest, mediumBest, hardBest;

    void Start()
    {
        var profile = LocalProfile.Current;
        easyBest.text = profile.Best(GameData.PlayerName, "簡易");
        mediumBest.text = profile.Best(GameData.PlayerName, "中等");
        hardBest.text = profile.Best(GameData.PlayerName, "困難");
        easyButton.onClick.AddListener(() => Play("簡易", 2));
        mediumButton.onClick.AddListener(() => Play("中等", 4));
        hardButton.onClick.AddListener(() => Play("困難", 6));
        learnButton.onClick.AddListener(() => SceneLoader.Load("Learn"));
        customButton.onClick.AddListener(OpenCustom);
        steps.onValueChanged.AddListener(_ => ValidateSteps());
        minus.onClick.AddListener(() => Adjust(-1));
        plus.onClick.AddListener(() => Adjust(1));
        playCustom.onClick.AddListener(StartCustom);
        cancelCustom.onClick.AddListener(() => customDialog.SetActive(false));
    }

    void Update()
    {
        if (customDialog.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            customDialog.SetActive(false);
    }

    void OpenCustom()
    {
        customDialog.SetActive(true);
        steps.text = lastSteps.ToString();
        ValidateSteps();
    }

    bool ReadSteps(out int count)
    {
        return int.TryParse(steps.text, NumberStyles.None, CultureInfo.InvariantCulture, out count)
               && count >= MinSteps && count <= MaxSteps;
    }

    void ValidateSteps()
    {
        bool valid = ReadSteps(out int count);
        playCustom.interactable = valid;
        minus.interactable = valid && count > MinSteps;
        plus.interactable = valid && count < MaxSteps;
        feedback.text = valid ? LocalProfile.Current.Best(GameData.PlayerName, $"自訂 {count} 步")
                              : $"請輸入 {MinSteps}～{MaxSteps} 的整數";
        feedback.color = valid ? new Color32(65, 85, 123, 255) : new Color32(169, 40, 54, 255);
    }

    void Adjust(int delta)
    {
        if (ReadSteps(out int count))
            steps.text = Mathf.Clamp(count + delta, MinSteps, MaxSteps).ToString();
    }

    void StartCustom()
    {
        if (customDialog.activeSelf && ReadSteps(out int count) && Play($"自訂 {count} 步", count))
            lastSteps = count;
    }

    bool Play(string level, int count)
    {
        if (!SceneLoader.TryLoad("Game"))
            return false;
        GameData.ResetRound();
        GameData.Level = level;
        GameData.ScrambleMoves = count;
        return true;
    }
}
