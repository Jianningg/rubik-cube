// 只填入自己的 Google 表單預填連結所提供的欄位。
public static class GoogleFormConfig
{
    public const string FormResponseUrl = "";
    public const string EntryName = "";
    public const string EntryLevel = "";
    public const string EntryMoves = "";
    public const string EntrySeconds = "";

    public static bool IsConfigured
    {
        get {
            if (!FormResponseUrl.StartsWith("https://docs.google.com/forms/") ||
                !FormResponseUrl.EndsWith("/formResponse"))
                return false;
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (string id in new[] { EntryName, EntryLevel, EntryMoves, EntrySeconds })
                if (!id.StartsWith("entry.") || !long.TryParse(id.Substring(6), out _) || !ids.Add(id))
                    return false;
            return true;
        }
    }
}
