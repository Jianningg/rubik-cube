// 只填入自己的 Google 表單預填連結所提供的欄位。
public static class GoogleFormConfig
{
    public const string FormResponseUrl =
        "https://docs.google.com/forms/d/e/1FAIpQLSdvlhFBdrdV87k1JdYksLDqSnSpQXv4i0BjspAV17EvsTCcMw/formResponse";
    public const string EntryName = "entry.480766856";
    public const string EntryLevel = "entry.1707480331";
    public const string EntryMoves = "entry.981794550";
    public const string EntrySeconds = "entry.281621758";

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
