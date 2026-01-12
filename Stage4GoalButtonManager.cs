using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Services.LevelPlay;

public class Stage4GoalButtonManager : MonoBehaviour
{
    [Header("Ad Unit IDs")]
    [SerializeField] private string interstitialAdUnitId_Android = "Interstitial_Android";
    [SerializeField] private string interstitialAdUnitId_iOS = "Interstitial_iOS";

    [Header("UI")]
    [SerializeField] private GameObject goalButton;

    private LevelPlayInterstitialAd interstitialAd;
    private bool adLoaded = false;

    void Start()
    {
        if (goalButton) goalButton.SetActive(false);

#if UNITY_ANDROID
        string adUnitId = interstitialAdUnitId_Android;
#elif UNITY_IOS
        string adUnitId = interstitialAdUnitId_iOS;
#else
        string adUnitId = interstitialAdUnitId_Android;
#endif

        interstitialAd = new LevelPlayInterstitialAd(adUnitId);
        interstitialAd.OnAdLoaded += OnAdLoaded;
        interstitialAd.OnAdLoadFailed += OnAdLoadFailed;
        interstitialAd.OnAdDisplayed += OnAdDisplayed;
        interstitialAd.OnAdDisplayFailed += OnAdDisplayFailed;
        interstitialAd.OnAdClosed += OnAdClosed;

        interstitialAd.LoadAd();
    }

    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        adLoaded = true;
        Debug.Log("✅ Interstitial 読み込み成功");
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        adLoaded = false;
        Debug.LogWarning($"❌ Interstitial 読み込み失敗: {error.ToString()}");
    }

    private void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("▶️ Interstitial 表示開始");
    }

    private void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogWarning($"❌ Interstitial 表示失敗: {error.ToString()} → スコア画面へ遷移");
        SceneManager.LoadScene("Spider_Score_scene");
    }

    private void OnAdClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("⏹ Interstitial 閉じ → スコア画面へ");
        PlayerPrefs.SetInt("Stage4AdWatched", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Spider_Score_scene");
        interstitialAd.LoadAd(); // 次回用に再ロード
    }

    public void ShowGoalButton()
    {
        Debug.Log("[Stage4GoalButtonManager] ShowGoalButton 呼び出し");
        if (goalButton) goalButton.SetActive(true);
        else Debug.LogWarning("goalButton が null です");
    }

    public void OnGoalButtonClicked()
    {
        if (!adLoaded || !interstitialAd.IsAdReady())
        {
            Debug.Log("⚠️ Interstitial 未準備 → スコア画面へ直接遷移");
            SceneManager.LoadScene("Spider_Score_scene");
            return;
        }

        Debug.Log("📺 Interstitial 表示");
        interstitialAd.ShowAd();
    }
}
