using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// 只在背景送出四欄成績，離開頁面時釋放請求。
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
            var form = new WWWForm();
            form.AddField(GoogleFormConfig.EntryName, playerName);
            form.AddField(GoogleFormConfig.EntryLevel, level);
            form.AddField(GoogleFormConfig.EntryMoves, moves);
            form.AddField(GoogleFormConfig.EntrySeconds, seconds);
            StartCoroutine(Upload(form, onDone));
        }
    }

    IEnumerator Upload(WWWForm form, Action<bool, string> onDone)
    {
        using (var request = UnityWebRequest.Post(GoogleFormConfig.FormResponseUrl, form))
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
