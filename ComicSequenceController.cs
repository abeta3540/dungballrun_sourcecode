using UnityEngine;
using UnityEngine.UI;

public class ComicSequenceController : MonoBehaviour
{
    public Image panel1;
    public Image panel2;
    public Image panel3;
    public Image panel4;

    private int currentStep = 0;

    void Start()
    {
        // 最初にPanel1だけ表示
        panel1.gameObject.SetActive(true);
        panel2.gameObject.SetActive(false);
        panel3.gameObject.SetActive(false);
        panel4.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            AdvancePanel();
        }
    }

    void AdvancePanel()
    {
        currentStep++;

        if (currentStep == 1)
        {
            panel2.gameObject.SetActive(true); // 中央に表示
        }
        else if (currentStep == 2)
        {
            panel3.gameObject.SetActive(true); // 下部に表示
        }
        else if (currentStep >= 3)
        {
            panel4.gameObject.SetActive(true); // 下部に表示
        }
        else if (currentStep >= 4)
        {
            // 最後まで表示されたらScene遷移や次の処理に進むなど
            Debug.Log("すべてのパネルが表示されました！");
        }
    }
}
