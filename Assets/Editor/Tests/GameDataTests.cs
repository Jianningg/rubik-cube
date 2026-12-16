using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證GameData、計步計時、接上 Result。
public class GameDataTests
{
    [Test]
    public void Format_MinutesSeconds()
    {
        Assert.AreEqual("00:00", GameTimer.Format(0f));
        Assert.AreEqual("01:23", GameTimer.Format(83.7f));
        Assert.AreEqual("60:00", GameTimer.Format(3600f));
    }
    [Test]
    public void ToWholeSeconds_Floors()
    {
        Assert.AreEqual(83, GameTimer.ToWholeSeconds(83.7f));
    }
    [Test]
    public void ResetRound_ClearsRoundOnly()
    {
        GameData.PlayerName = "小明";
        GameData.MoveCount = 5;
        GameData.ElapsedSeconds = 9f;
        GameData.HintCount = 2;
        GameData.ResetRound();
        Assert.AreEqual("小明", GameData.PlayerName);
        Assert.AreEqual(0, GameData.MoveCount);
        Assert.AreEqual(0f, GameData.ElapsedSeconds);
        Assert.AreEqual(0, GameData.HintCount);
    }
}
