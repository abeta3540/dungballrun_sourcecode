using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq; // ← これを追加

public class CharacterSelectManager : MonoBehaviour
{
    public TextMeshProUGUI pointText;
    public GameObject characterButtonPrefab;
    public Transform characterListContainer;
    public CharacterData[] characterDataList; // キャラ情報のリスト

    void Start()
    {
        UpdatePointUI();
        CreateCharacterButtons();
    }

    public void UpdatePointUI()
    {
        pointText.text = $"Point: {GameManager.Instance.totalPoints}";
    }

    private void CreateCharacterButtons()
    {
        // ⭐ 並び順を `displayOrder` でソート ⭐
        var sortedCharacters = characterDataList.OrderBy(data => data.displayOrder).ToArray();
        
        foreach (var data in characterDataList)
        {
            GameObject buttonObj = Instantiate(characterButtonPrefab, characterListContainer);
            CharacterButton charButton = buttonObj.GetComponent<CharacterButton>();
            charButton.SetCharacterData(data);

        }
    }

     private void SelectCharacter(CharacterData character)
    {
        Debug.Log($"キャラクター選択: {character.characterName}");

        // 選択したキャラの名前を保存
        PlayerPrefs.SetString("SelectedCharacter", character.characterName);
        PlayerPrefs.Save();

        // `GameManager` に選択情報を渡す（シーンをまたぐため）
        GameManager.Instance.SetSelectedCharacter(character.characterName);
    }

    public void RefreshAllCharacterButtons()
    {
    CharacterButton[] allButtons = FindObjectsByType<CharacterButton>(FindObjectsSortMode.None);
    foreach (var btn in allButtons)
    {
        btn.SetCharacterData(btn.characterData); // characterData は public にしてある
    }
    }

}