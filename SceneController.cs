using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void LoadPlayScene()
    {
        // PlaySceneに遷移する
        SceneManager.LoadScene("Spider_OpeningManga_scene");
    }
}