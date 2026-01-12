using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScene : MonoBehaviour
{
    public void LoadStartScene()
    {
        // StartSceneに遷移する
        SceneManager.LoadScene("Spider_Start_Scene");
    }
}