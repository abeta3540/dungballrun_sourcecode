using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreSceneManager : MonoBehaviour
{
    // ✅ ED分岐の勝利スコア閾値（TimelinePauserと合わせる）
    private const int winThreshold = 101;

    // ✅ 次のステージへ進むボタン用
    public void GoToNextStage()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instanceが見つかりません！");
            return;
        }

        int currentStage = GameManager.Instance.GetCurrentStageIndex();
        int stageScore = GameManager.Instance.GetStageScore(currentStage);

        Debug.Log($"➡️ 次ステージ遷移処理: 現在のステージ {currentStage}, スコア {stageScore}");

        // ✅ ステージ10でED未到達ならステージ9に戻す
        if (currentStage == 9 && stageScore < winThreshold)
        {
            GameManager.Instance.SetCurrentStageIndex(8);
            Debug.Log("🔁 ステージ10でED失敗 → ステージ9に戻します！");
        }
        else
        {
            GameManager.Instance.IncrementStageIndex();
        }

        GameManager.Instance.LoadNextStage();
    }

    // ✅ ステージ選択シーンへ戻るボタン用
    public void GoToStageSelect()
    {
        Debug.Log("🔁 ステージ選択シーンへ戻ります！");
        SceneManager.LoadScene("Spider_stage_scene");
    }
}
