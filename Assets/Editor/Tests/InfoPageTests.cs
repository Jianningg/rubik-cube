using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證Main、Help、Info、Level 場景。
public class InfoPageTests
{
    [Test]
    public void IsValidName_RejectsBlank()
    {
        Assert.IsFalse(InfoPage.IsValidName(""));
        Assert.IsFalse(InfoPage.IsValidName("   "));
        Assert.IsFalse(InfoPage.IsValidName(null));
        Assert.IsTrue(InfoPage.IsValidName(" 小明 "));
    }
}
