using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// 驗證學習模式（先做最小版）。
public class LessonDataTests
{
    [Test]
    public void Lessons_ArraysSameLength()
    {
        Assert.AreEqual(LessonData.Titles.Length, LessonData.Bodies.Length);
        Assert.AreEqual(LessonData.Titles.Length, LessonData.Formulas.Length);
    }
    [Test]
    public void Lessons_FormulasOnlyKnownMoves()
    {
        foreach (var f in LessonData.Formulas)
        {
            int expected = 0;
            foreach (var t in f.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                expected += t.EndsWith("2") ? 2 : 1;
            Assert.AreEqual(expected, CubeMove.ParseFormula(f).Count, f);
        }
    }
}
