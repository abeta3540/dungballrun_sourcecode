using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StageSelectAutoGenerator : MonoBehaviour
{
    [Header("ステージ情報（ScriptableObject）")]
    public StageDatabase stageDatabase;

    [Header("ボタンの生成先（Vertical Layoutなど）")]
    public Transform buttonParent;

    [Header("ボタンプレハブ（Label, PreviewImage, LockedIcon付き）")]
    public GameObject stageButtonPrefab;

    void Start()
    {
        if (stageDatabase == null || stageDatabase.stages == null || stageDatabase.stages.Length == 0)
        {
            Debug.LogError("StageDatabaseが未設定、またはステージが存在しません！");
            return;
        }

        for (int i = 0; i < stageDatabase.stages.Length; i++)
        {
            int stageIndex = i;
            var stageData = stageDatabase.stages[i];

            // ボタン生成
            GameObject btnObj = Instantiate(stageButtonPrefab, buttonParent);
            Button btn = btnObj.GetComponent<Button>();

            // TextMeshProで表示名を設定
            TextMeshProUGUI label = btnObj.transform.Find("stageNameText")?.GetComponent<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = stageData.displayName;
            }
            else
            {
                Debug.LogWarning($"⚠️ stageNameText（TextMeshPro）が見つかりません（stage {stageIndex}）");
            }

            // プレビュー画像の設定
            Image preview = btnObj.transform.Find("PreviewImage")?.GetComponent<Image>();
            Sprite spriteToAssign = stageData.previewImage;

            if (preview != null)
            {
                if (spriteToAssign != null)
                {
                    preview.sprite = spriteToAssign;
                    preview.color = Color.white;
                    Debug.Log($"🖼 ステージ{stageIndex}：画像 {spriteToAssign.name} を設定");
                }
                else
                {
                    Debug.LogWarning($"⚠️ previewImage が null です（stage {stageIndex}）");
                }
            }
            else
            {
                Debug.LogWarning($"⚠️ PreviewImage が見つかりません（stage {stageIndex}）");
            }

            // ロック制御
            bool isUnlocked = PlayerPrefs.GetInt($"Stage{stageIndex}Cleared", stageIndex == 0 ? 1 : 0) == 1;
            btn.interactable = isUnlocked;

            GameObject lockIcon = btnObj.transform.Find("LockedIcon")?.gameObject;
            if (lockIcon != null)
                lockIcon.SetActive(!isUnlocked);

            // 遷移設定
            if (isUnlocked)
            {
                btn.onClick.AddListener(() =>
                {
                    GameManager.Instance.SetCurrentStageIndex(stageIndex);
                    SceneManager.LoadScene(stageData.sceneName);
                });
            }
        }
    }
}
