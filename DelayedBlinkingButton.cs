using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DelayedBlinkingButton : MonoBehaviour
{
    [Header("点滅させるボタン")]
    public GameObject targetButton;

    [Header("表示までの待ち時間（秒）")]
    public float delaySeconds = 3f;

    private Coroutine blinkCoroutine;

    void Start()
    {
        if (targetButton != null)
        {
            targetButton.SetActive(false);
            StartCoroutine(ShowAndBlinkButton());
        }
        else
        {
            Debug.LogWarning("targetButton が設定されていません！");
        }
    }

    IEnumerator ShowAndBlinkButton()
    {
        yield return new WaitForSeconds(delaySeconds);

        targetButton.SetActive(true);

        CanvasGroup cg = targetButton.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = targetButton.AddComponent<CanvasGroup>();
        }

        blinkCoroutine = StartCoroutine(Blink(cg));
    }

    IEnumerator Blink(CanvasGroup cg)
    {
        while (true)
        {
            for (float t = 1f; t >= 0f; t -= Time.deltaTime * 1f)
            {
                cg.alpha = t;
                yield return null;
            }
            for (float t = 0f; t <= 1f; t += Time.deltaTime * 1f)
            {
                cg.alpha = t;
                yield return null;
            }
        }
    }

    // ✅ 呼び出すと点滅停止＋ボタン完全表示
    public void StopBlink()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        CanvasGroup cg = targetButton.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
        }
    }
}
