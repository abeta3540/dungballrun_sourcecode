using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelectButtonController : MonoBehaviour
{
    [Header("表示・非表示を切り替えるボタン")]
    public GameObject specialButton;

    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        // ✅ デバッグ：ボタン内のテキスト確認
        var label = specialButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (label != null)
        {
            Debug.Log("🎯 specialButtonのText内容: " + label.text);
        }

        if (currentScene != "Spider_Start_Scene")
        {
            Debug.Log("🚫 このシーンではボタン制御はスキップされます");
            return;
        }

        bool isFirstVisit = PlayerPrefs.GetInt("StageSelect_Visited", 0) == 0;

        if (isFirstVisit)
        {
            Debug.Log("🟢 初回流入：ボタンを非表示のままにします");
            PlayerPrefs.SetInt("StageSelect_Visited", 1);
            PlayerPrefs.Save();

            if (specialButton != null)
                specialButton.SetActive(false);
        }
        else
        {
            Debug.Log("🔁 2回目以降流入：ボタンを表示します");
            if (specialButton != null)
                specialButton.SetActive(true);
        }
    }
}
