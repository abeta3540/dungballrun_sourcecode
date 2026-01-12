using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectFitter : MonoBehaviour
{
    [Tooltip("基準アスペクト比（9:16 = 0.5625）")]
    public float targetAspectRatio = 9f / 16f;

    [Tooltip("Field of Viewを補正する（Perspectiveカメラ用）")]
    public bool adjustFieldOfView = true;

    [Tooltip("カメラFOVの基準値（通常時の見え方に合わせる）")]
    public float baseFOV = 60f;

    private void Start()
    {
        Camera cam = GetComponent<Camera>();
        float currentAspect = (float)Screen.width / Screen.height;

        if (adjustFieldOfView && !cam.orthographic)
        {
            // FOVを比率に応じてスケール調整（中央基準で寄り・引き調整）
            float scale = targetAspectRatio / currentAspect;
            cam.fieldOfView = baseFOV * scale;
        }
        else
        {
            // Orthographicカメラの場合：高さ基準でスケール（未使用なら無視OK）
            cam.orthographicSize *= targetAspectRatio / currentAspect;
        }
    }
}
