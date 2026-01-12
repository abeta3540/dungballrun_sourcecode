using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

public class TimelinePauser : MonoBehaviour
{
    [Header("Timeline（PlayableDirector）")]
    public UnityEngine.Playables.PlayableDirector director;
    
    [Header("勝利時に表示するImage")]
    public GameObject winImage;

    [Header("敗北時に表示するImage")]
    public GameObject loseImage;

    [Header("勝利時に遷移するシーン名")]
    public string winSceneName = "Spider_Score_Win";

    [Header("敗北時に遷移するシーン名")]
    public string loseSceneName = "Spider_Score_Lose";

    [Header("演出後に遷移するまでの待機秒数")]
    public float delayBeforeSceneChange = 3f;

    [Header("スコア分岐条件（これ以上なら勝利）")]
    public int winThreshold = 101;

    [Header("🎵 勝利時のBGM")]
    public AudioClip winBGM;

    [Header("🎵 敗北時のBGM")]
    public AudioClip loseBGM;

    private string nextScene = "";


    private AudioSource audioSource;

    void Awake()
    {
        // AudioSource を自動で追加（あれば再利用）
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    public void StopAndShowResult()
    {
        if (director != null)
        {
            director.timeUpdateMode = DirectorUpdateMode.Manual;
            director.Pause();
            Debug.Log("⏸ Timeline を手動更新モードにして一時停止しました！");
        }
        else
        {
            Debug.LogWarning("⚠️ PlayableDirector が null です！");
        }

        int prevStageIndex = GameManager.Instance.GetCurrentStageIndex() - 1;
        int stageScore = GameManager.Instance.GetStageScore(prevStageIndex);
        Debug.Log($"📊 分岐条件チェック: ステージ{prevStageIndex} のスコアは {stageScore}");

        if (stageScore >= winThreshold)
        {
            if (winImage != null) winImage.SetActive(true);
            nextScene = winSceneName;
            Debug.Log("🎉 勝利分岐に入りました！");

            // 🎧 勝利BGM再生
            if (winBGM != null)
            {
                audioSource.clip = winBGM;
                audioSource.Play();
                Debug.Log("🎵 勝利BGMを再生しました！");
            }
        }
        else
        {
            if (loseImage != null) loseImage.SetActive(true);
            nextScene = loseSceneName;
            Debug.Log("💀 敗北分岐に入りました！");

            // 🎧 敗北BGM再生
            if (loseBGM != null)
            {
                audioSource.clip = loseBGM;
                audioSource.Play();
                Debug.Log("🎵 敗北BGMを再生しました！");
            }
        }

        Invoke(nameof(ChangeScene), delayBeforeSceneChange);
    }

    private void ChangeScene()
    {
        if (!string.IsNullOrEmpty(nextScene))
        {
            Debug.Log($"🚪 遷移先のシーン: {nextScene}");
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.LogWarning("⚠️ 遷移先シーン名が未設定です！");
        }
    }
}
