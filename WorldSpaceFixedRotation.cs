using UnityEngine;

public class WorldSpaceFixedRotation : MonoBehaviour
{
    void LateUpdate()
    {
        // ワールド座標系で回転を固定
        transform.rotation = Quaternion.identity; // 回転を初期状態に固定
    }
            

}
