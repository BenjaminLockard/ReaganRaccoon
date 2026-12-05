
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class RewardSound : MonoBehaviour
{
    [Header("Sound Settings")]
    public float soundDelay = 1.2f;

    private AudioSource audioSource;
    private Coroutine soundRoutine;

    void OnEnable()
    {
        audioSource = GetComponent<AudioSource>();

        soundRoutine = StartCoroutine(PlayRewardSound());
    }

    IEnumerator PlayRewardSound()
    {
        yield return new WaitForSecondsRealtime(soundDelay);

        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }

        soundRoutine = null;
    }

    void OnDisable()
    {
        if (soundRoutine != null)
        {
            StopCoroutine(soundRoutine);
            soundRoutine = null;
        }

        if (audioSource != null)
            audioSource.Stop();
    }
}
