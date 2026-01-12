using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character/Create New Character")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public int unlockCost;
    public Sprite characterSprite;
    public GameObject characterPrefab;
    public RuntimeAnimatorController animatorController;

    // 🎯 追加：プレイヤーとして生成するときのローカル位置・回転・スケール
    public Vector3 spawnOffsetPosition;
    public Vector3 spawnRotationEuler;
    public Vector3 spawnScale = Vector3.one;

    public int displayOrder;

    // ✨ 追加：キャラごとの glowFrame スプライト
    public Sprite glowFrameSprite;
}
