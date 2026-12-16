using UnityEngine;
using UnityEngine.UI;

// 切換教學圖文，讀完回到首頁。
public class HelpPager : MonoBehaviour
{
    public GameObject[] pages;
    public Button prevButton, nextButton;
    public Text nextLabel;
    int current;
    void Start()
    {
        prevButton.onClick.AddListener(() => Show(current - 1));
        nextButton.onClick.AddListener(() => Show(current + 1));
        Show(0);
    }
    void Show(int index)
    {
        if (index >= pages.Length)
        {
            SceneLoader.Load("Main");
            return;
        }
        current = Mathf.Max(0, index);
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(current == i);
        prevButton.gameObject.SetActive(current > 0);
        nextLabel.text = current == pages.Length - 1 ? "回首頁" : "下一頁";
    }
}
