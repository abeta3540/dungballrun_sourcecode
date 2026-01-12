using UnityEngine;
using System.Collections;

public class EndingAudioController : MonoBehaviour
{
    [Header("音声（SE）：虫キャラのセリフなど")]
    public AudioClip voiceClip;
    public float voiceDelay = 0f; // SEを何秒後に再生するか

    [Header("BGM：ハッピー再会の音楽")]
    public AudioClip bgmClip;
    public float bgmDelay = 2.0f;

    private AudioSource voiceSource;
    private AudioSource bgmSource;

    void Start()
    {
        // 音声SE用 AudioSource
        voiceSource = gameObject.AddComponent<AudioSource>();
        voiceSource.playOnAwake = false;
        voiceSource.clip = voiceClip;

        // BGM用 AudioSource（ループ設定あり）
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.playOnAwake = false;
        bgmSource.clip = bgmClip;
        bgmSource.loop = true;

        // SEとBGMをそれぞれ遅延再生（MenuManagerの設定に従う）
        if (voiceClip != null && MenuManager.IsBgmOn)
        {
            StartCoroutine(PlayVoiceWithDelay(voiceDelay));
        }
        else if (voiceClip != null)
        {
            Debug.Log("🔇 SE再生スキップ（BGM OFF）");
        }

        if (bgmClip != null && MenuManager.IsBgmOn)
        {
            StartCoroutine(PlayBGMWithDelay(bgmDelay));
        }
        else if (bgmClip != null)
        {
            Debug.Log("🔇 BGM再生スキップ（BGM OFF）");
        }
    }

    private IEnumerator PlayVoiceWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        voiceSource.Play();
        Debug.Log("🎙 SE（セリフ）を再生しました！");
    }

    private IEnumerator PlayBGMWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        bgmSource.Play();
        Debug.Log("🎵 BGM を再生しました！");
    }
}
