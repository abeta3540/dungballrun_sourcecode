using UnityEngine;

[CreateAssetMenu(fileName = "NewBall", menuName = "Ball/Create New Ball")]
public class BallData : ScriptableObject
{
    [Header("基本情報")]
    public string ballName = "DefaultBall";  // ✅ デフォルトボール名を設定
    public int unlockCost = 0;               // ✅ デフォルトボールは無料
    public Sprite ballSprite;                // ✅ ボールの見た目（アイコン）
    public int displayOrder = 0;             // ✅ 並び順の指定

    [Header("ビジュアル設定")]
    public Material ballMaterial;            // ✅ ボールのスキン（マテリアル）　以前使おうとしたけど失敗、一応残しているが使っていない

    // ✅ コンストラクタ的な役割（デフォルトボール用の初期値を提供）
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(ballName))
        {
            ballName = "DefaultBall";
        }
        if (unlockCost < 0)
        {
            unlockCost = 0;  // 負の値を防ぐ
        }
        if (displayOrder < 0)
        {
            displayOrder = 0; // 並び順の負の値を防ぐ
        }
    }
}
