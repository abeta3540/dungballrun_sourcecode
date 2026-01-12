using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneBall : MonoBehaviour
{
    public Button dungButton;
    public AudioSource unlockSE;
    public GameObject lockOverlay;

    void Start()
    {
        Debug.Log("🟢 SceneBall.Start() 呼ばれたよ！");

        bool isDungUnlocked = PlayerPrefs.GetInt("DungButtonUnlocked", 0) == 1;
        Debug.Log($"🧪 DungButtonUnlocked = {isDungUnlocked}");

        if (isDungUnlocked)
        {
            UnlockDungButton();
            return;
        }

        if (PlayerPrefs.GetInt("Stage4AdWatched", 0) == 1)
        {
            Debug.Log("✨ フン解放演出を開始します");
            StartCoroutine(PlayUnlockEffect());
            PlayerPrefs.SetInt("Stage4AdWatched", 0);
            PlayerPrefs.Save();
        }
    }

    public void LoadBallScene()
    {
        SceneManager.LoadScene("Spider_Ball_scene");
    }

    public void UnlockDungButton()
    {
        dungButton.interactable = true;
        lockOverlay.SetActive(false);
        PlayerPrefs.SetInt("DungButtonUnlocked", 1); // 🔥 永続化！
        PlayerPrefs.Save();
        Debug.Log("🎉 Dung（Ball）ボタンをアンロックしました！");
    }

    private IEnumerator PlayUnlockEffect()
    {
        CanvasGroup canvasGroup = lockOverlay.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = lockOverlay.AddComponent<CanvasGroup>();
        }

        float duration = 4.0f;
        float time = 0f;
        Vector3 originalScale = lockOverlay.transform.localScale;

        canvasGroup.alpha = 1;
        lockOverlay.transform.localScale = originalScale;

        if (unlockSE != null)
        {
            unlockSE.Play();
        }

        while (time < duration)
        {
            float t = time / duration;
            canvasGroup.alpha = 1 - t;
            lockOverlay.transform.localScale = originalScale * (1 + t * 0.5f);
            time += Time.deltaTime;
            yield return null;
        }

        UnlockDungButton();
    }
}
