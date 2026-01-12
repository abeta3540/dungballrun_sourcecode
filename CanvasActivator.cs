using UnityEngine;
using UnityEngine.UI;

public class CanvasActivator : MonoBehaviour
{
    [Header("表示対象の Canvas")]
    public GameObject targetCanvas;

    public void ShowCanvas()
    {
        if (targetCanvas != null)
        {
            targetCanvas.SetActive(true);
        }
    }

    // 任意：他Canvasを非表示にしたい場合はここに追加してもOK
}
