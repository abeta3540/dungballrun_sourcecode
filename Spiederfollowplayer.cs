using UnityEngine;

public class Spiederfollowplayer : MonoBehaviour
{
    public Transform target; // フンのTransformを設定
    public float offsetFactor = 0.1f; // 距離調整用の倍率
    public float bodyTiltAngle = -35f; // 体の前傾角度
    public float rotationSpeed = 10f; // 回転スピード
    public float maxTurnAngle = 90f; // 左右最大傾き角度

    private Vector3 initialOffset; // 初期のフンとの距離
    private GameObject currentCharacter;
    private GameObject defaultCharacter;

    private PlayerController playerController; // ← 追加：プレイヤーからmoveInputをもらう

    void Start()
    {
        // 初期の相対位置を保存
        if (target == null)
        {
            Debug.LogError("ターゲット（フン）が設定されていません！");
            return;
        }

        initialOffset = transform.position - target.position;

        // ✅ PlayerControllerを取得（targetにアタッチされている前提）
        playerController = target.GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogError("PlayerController が target に見つかりません！");
        }

        // 初期キャラ取得（子にあるSandSpider）
        if (transform.childCount > 0)
        {
            defaultCharacter = transform.GetChild(0).gameObject;
        }

        UpdateCharacter(); // キャラ切り替え処理
    }

    void Update()
    {
        if (target == null || playerController == null) return;

        // ✅ 現在のmoveInput.xを取得して回転に反映
        float inputX = playerController.GetMoveInputX();

        // 距離補正
        float scale = target.localScale.x;
        Vector3 adjustedOffset = initialOffset.normalized * (scale * 1f) * offsetFactor;

        float heightOffset = Mathf.Sin(Mathf.Abs(bodyTiltAngle) * Mathf.Deg2Rad) * adjustedOffset.magnitude * 0.3f;
        Vector3 adjustedPosition = target.position + adjustedOffset;
        adjustedPosition.y -= heightOffset;
        transform.position = adjustedPosition;

        // 回転
        float targetYAngle = Mathf.Clamp(inputX * maxTurnAngle, -maxTurnAngle, maxTurnAngle);
        Quaternion targetRotation = Quaternion.Euler(bodyTiltAngle, 180f + targetYAngle, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void UpdateCharacter()
    {
        if (GameManager.Instance == null) return;

        string selectedCharacter = GameManager.Instance.GetSelectedCharacter();
        if (selectedCharacter == "SandSpider") return;

        GameObject newCharacterPrefab = GameManager.Instance.GetCharacterPrefab(selectedCharacter);
        CharacterData characterData = GameManager.Instance.GetCharacterData(selectedCharacter);
        if (newCharacterPrefab == null || characterData == null) return;

        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        currentCharacter = Instantiate(newCharacterPrefab, transform);
        currentCharacter.transform.localPosition = characterData.spawnOffsetPosition;
        currentCharacter.transform.localRotation = Quaternion.Euler(characterData.spawnRotationEuler);
        currentCharacter.transform.localScale = characterData.spawnScale;
    }
}
