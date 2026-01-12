using UnityEngine;
using System.Collections;

public class BGMController : MonoBehaviour
{
    public AudioSource bgm1; // 最初のBGM
    public AudioSource bgm2; // 時間差で再生するBGM
    public float delayTime = 2.5f; // 2秒後に再生

    void Start()
    {
        if (bgm1 != null) bgm1.Play();
        StartCoroutine(PlaySecondBGM());
    }

    IEnumerator PlaySecondBGM()
    {
        yield return new WaitForSeconds(delayTime);
        if (bgm2 != null) bgm2.Play();
    }
}