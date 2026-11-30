using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip moveSound;
    public AudioClip winSound;

    void Awake()
    {
       
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }

    public void PlayMoveSound()
    {
        if (moveSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(moveSound);
        }
    }

    public void PlayWinSound()
    {
        if (winSound != null && sfxSource != null)
            sfxSource.PlayOneShot(winSound);
    }
}