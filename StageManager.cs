using UnityEngine;
using Firebase.Analytics;

public class StageManager : MonoBehaviour
{
    void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instanceがnullです！");
            return;
        }

        // ✅ 現在のステージインデックスを取得
        int currentStage = GameManager.Instance.GetCurrentStageIndex();
        Debug.Log($"現在のステージインデックス: {currentStage}");

        // ✅ 特定ステージに入ったら前のステージクリアイベントを送信
        switch (currentStage)
        {
            case 1:
                SendStageClearEvent("stage1_clear");
                break;
            case 4:
                SendStageClearEvent("stage4_clear");
                break;
            case 9:
                SendStageClearEvent("stage9_clear");
                break;
            case 10:
                SendStageClearEvent("stage10_clear");
                break;
        }
    }
void SendStageClearEvent(string eventName)
{
    if (Application.isEditor)
    {
        Debug.Log($"📊 (Editor Skip) Firebase Analytics イベント送信: {eventName}");
        return;
    }

    FirebaseAnalytics.LogEvent(eventName);
    Debug.Log($"📊 Firebase Analytics イベント送信: {eventName}");
}

}
