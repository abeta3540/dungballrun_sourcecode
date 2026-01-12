using UnityEngine;
using TMPro;
using DG.Tweening;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public Transform scoreTextTransform;
    private Transform pointUITransform;
    public GameObject movingDungPrefab;
    public AudioClip dungSE;

    private AudioSource audioSource;
    private int stageScore;

    void Start()
    {
        if (PointUIManager.Instance != null)
        {
            pointUITransform = PointUIManager.Instance.transform;
        }
        else
        {
            Debug.LogError("PointUIManager が見つかりません。DontDestroyOnLoad で引き継がれているか確認してください。");
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        DisplayStageScore();
    }

    private void DisplayStageScore()
    {
        int currentStage = GameManager.Instance.GetCurrentStageIndex();

        if (GameManager.Instance.IsStageScoreConverted(currentStage))
        {
            stageScore = 0;
        }
        else
        {
            stageScore = GameManager.Instance.GetStageScore(currentStage);
        }
        scoreText.text = $"{stageScore}pt";
    }

    public void TransferScoreToPoints()
    {
        TransferPoints(stageScore);
    }

    public void TransferRewardedScoreToPoints()
    {
        TransferPoints(stageScore * 3);
    }

    private void TransferPoints(int totalScore)
    {
        if (totalScore <= 0 || pointUITransform == null) return;

        // ★★★ ここが重要：PointUIManager経由で“加算＆保存”を一括
        PointUIManager.Instance.AddPoints(totalScore);

        // GameManager側の互換保存（TotalPointsキー等）も回しておくと整合が取れる
        GameManager.Instance.SaveData();

        // UI上のステージスコアは0にする（表示だけ）
        stageScore = 0;
        scoreText.text = "0pt";

        // 二重付与防止フラグ
        int currentStage = GameManager.Instance.GetCurrentStageIndex();
        GameManager.Instance.MarkStageScoreAsConverted(currentStage);

        // （任意）ステージ側のスコア実体を消すなら：
        // GameManager.Instance.ClearStageScore(currentStage);

        // コイン飛び演出（最低1回は飛ぶようにしたい場合は Mathf.Max(1, totalScore/5) でもOK）
        int iterations = totalScore / 5;
        for (int i = 0; i < iterations; i++)
        {
            float delay = i * 0.2f;
            Invoke(nameof(SpawnMovingDung), delay);
        }
    }

    private void SpawnMovingDung()
    {
        Vector3 startPos = scoreTextTransform.position;
        GameObject dung = Instantiate(movingDungPrefab, startPos, Quaternion.identity, scoreTextTransform.parent);
        Vector3 targetPos = pointUITransform.position;

        Vector3 midOffset = new Vector3(Random.Range(-50f, 50f), Random.Range(50f, 150f), 0);
        Vector3 midPoint = (startPos + targetPos) / 2 + midOffset;

        dung.transform.DOMove(midPoint, 0.3f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            dung.transform.DOMove(targetPos, 0.3f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                // ✅ BGM設定に応じてSE再生
                if (dungSE != null && MenuManager.IsBgmOn)
                {
                    audioSource.PlayOneShot(dungSE);
                    Debug.Log("💩 効果音（dungSE）を再生しました");
                }
                else
                {
                    Debug.Log("🔇 効果音（dungSE）は再生されません（BGM OFF）");
                }

                Destroy(dung);
            });
        });
    }
}