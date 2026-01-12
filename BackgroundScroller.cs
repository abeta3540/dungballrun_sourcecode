using UnityEngine;
using UnityEngine.UI;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeedX = 0.05f;
    public float scrollSpeedY = 0.05f;

    private Material mat;

    void Start()
    {
        RawImage raw = GetComponent<RawImage>();
        if (raw != null)
        {
            mat = raw.material;
        }

        if (mat == null)
        {
            Debug.LogError("⚠️ Material が見つかりません（RawImageにマテリアルが割り当てられていない可能性あり）");
        }
    }

    void Update()
    {
        if (mat != null)
        {
            Vector2 offset = mat.mainTextureOffset;
            offset += new Vector2(scrollSpeedX, scrollSpeedY) * Time.deltaTime;
            offset.x %= 1f;
            offset.y %= 1f;
            mat.mainTextureOffset = offset;
        }
    }
}
