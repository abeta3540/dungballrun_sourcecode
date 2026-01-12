using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class BGMPlayer : MonoBehaviour
{
    [Header("制御したいBGM AudioSource（任意・未設定なら自動取得）")]
    public List<AudioSource> bgmAudioSources = new List<AudioSource>();

    private bool lastMuteState;

    void Awake()
    {
        // 🔁 Fallback：未指定なら自分のAudioSourceを追加
        if (bgmAudioSources == null || bgmAudioSources.Count == 0)
        {
            AudioSource selfSource = GetComponent<AudioSource>();
            if (selfSource != null)
            {
                bgmAudioSources = new List<AudioSource> { selfSource };
                Debug.Log("[BGMPlayer] AudioSourceが指定されていなかったため、自動で自身のを使用しました。");
            }
            else
            {
                Debug.LogWarning("[BGMPlayer] AudioSourceが指定されておらず、GetComponentでも取得できませんでした。");
            }
        }
    }

    void Start()
    {
        lastMuteState = !MenuManager.IsBgmOn;
        ApplyMuteState(lastMuteState);
    }

    void Update()
    {
        bool currentMute = !MenuManager.IsBgmOn;
        if (currentMute != lastMuteState)
        {
            ApplyMuteState(currentMute);
            lastMuteState = currentMute;
        }
    }

    void ApplyMuteState(bool mute)
    {
        foreach (var source in bgmAudioSources)
        {
            if (source != null)
            {
                source.mute = mute;
            }
        }
    }
}
