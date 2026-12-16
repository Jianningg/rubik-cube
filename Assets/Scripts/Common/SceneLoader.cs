using UnityEngine.SceneManagement;

// 切換中的後續點擊不應改寫第一個選擇。
public static class SceneLoader
{
    static UnityEngine.AsyncOperation loading;

    public static void Load(string sceneName) => TryLoad(sceneName);

    public static bool TryLoad(string sceneName)
    {
        if (loading != null && !loading.isDone)
            return false;
        loading = SceneManager.LoadSceneAsync(sceneName);
        return loading != null;
    }
}
