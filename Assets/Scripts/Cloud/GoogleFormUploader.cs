using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// 只在背景送出四欄成績，每筆請求擁有自己的生命週期。
public class GoogleFormUploader : MonoBehaviour
{
    const string Failure = "上傳失敗，請確認網路";
    UnityWebRequest pending;

    public void Send(string playerName, string level, int moves, int seconds, Action<bool, string> onDone)
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
            onDone(false, Failure);
        else if (!GoogleFormConfig.IsConfigured)
            onDone(false, "尚未設定 Google 表單");
        else
        {
            var form = CreateForm(playerName, level, moves, seconds);
            Submit(GoogleFormConfig.FormResponseUrl, form, onDone);
        }
    }

    // 封裝欄位組合，讓測試能直接核對編碼，不必發出網路請求。
    public static WWWForm CreateForm(string playerName, string level, int moves, int seconds)
    {
        var form = new WWWForm();
        form.AddField(GoogleFormConfig.EntryName, playerName);
        form.AddField(GoogleFormConfig.EntryLevel, level);
        form.AddField(GoogleFormConfig.EntryMoves, moves);
        form.AddField(GoogleFormConfig.EntrySeconds, seconds);
        return form;
    }

    protected void Submit(string url, WWWForm form, Action<bool, string> onDone)
    {
        // 只有請求本身跨場景存活，不保留舊的 Canvas 或回合資料。
        var job = new GameObject("Form upload").AddComponent<GoogleFormUploader>();
        DontDestroyOnLoad(job.gameObject);
        job.StartCoroutine(job.Upload(url, form, onDone));
    }

    IEnumerator Upload(string url, WWWForm form, Action<bool, string> onDone)
    {
        using (var request = UnityWebRequest.Post(url, form))
        {
            pending = request;
            request.timeout = 10;
            // Android 的重新導向可能重新計算逾時，另設整體期限。
            double deadline = Time.realtimeSinceStartupAsDouble + 10;
            var operation = request.SendWebRequest();
            while (!operation.isDone && Time.realtimeSinceStartupAsDouble < deadline)
                yield return null;
            if (!operation.isDone)
                request.Abort();
            pending = null;
            bool ok = request.result == UnityWebRequest.Result.Success;
            Destroy(gameObject);
            onDone(ok, ok ? "上傳成功" : Failure);
        }
    }

    void OnDestroy()
    {
        if (pending == null)
            return;
        pending.Abort();
        pending.Dispose();
    }
}
