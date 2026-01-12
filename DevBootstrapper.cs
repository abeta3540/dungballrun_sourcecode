using UnityEngine;
using UnityEngine.SceneManagement;

public class DevBootstrapper : MonoBehaviour
{
    [Header("最初に読み込むテストシーン名（例：Spider_Stage2など）")]
    public string targetSceneName = "Spider_Movie2_scene";

    void Start()
    {
        // 開発用の初期化メッセージ
        Debug.Log("🔧 DevBootstrapper起動中...");

        // シーンをAdditiveで読み込み（非破壊でステージを追加）
        SceneManager.LoadSceneAsync(targetSceneName, LoadSceneMode.Additive);
    }
}
