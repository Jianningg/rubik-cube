using UnityEngine;
using UnityEngine.UI;

// 固定目的地的導覽按鈕。
public class SceneButton : MonoBehaviour
{
    public string targetScene;
    void Start() => GetComponent<Button>().onClick.AddListener(() => SceneLoader.Load(targetScene));
}
