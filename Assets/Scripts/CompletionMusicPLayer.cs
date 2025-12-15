using UnityEngine;

public class CompletionMusicPlayer : MonoBehaviour
{
    public AudioSource musicSource;
    private bool hasPlayed = false;

    void Awake()
    {
        if (!musicSource)
            musicSource = GetComponent<AudioSource>();
    }

    public void PlayCompletionMusic()
    {
        if (hasPlayed) return;

        hasPlayed = true;
        musicSource.Play();
    }
}
