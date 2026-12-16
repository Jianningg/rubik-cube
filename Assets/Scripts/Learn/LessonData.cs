// 示範只使用外層四分之一轉，第二頁用短公式練習辨認順序。
public static class LessonData
{
    public static readonly string[] Titles = { "轉面符號", "四步練習" };
    public static readonly string[] Bodies = {
        "U 上、D 下、L 左、R 右、F 前、B 後。\n正對那一面看，字母表示順時針轉 90°，\n加上 ' 就是逆時針轉 90°。",
        "先看右上角的色塊。右面、上面各轉一次，\n再依相同順序反轉。\n兩面會共用角塊，所以順序很重要。"
    };
    public static readonly string[] Formulas = { "U U' D D' L L' R R' F F' B B'", "R U R' U'" };
}
