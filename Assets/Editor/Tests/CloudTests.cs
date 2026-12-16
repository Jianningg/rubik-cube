using NUnit.Framework;

// 核對使用者提供的預填欄位，不向外部服務送出測試資料。
public class CloudTests
{
    [TestCase("中等")]
    [TestCase("自訂 99 步")]
    public void EncodedResultKeepsFourFieldsAndEscapesNames(string level)
    {
        var form = GoogleFormUploader.CreateForm("測試 +&", level, 12, 83);
        var body = System.Text.Encoding.UTF8.GetString(form.data);
        var fields = new System.Collections.Generic.Dictionary<string, string>();
        foreach (string field in body.Split('&'))
        {
            var pair = field.Split('=');
            Assert.AreEqual(2, pair.Length);
            fields.Add(pair[0], System.Uri.UnescapeDataString(pair[1].Replace("+", " ")));
        }
        Assert.AreEqual(4, fields.Count);
        Assert.AreEqual("測試 +&", fields["entry.480766856"]);
        Assert.AreEqual(level, fields["entry.1707480331"]);
        Assert.AreEqual("12", fields["entry.981794550"]);
        Assert.AreEqual("83", fields["entry.281621758"]);
    }

    [Test]
    public void PrefilledFormMatchesConfiguredDestination()
    {
        Assert.IsTrue(GoogleFormConfig.IsConfigured);
        Assert.AreEqual("https://docs.google.com/forms/d/e/1FAIpQLSdvlhFBdrdV87k1JdYksLDqSnSpQXv4i0BjspAV17EvsTCcMw/formResponse",
                        GoogleFormConfig.FormResponseUrl);
        Assert.AreEqual("entry.480766856", GoogleFormConfig.EntryName);
        Assert.AreEqual("entry.1707480331", GoogleFormConfig.EntryLevel);
        Assert.AreEqual("entry.981794550", GoogleFormConfig.EntryMoves);
        Assert.AreEqual("entry.281621758", GoogleFormConfig.EntrySeconds);
    }
}
