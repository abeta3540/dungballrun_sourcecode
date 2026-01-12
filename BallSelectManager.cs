using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq; // ← これを追加

public class BallSelectManager : MonoBehaviour
{
    public TextMeshProUGUI pointText;
    public GameObject ballButtonPrefab;
    public Transform ballListContainer;
    public BallData[] ballDataList; // キャラ情報のリスト

    void Start()
    {
        UpdatePointUI();
        CreateBallButtons();
    }

    public void UpdatePointUI()
    {
        pointText.text = $"Point: {GameManager.Instance.totalPoints}";
    }

    public void RefreshAllBallButtons()
    {
    BallButton[] allButtons = FindObjectsByType<BallButton>(FindObjectsSortMode.None);
    foreach (var btn in allButtons)
    {
        btn.SetBallData(btn.GetBallData());
    }
    }


    private void CreateBallButtons()
    {
    // ⭐ 並び順を `displayOrder` でソート ⭐
    var sortedBalls = ballDataList.OrderBy(data => data.displayOrder).ToArray();

    foreach (var data in sortedBalls)
    {
    GameObject buttonObj = Instantiate(ballButtonPrefab, ballListContainer);
    BallButton ballButton = buttonObj.GetComponent<BallButton>();

    if (ballButton != null)
    {
        ballButton.SetBallData(data); // ✅ これが呼ばれてるかログで確認！
    }
    else
    {
        Debug.LogError($"❌ BallButton が取得できませんでした！");
    }
    }

    }
}