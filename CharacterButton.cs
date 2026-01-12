using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CharacterButton : MonoBehaviour
{
    public Image characterImage;
    public TextMeshProUGUI characterNameText;
    public TextMeshProUGUI costText;
    public AudioClip unlockSE;
    public AudioClip selectSE;
    private AudioSource audioSource;


    [HideInInspector] public CharacterData characterData;

    private Button button;
    private Coroutine blinkCoroutine;

    void Awake()
    {
        button = GetComponent<Button>();
        audioSource = GetComponent<AudioSource>();
    }

    public void SetCharacterData(CharacterData data)
    {
        characterData = data;

        characterNameText.text = data.characterName;
        characterImage.sprite = data.characterSprite;

        button.onClick.RemoveAllListeners();

        bool isUnlocked = GameManager.Instance.IsCharacterUnlocked(characterData.characterName);
        bool isSelected = GameManager.Instance.GetSelectedCharacter() == characterData.characterName;

        if (isUnlocked)
        {
            costText.text = isSelected ? "Selected" : "Unlocked";
            button.interactable = true;
            button.onClick.AddListener(() => SelectCharacter());

            if (isSelected)
            {
                if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
                blinkCoroutine = StartCoroutine(BlinkCharacterImage());
            }
            else
            {
                if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
                characterImage.color = Color.white;
            }
        }
        else
        {
            costText.text = $"{characterData.unlockCost} P";
            characterImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
            button.interactable = true;
            button.onClick.AddListener(() => UnlockCharacter());

            if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        }
    }

    private IEnumerator BlinkCharacterImage()
    {
        float duration = 1f;
        Color baseColor = Color.white;

        while (true)
        {
            float t = (Mathf.Sin(Time.time * Mathf.PI * 2 / duration) + 1f) / 2f;
            float alpha = Mathf.Lerp(0.5f, 1f, t); // 明るさ変化
            characterImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            yield return null;
        }
    }

    private void UnlockCharacter()
    {
        if (GameManager.Instance == null) return;

        bool success = GameManager.Instance.UnlockCharacter(characterData.characterName, characterData.unlockCost);

        if (success)
        {
            PlaySE(unlockSE);
            characterImage.color = Color.white;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectCharacter());
            FindFirstObjectByType<CharacterSelectManager>().UpdatePointUI();
            FindFirstObjectByType<CharacterSelectManager>().RefreshAllCharacterButtons();
        }
    }

    private void SelectCharacter()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.SetSelectedCharacter(characterData.characterName);
        FindFirstObjectByType<CharacterSelectManager>().RefreshAllCharacterButtons();

        PlaySE(selectSE);

    }

   private void PlaySE(AudioClip clip)
    {
    if (clip == null)
    {
        Debug.LogWarning("[PlaySE] 再生しようとした AudioClip が null です！");
        return;
    }

    if (audioSource == null)
    {
        Debug.LogError("[PlaySE] AudioSource が取得できていません！");
        return;
    }

    audioSource.PlayOneShot(clip);
    Debug.Log($"[PlaySE] SE を再生しました → {clip.name}");
    }
}
