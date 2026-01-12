using UnityEngine;
using UnityEngine.SceneManagement;

public class WallClimbTrigger : MonoBehaviour
{
    public float climbSpeed = 3f;
    public float climbDuration = 3f;
    public GameObject bossPrefab;
    public Transform bossSpawnPoint;
    public Transform cameraTargetDuringClimb;
    public float cameraLerpSpeed = 2f;
    public float cameraClimbDistance = 10f;
    public float lateralMoveMultiplier = 1.8f;

    private bool isClimbing = false;
    private float climbTimer = 0f;
    private Rigidbody playerRb;
    private GameObject player;
    private PlayerController playerController;
    private Transform mainCameraTransform;
    private Vector3 cameraStartPos;
    private Quaternion cameraStartRot;
    private GoalCameraController cameraController;

    void Start()
    {
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
            cameraController = Camera.main.GetComponent<GoalCameraController>();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("[WallClimbTrigger] OnCollisionEnter 発火");
        Debug.Log($"[WallClimbTrigger] 接触した相手のタグ: {collision.gameObject.tag}");
        Debug.Log($"[WallClimbTrigger] isClimbing 状態: {isClimbing}");

        if (!isClimbing && collision.gameObject.CompareTag("Player"))
        {
            if (gameObject.CompareTag("Building"))
            {
                Debug.Log("[WallClimbTrigger] 自身がBuildingタグ → 登り開始");

                player = collision.gameObject;
                playerRb = player.GetComponent<Rigidbody>();
                playerController = player.GetComponent<PlayerController>();
                isClimbing = true;
                climbTimer = 0f;

                if (playerRb != null)
                {
                    Debug.Log("[WallClimbTrigger] Rigidbody設定中");
                    playerRb.linearVelocity = Vector3.zero;
                    playerRb.useGravity = false;
                    playerRb.constraints = RigidbodyConstraints.FreezeRotation;
                }

                // ✅ PlayerControllerは無効化しない（Update内のスワイプ用に）
                Debug.Log("[WallClimbTrigger] PlayerControllerは有効のまま（スワイプ保持）");

                if (mainCameraTransform != null && cameraTargetDuringClimb != null)
                {
                    Debug.Log("[WallClimbTrigger] カメラ移行設定");
                    cameraStartPos = mainCameraTransform.position;
                    cameraStartRot = mainCameraTransform.rotation;
                    if (cameraController != null)
                    {
                        cameraController.EnableClimbMode(cameraTargetDuringClimb, cameraClimbDistance);
                    }
                }
            }
            else
            {
                Debug.Log("[WallClimbTrigger] このオブジェクトはBuildingタグではないため無視");
            }
        }
        else
        {
            Debug.Log("[WallClimbTrigger] プレイヤーでないか、すでに登っている状態のため無視");
        }
    }

    void FixedUpdate()
    {
        if (isClimbing && player != null && playerRb != null)
        {
            climbTimer += Time.fixedDeltaTime;
            Debug.Log($"[WallClimbTrigger] 登り中: {climbTimer}/{climbDuration}");

            Vector3 wallNormal = -transform.forward;
            Vector3 climbDirection = Vector3.up + wallNormal * 0.5f;
            Vector3 moveVector = climbDirection.normalized * climbSpeed * Time.fixedDeltaTime;

            // ✅ 新InputSystemとタイミング差への対策：PlayerController or fallback でスワイプ取得
            float horizontal = 0f;

            if (playerController != null)
            {
                horizontal = playerController.GetMoveInputX();
            }

            // 🔁 Android対策：もしhorizontalが0のままならタッチ直接チェック
            if (horizontal == 0f && Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Moved)
                {
                    float deltaX = touch.deltaPosition.x;
                    if (Mathf.Abs(deltaX) > 5f)
                    {
                        horizontal = Mathf.Sign(deltaX);
                        Debug.Log($"📱 [WallClimbTrigger] スワイプ直接検出: horizontal = {horizontal}");
                    }
                }
            }

            Vector3 lateralMove = player.transform.right * horizontal * climbSpeed * lateralMoveMultiplier * Time.fixedDeltaTime;
            moveVector += lateralMove;

            Debug.Log($"[WallClimbTrigger] 移動ベクトル: {moveVector}");
            playerRb.MovePosition(playerRb.position + moveVector);

            if (cameraController != null)
            {
                cameraController.UpdateClimbCameraPosition();
            }

            if (climbTimer >= climbDuration)
            {
                Debug.Log("[WallClimbTrigger] 登り完了");
                EndClimb();
            }
        }
    }

    void EndClimb()
    {
        Debug.Log("[WallClimbTrigger] EndClimb 呼び出し");
        isClimbing = false;

        if (playerRb != null)
        {
            playerRb.useGravity = true;
            playerRb.constraints = RigidbodyConstraints.None;
        }

        if (playerController != null)
        {
            playerController.DisableForwardForceTemporarily();
        }

        if (cameraController != null)
        {
            cameraController.DisableClimbMode();
        }

        if (bossPrefab != null && bossSpawnPoint != null)
        {
            Debug.Log("[WallClimbTrigger] ボスを生成");
            Instantiate(bossPrefab, bossSpawnPoint.position, bossSpawnPoint.rotation);
        }

        Debug.Log("🧩‍♂️ ビルの頂上に到達 → ボス登場！");
    }
}
