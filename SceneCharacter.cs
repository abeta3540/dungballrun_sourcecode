using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneCharacter : MonoBehaviour
{
    public void LoadPlayScene()
    {
        // PlaySceneに遷移する
        SceneManager.LoadScene("Spider_Character_scene");
    }
}