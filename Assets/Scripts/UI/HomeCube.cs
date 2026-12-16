using UnityEngine;

// 首頁展示微微起伏的方塊，結算頁展示完成狀態。
public class HomeCube : MonoBehaviour
{
    public CubeRotator cube;
    public bool scramble;
    void Start()
    {
        cube.Restore();
        if (scramble)
            foreach (var m in CubeMove.ParseFormula("R U' F L U"))
                cube.RequestMove(m, false);
    }
    void Update()
    {
        transform.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 0.7f) * 9, 0);
    }
}
