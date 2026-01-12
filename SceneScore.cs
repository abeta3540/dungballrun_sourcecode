using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneScore : MonoBehaviour
{
    public void LoadScoreScene()
    {
        string lastScene = PlayerPrefs.GetString("LastScene", "");

        if (lastScene == "Spider_Start_Scene")
        {
            Debug.Log("🔙 前のシーンが Spider_Start_Scene → 戻る");
            SceneManager.LoadScene("Spider_Start_Scene");
        }
        else
        {
            Debug.Log("➡ 通常遷移 → Spider_Score_scene");
            SceneManager.LoadScene("Spider_Score_scene");
        }
    }
}
