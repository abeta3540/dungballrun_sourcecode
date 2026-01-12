using UnityEngine;

public class FollowPosition : MonoBehaviour
{
    public Transform target; // 親オブジェクト
    public float yOffsetPerScale = 0.5f; // スケールに応じて上がる係数（インスペクタで調整可能）

    private Vector3 initialOffset;

    void Start()
    {
        initialOffset = transform.position - target.position;
    }

    void LateUpdate()
    {
        float targetScale = Mathf.Abs(target.localScale.x);
        Vector3 offset = initialOffset + new Vector3(0, targetScale * yOffsetPerScale, 0);
        transform.position = target.position + offset;
    }
}
