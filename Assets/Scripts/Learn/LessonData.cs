// 外層與中層各自示範，保留原本的四步練習。
public static class LessonData
{
    public static readonly string[] Titles = { "轉面符號", "四步練習", "中層轉動" };
    public static readonly string[] Bodies = {
        "U 上、D 下、L 左、R 右、F 前、B 後。\n正對那一面看，字母表示順時針轉 90°，\n加上 ' 就是逆時針轉 90°。",
        "先看右上角的色塊。右面、上面各轉一次，\n再依相同順序反轉。\n兩面會共用角塊，所以順序很重要。",
        "M 跟左面同向，正面中間直行往下。\nE 跟下面同向，正面中間橫列往右。\nS 跟前面同向，頂面中間橫列往右。"
    };
    public static readonly string[] Formulas = { "U U' D D' L L' R R' F F' B B'", "R U R' U'", "M M' E E' S S'" };
}
