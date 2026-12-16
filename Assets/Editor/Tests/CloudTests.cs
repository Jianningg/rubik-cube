using NUnit.Framework;
using UnityEngine;

// 不傳送任何資料，只驗證缺少設定時能安全返回。
public class CloudTests
{
    [Test]
    public void UnconfiguredFormFailsWithoutSending()
    {
        if (GoogleFormConfig.IsConfigured)
            Assert.Ignore("實際表單另以 GoogleTest 驗證");
        var go = new GameObject();
        string status = null;
        go.AddComponent<GoogleFormUploader>().Send("測試", "簡易", 1, 1, (ok, msg) => {
            Assert.IsFalse(ok);
            status = msg;
        });
        Assert.AreEqual("尚未設定 Google 表單", status);
        Object.DestroyImmediate(go);
    }
}
