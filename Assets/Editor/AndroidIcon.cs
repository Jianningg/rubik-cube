#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;

// 只調整 Android 啟動器的顯示邊距，避免圓形遮罩裁掉方塊。
public class AndroidIcon : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        const string android = "http://schemas.android.com/apk/res/android";
        var folder = Path.Combine(path, "../launcher/src/main/res/mipmap-anydpi-v26");
        foreach (string name in new[] { "app_icon.xml", "app_icon_round.xml" })
        {
            string file = Path.Combine(folder, name);
            if (!File.Exists(file))
                continue;
            var xml = new XmlDocument();
            xml.Load(file);
            var foreground = xml.DocumentElement["foreground"];
            var background = xml.DocumentElement["background"];
            string image = foreground?.GetAttribute("drawable", android);
            if (background == null || string.IsNullOrEmpty(image))
                continue;
            background.RemoveAll();
            var shape = xml.CreateElement("shape");
            var fill = xml.CreateElement("solid");
            fill.SetAttribute("color", android, "#D5D5DA");
            shape.AppendChild(fill);
            background.AppendChild(shape);
            foreground.RemoveAttribute("drawable", android);
            var inset = xml.CreateElement("inset");
            inset.SetAttribute("drawable", android, image);
            inset.SetAttribute("inset", android, "11%");
            foreground.AppendChild(inset);
            xml.Save(file);
        }
    }
}
#endif
