// 只跨場景保留本次遊戲需要的資料。
public static class GameData
{
    public static string PlayerName = "";
    public static string Level = "簡易";
    public static int ScrambleMoves = 2;
    public static int MoveCount, HintCount;
    public static float ElapsedSeconds;

    public static void ResetRound()
    {
        MoveCount = HintCount = 0;
        ElapsedSeconds = 0;
    }
}
