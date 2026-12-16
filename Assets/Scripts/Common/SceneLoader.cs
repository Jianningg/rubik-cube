using UnityEngine.SceneManagement;

// 切換期間忽略重複點擊。
public static class SceneLoader
{
    static UnityEngine.AsyncOperation loading;
    public static void Load(string sceneName)
    {
        if (loading == null || loading.isDone)
            loading = SceneManager.LoadSceneAsync(sceneName);
    }
}
