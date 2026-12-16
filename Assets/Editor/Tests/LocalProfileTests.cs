using NUnit.Framework;
using UnityEngine;

// 使用獨立索引檢查跨局、跨玩家及跨關卡的儲存。
public class LocalProfileTests
{
    const string Prefix = "CubeLab.EditTests.";
    LocalProfile profile;

    [SetUp]
    public void Start() => profile = new LocalProfile(Prefix);

    [TearDown]
    public void Cleanup()
    {
        string key = Prefix + Hash128.Compute("甲|自訂 2 步");
        foreach (var field in new[] { key + ".moves", key + ".time", Prefix + "Sound", Prefix + "Vibration" })
            PlayerPrefs.DeleteKey(field);
        PlayerPrefs.Save();
    }

    [Test]
    public void PersonalBestsCanComeFromDifferentRounds()
    {
        profile.Record("甲", "自訂 2 步", 7, 1.25f);
        profile.Record("甲", "自訂 2 步", 2, 5.25f);
        profile.Record("甲", "自訂 2 步", 8, 99);
        var reopened = new LocalProfile(Prefix);
        Assert.AreEqual("最快 00:01.25　最少 2 步", reopened.Best("甲", "自訂 2 步"));
        Assert.AreEqual("尚無紀錄", reopened.Best("乙", "自訂 2 步"));
        Assert.AreEqual("尚無紀錄", reopened.Best("甲", "簡易"));
        Assert.AreEqual("尚無紀錄", reopened.Best("甲", "自訂 3 步"));
    }

    [Test]
    public void ShortRoundKeepsFractions()
    {
        profile.Record("甲", "自訂 2 步", 0, 0);
        Assert.AreEqual("尚無紀錄", profile.Best("甲", "自訂 2 步"));
        profile.Record("甲", "自訂 2 步", 2, 0.5f);
        Assert.AreEqual("最快 00:00.50　最少 2 步", profile.Best("甲", "自訂 2 步"));
    }

    [Test]
    public void SettingsAreIndependentAndPersist()
    {
        Assert.IsTrue(profile.Sound);
        Assert.IsFalse(profile.Vibration);
        profile.Sound = false;
        profile.Vibration = true;
        var reopened = new LocalProfile(Prefix);
        Assert.IsFalse(reopened.Sound);
        Assert.IsTrue(reopened.Vibration);
    }
}
