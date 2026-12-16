#if UNITY_EDITOR
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;

// 只對本機暫時建立的接收端傳測試資料，刻意等到場景切換後才回覆。
public class UploadTests
{
    [UnityTest]
    public IEnumerator QuickLevelSelectionKeepsFirstChoice()
    {
        yield return SceneManager.LoadSceneAsync("Level");
        yield return null;
        var level = Object.FindObjectOfType<LevelPage>();
        level.mediumButton.onClick.Invoke();
        level.hardButton.onClick.Invoke();
        yield return new WaitForSeconds(0.5f);
        Assert.AreEqual("中等", GameData.Level);
        Assert.AreEqual(4, GameData.ScrambleMoves);
    }

    [UnityTest]
    public IEnumerator UnresponsiveEndpointStopsAtDeadline()
    {
        yield return SceneManager.LoadSceneAsync("Main");
        var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        try
        {
            var sender = new GameObject("Sender").AddComponent<LocalSender>();
            double started = Time.realtimeSinceStartupAsDouble;
            bool? result = null;
            sender.TestPost(((IPEndPoint)server.LocalEndpoint).Port, ok => result = ok);
            while (result == null && Time.realtimeSinceStartupAsDouble - started < 11)
                yield return null;
            Assert.AreEqual(false, result);
            // 允許影格更新的誤差，並排除未建立連線即失敗的情況。
            Assert.That(Time.realtimeSinceStartupAsDouble - started, Is.InRange(9.0,10.5));
        }
        finally { server.Stop(); }
    }

    [UnityTest]
    public IEnumerator SlowReplySurvivesLeavingScene()
    {
        yield return SceneManager.LoadSceneAsync("Main");
        var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        try
        {
            int port = ((IPEndPoint)server.LocalEndpoint).Port;
            bool? result = null;
            var sender = new GameObject("Sender").AddComponent<LocalSender>();
            sender.TestPost(port, ok => result = ok);
            double deadline = Time.realtimeSinceStartupAsDouble + 4;
            while (!server.Pending() && Time.realtimeSinceStartupAsDouble < deadline)
                yield return null;
            Assert.IsTrue(server.Pending(), "未收到本機連線");
            using (var client = server.AcceptTcpClient())
            {
                var stream = client.GetStream();
                string request = "";
                while (!request.Contains("moves=42") && Time.realtimeSinceStartupAsDouble < deadline)
                {
                    if (stream.DataAvailable)
                    {
                        byte[] data = new byte[4096];
                        int n = stream.Read(data, 0, data.Length);
                        request += Encoding.UTF8.GetString(data, 0, n);
                    }
                    yield return null;
                }
                Assert.That(request, Does.Contain("moves=42"));
                yield return SceneManager.LoadSceneAsync("Level");
                Assert.IsTrue(sender == null);
                byte[] reply = Encoding.ASCII.GetBytes(
                    "HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: close\r\n\r\nOK");
                stream.Write(reply, 0, reply.Length);
                while (result == null && Time.realtimeSinceStartupAsDouble < deadline)
                    yield return null;
                Assert.AreEqual(true, result, "換場景後上傳應持續到收到回應");
            }
        }
        finally
        {
            server.Stop();
        }
    }
}
#endif
