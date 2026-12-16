#if UNITY_EDITOR
using UnityEngine;

// 只在編輯器測試本機回應，不使用成績表單。
public class LocalSender : GoogleFormUploader
{
    public void TestPost(int port, System.Action<bool> callback)
    {
        var form = new WWWForm();
        form.AddField("moves", 42);
        Submit($"http://127.0.0.1:{port}/", form, (ok, message) => callback(ok));
    }
}
#endif
