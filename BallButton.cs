using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BallButton : MonoBehaviour
{
    public Image ballImage;
    public TextMeshProUGUI ballNameText;
    public TextMeshProUGUI costText;
    public AudioClip unlockSE;
    public AudioClip selectSE;

    private BallData ballData;
    private Button button;
    private AudioSource audioSource;
    private Coroutine blinkCoroutine;

    void Awake()
    {
        button = GetComponent<Button>();
        ballImage.raycastTarget = true;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogWarning("[BallButton] AudioSource が見つかりません！");
        }
    }

    public void SetBallData(BallData data)
    {
        ballData = data;
        ballNameText.text = data.ballName;
        ballImage.sprite = data.ballSprite;

        button.onClick.RemoveAllListeners();

        bool isUnlocked = GameManager.Instance.IsBallUnlocked(ballData.ballName);
        bool isSelected = GameManager.Instance.GetSelectedBall() == ballData.ballName;

        if (isUnlocked)
        {
            costText.text = isSelected ? "Selected" : "Unlocked";
            button.interactable = true;
            button.onClick.AddListener(() => SelectBall());

            if (isSelected)
            {
                if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
                blinkCoroutine = StartCoroutine(BlinkBallImage());
            }
            else
            {
                if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
                ballImage.color = Color.white;
            }
        }
        else
        {
            costText.text = $"{ballData.unlockCost} P";
            ballImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
            button.interactable = true;
            button.onClick.AddListener(() => UnlockBall());

            if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        }
    }

    private IEnumerator BlinkBallImage()
    {
        float duration = 1f;
        Color baseColor = Color.white;

        while (true)
        {
            float t = (Mathf.Sin(Time.time * Mathf.PI * 2 / duration) + 1f) / 2f;
            float alpha = Mathf.Lerp(0.5f, 1f, t);
            ballImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            yield return null;
        }
    }

    private void UnlockBall()
    {
        if (GameManager.Instance.UnlockBall(ballData.ballName, ballData.unlockCost))
        {
            PlaySE(unlockSE);
            costText.text = "Unlocked";
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectBall());
            FindFirstObjectByType<BallSelectManager>().UpdatePointUI();
            FindFirstObjectByType<BallSelectManager>().RefreshAllBallButtons();
        }
        else
        {
            Debug.LogWarning($"⚠️ [UnlockBall] {ballData.ballName} の解放に失敗！ポイント不足？");
        }
    }

    private void SelectBall()
    {
        GameManager.Instance.SetSelectedBall(ballData.ballName);
        BallManager ballManager = GameManager.Instance.ballManager;

        if (ballManager != null && ballData.ballMaterial != null)
        {
            ballManager.ApplyBallSkin(ballData.ballMaterial);
        }

        PlaySE(selectSE);
        FindFirstObjectByType<BallSelectManager>().UpdatePointUI();
        FindFirstObjectByType<BallSelectManager>().RefreshAllBallButtons();
    }

    private void PlaySE(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("[PlaySE] AudioClip が null です！");
            return;
        }

        if (audioSource == null)
        {
            Debug.LogError("[PlaySE] AudioSource が取得できていません！");
            return;
        }

        audioSource.PlayOneShot(clip);
        Debug.Log($"[PlaySE] SE を再生しました → {clip.name}");
    }

    public BallData GetBallData()
    {
        return ballData;
    }
}
