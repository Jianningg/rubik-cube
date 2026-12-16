using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 確認測試框架與 Android 專案設定。
public class SmokeTests
{
    [Test]
    public void TestRunner_Works()
    {
        Assert.AreEqual(2, 1 + 1);
    }

    [Test]
    public void AndroidSettings()
    {
        Assert.AreEqual(UIOrientation.Portrait, PlayerSettings.defaultInterfaceOrientation);
        Assert.AreEqual(AndroidArchitecture.ARM64, PlayerSettings.Android.targetArchitectures);
        Assert.AreEqual(ScriptingImplementation.IL2CPP,
                        PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android));
        Assert.AreEqual(AndroidSdkVersions.AndroidApiLevel26, PlayerSettings.Android.minSdkVersion);
        Assert.AreEqual(SerializationMode.ForceText, EditorSettings.serializationMode);
    }
}
