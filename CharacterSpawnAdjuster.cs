using UnityEngine;

public class CharacterSpawnAdjuster : MonoBehaviour
{
    void Start()
    {
        string selectedName = GameManager.Instance.GetSelectedCharacter();
        CharacterData data = GameManager.Instance.GetCharacterData(selectedName);

        if (data != null)
        {
            // ✅ 向きの適用（後ろ向きなど）
            transform.rotation = Quaternion.Euler(data.spawnRotationEuler);

            // ✅ 必要なら位置の調整も
            transform.position += data.spawnOffsetPosition;

             // ✅ スケールの調整（ここが追加ポイント！）
            transform.localScale = data.spawnScale;


            Debug.Log($"🧭 {selectedName} に spawnRotation と Offset を適用しました！");
        }
    }
}
