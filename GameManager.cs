// Assets/Scripts/System/GameManager.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // ここは “ミラー” 値。真実は PointUIManager.Total とする
    public int totalPoints = 0;

    public int[] stageScores; 
    public int currentStageIndex = 0; 
    public BallData[] ballDataList; 

    private HashSet<string> unlockedCharacters = new HashSet<string>();
    private HashSet<string> unlockedBalls = new HashSet<string>();

    private string selectedCharacter;
    private Dictionary<string, GameObject> characterPrefabs = new Dictionary<string, GameObject>();

    public GameObject sandSpiderPrefab;
    private string selectedBall = "DefaultBall";
    public BallManager ballManager;
    public GameObject specialButton;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadData();
            InitializeScores();

            // BallManager はシーンロード後に見つける
            StartCoroutine(RegisterBallManagerLater());

            if (sandSpiderPrefab != null)
            {
                RegisterCharacterPrefab("SandSpider", sandSpiderPrefab);
                Debug.Log($"[Awake] 初期キャラ登録: SandSpider - {sandSpiderPrefab.name}");
            }
            else
            {
                Debug.LogError("[Awake] 初期キャラ SandSpider のプレハブが設定されていません！");
            }

            foreach (var characterData in Resources.LoadAll<CharacterData>("Character"))
            {
                if (characterData != null && characterData.characterPrefab != null)
                {
                    RegisterCharacterPrefab(characterData.characterName, characterData.characterPrefab);
                    Debug.Log($"[Awake] キャラ登録: {characterData.characterName} - {characterData.characterPrefab.name}");
                }
                else
                {
                    Debug.LogWarning($"[Awake] 無効なキャラデータ: {characterData?.characterName ?? "null"}");
                }
            }
        }
        else
        {
            Debug.LogWarning("[GameManager] 重複するインスタンスを削除");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Debug.Log("🎬 GameManager Start() 実行されました");

        // ❌ 旧：PointUIManager.Instance.UpdatePointUI(totalPoints);（上書き事故の原因）
        // ✅ 新：PointUI の保存値を“真実”として同期し、表示だけ合わせる（保存しない）
        if (PointUIManager.Instance != null)
        {
            totalPoints = PointUIManager.Instance.Total;
            PointUIManager.Instance.SetPointUI(totalPoints, persist: false);
        }

        string currentSceneName = SceneManager.GetActiveScene().name;
        Debug.Log($"🧭 現在のシーン名: {currentSceneName}");

        PlayerPrefs.SetString("LastScene", currentSceneName);
        PlayerPrefs.Save();
        Debug.Log("💾 PlayerPrefs に保存された前シーン名: " + currentSceneName);

        string lastSceneLogged = PlayerPrefs.GetString("LastScene", "未設定");
        Debug.Log("🔍 現在の LastScene の値: " + lastSceneLogged);

        if (currentSceneName != "Spider_Start_Scene")
        {
            Debug.Log("🚫 Spider_Start_Scene ではないため、ボタン処理スキップ");
            return;
        }

        bool isFirstVisit = PlayerPrefs.GetInt("StageSelect_Visited", 0) == 0;
        Debug.Log($"📍 初回判定: {isFirstVisit}");

        if (isFirstVisit)
        {
            Debug.Log("🟢 初回流入：ボタンは非表示のまま");
            PlayerPrefs.SetInt("StageSelect_Visited", 1);
            PlayerPrefs.Save();
        }
        else
        {
            Debug.Log("🔁 2回目以降流入：ボタンを表示します");
            if (specialButton != null)
            {
                specialButton.SetActive(true);
                Debug.Log("✅ specialButton.SetActive(true) 成功");
            }
            else
            {
                Debug.LogWarning("⚠️ specialButton が Inspector に設定されていません！");
            }
        }
    }

    private IEnumerator RegisterBallManagerLater()
    {
        yield return new WaitForSeconds(0.1f);
        ballManager = FindFirstObjectByType<BallManager>();
        if (ballManager == null)
        {
            Debug.LogError("❌ [GameManager] RegisterBallManagerLater → BallManager が見つかりません！");
        }
        else
        {
            Debug.Log("✅ [GameManager] RegisterBallManagerLater → BallManager を登録しました！");
        }
    }

    void InitializeScores()
    {
        int totalStages = 10;
        stageScores = new int[totalStages];
    }

    public void SetCurrentStageIndex(int index) => currentStageIndex = index;
    public int GetCurrentStageIndex() => currentStageIndex;

    public void AddStageScore(int score)
    {
        stageScores[currentStageIndex] = score;

        PlayerPrefs.SetInt($"Stage{currentStageIndex}Cleared", 1);
        PlayerPrefs.Save();

        Debug.Log($"💾 ステージ{currentStageIndex}のスコアを保存し、ロックを解除しました！");
    }

    public int GetStageScore(int stageIndex) => (stageIndex < stageScores.Length) ? stageScores[stageIndex] : 0;

    public bool UnlockCharacter(string characterName, int cost)
    {
        // “真実”からミラー更新
        totalPoints = (PointUIManager.Instance != null) ? PointUIManager.Instance.Total : totalPoints;

        Debug.Log($"解放前のポイント: {totalPoints}");

        if (totalPoints >= cost && !unlockedCharacters.Contains(characterName))
        {
            unlockedCharacters.Add(characterName);

            // ✅ UI側の保存値から安全に減算＆保存
            if (PointUIManager.Instance != null)
            {
                PointUIManager.Instance.AddPoints(-cost);
                totalPoints = PointUIManager.Instance.Total;
            }

            SaveData();
            Debug.Log($"解放成功！残りポイント: {totalPoints}");
            return true;
        }

        Debug.Log($"解放失敗: ポイント不足（{totalPoints} < {cost}）");
        return false;
    }

    public bool UnlockBall(string ballName, int cost)
    {
        // “真実”からミラー更新
        totalPoints = (PointUIManager.Instance != null) ? PointUIManager.Instance.Total : totalPoints;

        Debug.Log($"🛠️ [UnlockBall] {ballName} 解放処理開始！ 現在のポイント: {totalPoints}, 必要ポイント: {cost}");

        if (totalPoints >= cost && !unlockedBalls.Contains(ballName))
        {
            unlockedBalls.Add(ballName);

            if (PointUIManager.Instance != null)
            {
                PointUIManager.Instance.AddPoints(-cost);
                totalPoints = PointUIManager.Instance.Total;
            }

            SaveData();

            Debug.Log($"✅ [UnlockBall] {ballName} を解放！ 残りポイント: {totalPoints}");

            if (selectedBall == "DefaultBall")
            {
                SetSelectedBall(ballName);
            }

            return true;
        }

        Debug.LogWarning($"❌ [UnlockBall] {ballName} の解放失敗！(ポイント不足 or 既に解放済み？)");
        return false;
    }

    public bool IsCharacterUnlocked(string characterName) => unlockedCharacters.Contains(characterName);
    public bool IsBallUnlocked(string ballName) => unlockedBalls.Contains(ballName);

    public void SaveData()
    {
        // “真実”の値を保存（TotalPointsキーは互換用・そのうち廃止可）
        int currentTotal = (PointUIManager.Instance != null) ? PointUIManager.Instance.Total : totalPoints;
        PlayerPrefs.SetInt("TotalPoints", currentTotal);
        PlayerPrefs.SetString("UnlockedCharacters", string.Join(",", unlockedCharacters));
        PlayerPrefs.SetString("SelectedCharacter", selectedCharacter);
        PlayerPrefs.Save();
        Debug.Log($"[SaveData] 保存されたポイント: {currentTotal}");
    }

    private void LoadData()
    {
        string unlockedData = PlayerPrefs.GetString("UnlockedCharacters", "");
        unlockedCharacters = new HashSet<string>(unlockedData.Split(','));
        selectedCharacter = PlayerPrefs.GetString("SelectedCharacter", "DefaultCharacter");

        // ポイントは UI 側キーを最優先、無ければ互換キー
        int fromUI = PlayerPrefs.GetInt("PointUIManager.totalPoints.v1", -1);
        if (fromUI >= 0)
            totalPoints = fromUI;
        else
            totalPoints = PlayerPrefs.GetInt("TotalPoints", 0);

        Debug.Log($"[LoadData] ロードされた totalPoints={totalPoints}");
    }

    public void SetSelectedCharacter(string characterName)
    {
        selectedCharacter = characterName;
        PlayerPrefs.SetString("SelectedCharacter", characterName);
        PlayerPrefs.Save();
        Debug.Log($"[SetSelectedCharacter] {characterName} を保存しました！");
    }

    public string GetSelectedCharacter()
    {
        string savedCharacter = PlayerPrefs.GetString("SelectedCharacter", "SandSpider");
        if (string.IsNullOrEmpty(savedCharacter) || savedCharacter == "DefaultCharacter")
        {
            savedCharacter = "SandSpider";
        }
        Debug.Log($"[GetSelectedCharacter] 取得: {savedCharacter}");
        return savedCharacter;
    }

    public void RegisterCharacterPrefab(string characterName, GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogError($"[RegisterCharacterPrefab] {characterName} のプレハブが null です！");
            return;
        }
        if (!characterPrefabs.ContainsKey(characterName))
        {
            characterPrefabs.Add(characterName, prefab);
            Debug.Log($"[RegisterCharacterPrefab] {characterName} を登録しました。");
        }
        else
        {
            Debug.LogWarning($"[RegisterCharacterPrefab] {characterName} はすでに登録されています。");
        }
    }

    public GameObject GetCharacterPrefab(string characterName)
    {
        Debug.Log("[GetCharacterPrefab] 現在の登録済みキャラPrefabリスト:");
        foreach (var key in characterPrefabs.Keys)
        {
            Debug.Log($" - {key}");
        }
        if (characterPrefabs.ContainsKey(characterName))
        {
            Debug.Log($"[GetCharacterPrefab] {characterName} のプレハブを取得成功！");
            return characterPrefabs[characterName];
        }
        Debug.LogError($"[GetCharacterPrefab] キャラのPrefabが見つかりません: {characterName}");
        return null;
    }

    public void IncrementStageIndex()
    {
        currentStageIndex++;
        Debug.Log($"ステージ更新: {currentStageIndex}");
    }

    public void LoadNextStage()
    {
        if (currentStageIndex < stageScores.Length)
        {
            string nextStageName = $"Spider_Main{currentStageIndex + 1}_Scene";
            Debug.Log($"次のステージへ移動: {nextStageName} （現在のステージ: {currentStageIndex}）");
            SceneManager.LoadScene(nextStageName);
        }
        else
        {
            Debug.Log($"✅ 全ステージクリア！（現在のステージ: {currentStageIndex}）Spider_Score_endシーンへ移動します！");
            SceneManager.LoadScene("Spider_Score_end");
        }
    }

    public void ResetUnlockData()
    {
        Debug.Log("🔄 キャラ解放データをリセットします！");
        if (unlockedCharacters == null) unlockedCharacters = new HashSet<string>();
        if (unlockedBalls == null) unlockedBalls = new HashSet<string>();
        unlockedCharacters.Clear();
        unlockedBalls.Clear();

        // 真実を0に（表示＆保存）
        if (PointUIManager.Instance != null)
        {
            PointUIManager.Instance.SetPointUI(0, persist: true);
            totalPoints = PointUIManager.Instance.Total;
        }
        else
        {
            totalPoints = 0;
        }

        PlayerPrefs.DeleteKey("UnlockedCharacters");
        PlayerPrefs.DeleteKey("UnlockedBalls");
        PlayerPrefs.DeleteKey("TotalPoints");
        PlayerPrefs.Save();

        Debug.Log("✅ キャラ解放データがリセットされました！");
    }

    public void ResetPlayerPrefs()
    {
        Debug.LogWarning("🔄 PlayerPrefs をリセットします！");
        PlayerPrefs.DeleteKey("TotalPoints");
        PlayerPrefs.DeleteKey("UnlockedCharacters");
        PlayerPrefs.DeleteKey("SelectedCharacter");
        PlayerPrefs.DeleteAll();

        // 真実を0に（表示＆保存）
        if (PointUIManager.Instance != null)
        {
            PointUIManager.Instance.SetPointUI(0, persist: true);
            totalPoints = PointUIManager.Instance.Total;
        }
        else
        {
            totalPoints = 0;
        }

        unlockedCharacters.Clear();
        unlockedBalls.Clear();
        selectedCharacter = "SandSpider";
        SaveData();
        Debug.Log("✅ PlayerPrefs をリセットしました！");
    }

    public void SetSelectedBall(string ballName)
    {
        if (unlockedBalls.Contains(ballName))
        {
            selectedBall = ballName;
            PlayerPrefs.SetString("SelectedBall", ballName);
            PlayerPrefs.Save();
            Debug.Log($"🎯 GameManager: SetSelectedBall() → {ballName} が選択されました！");
        }
        else
        {
            Debug.LogError($"❌ GameManager: {ballName} は未解放のため選択できません！");
        }
    }

    public string GetSelectedBall() => PlayerPrefs.GetString("SelectedBall", "DefaultBall");

    public BallData GetBallData(string ballName)
    {
        foreach (var ball in ballDataList)
        {
            if (ball.ballName == ballName) return ball;
        }
        Debug.LogWarning($"⚠️ [GameManager] {ballName} のデータが見つかりません！");
        return null;
    }

    public void ClearStageScore(int stageIndex)
    {
        if (stageIndex >= 0 && stageIndex < stageScores.Length)
        {
            stageScores[stageIndex] = 0;
            Debug.Log($"🧹 ステージ {stageIndex} のスコアをリセットしました！");
        }
    }

    public CharacterData GetCharacterData(string characterName)
    {
        foreach (var data in Resources.LoadAll<CharacterData>("Character"))
        {
            if (data.characterName == characterName)
            {
                return data;
            }
        }

        Debug.LogWarning($"⚠️ [GameManager] {characterName} の CharacterData が見つかりませんでした！");
        return null;
    }

    public int GetTotalPoints()
    {
        // 参照時も“真実”から
        return (PointUIManager.Instance != null) ? PointUIManager.Instance.Total : totalPoints;
    }

    public void MarkStageScoreAsConverted(int stageIndex)
    {
        PlayerPrefs.SetInt($"Stage{stageIndex}_Converted", 1);
        PlayerPrefs.Save();
    }

    public bool IsStageScoreConverted(int stageIndex)
    {
        return PlayerPrefs.GetInt($"Stage{stageIndex}_Converted", 0) == 1;
    }

    public void ClearStageConvertedFlag(int stageIndex)
    {
        PlayerPrefs.DeleteKey($"Stage{stageIndex}_Converted");
        PlayerPrefs.Save();
        Debug.Log($"🧹 ステージ{stageIndex} の変換済みフラグをリセットしました！");
    }
}