using UnityEngine;
using UnityEngine.UI;

public class ComicPanelHighlighter : MonoBehaviour
{
    [Header("カメラが寄っていく対象のパネル（コマ）")]
    public Transform[] comicPanels;

    [Header("各パネルにかぶせる暗いImage（オーバーレイ）")]
    public Image[] panelOverlays;

    [Header("カメラの参照")]
    public Transform cameraTransform;

    [Header("カメラ寄りの速さ")]
    public float cameraMoveSpeed = 5f;

    [Header("暗くするアルファ値")]
    [Range(0f, 1f)] public float dimAlpha = 0.6f;

    private int currentPanelIndex = -1;
    private bool isCameraMoving = false;
    private Vector3 targetCameraPosition;

    void Start()
    {
        // 最初の状態：全て暗くする
        for (int i = 0; i < panelOverlays.Length; i++)
        {
            if (panelOverlays[i] != null)
            {
                Color c = panelOverlays[i].color;
                c.a = dimAlpha;
                panelOverlays[i].color = c;
            }
        }

        // 最初のコマを表示
        AdvancePanel();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // タップ or クリック検知
        {
            AdvancePanel();
        }

        if (isCameraMoving && cameraTransform != null)
        {
            cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetCameraPosition, Time.deltaTime * cameraMoveSpeed);

            if (Vector3.Distance(cameraTransform.position, targetCameraPosition) < 0.01f)
            {
                cameraTransform.position = targetCameraPosition;
                isCameraMoving = false;
            }
        }
    }

    public void AdvancePanel()
    {
        if (currentPanelIndex + 1 >= comicPanels.Length) return;

        currentPanelIndex++;

        // カメラ移動
        if (cameraTransform != null && comicPanels[currentPanelIndex] != null)
        {
            targetCameraPosition = comicPanels[currentPanelIndex].position;
            isCameraMoving = true;
        }

        // ハイライト更新
        for (int i = 0; i < panelOverlays.Length; i++)
        {
            if (panelOverlays[i] != null)
            {
                Color c = panelOverlays[i].color;
                c.a = (i == currentPanelIndex) ? 0f : dimAlpha;
                panelOverlays[i].color = c;
            }
        }
    }
}
