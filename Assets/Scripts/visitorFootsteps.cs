using UnityEngine;

public class VisitorFootsteps : MonoBehaviour
{
    public Animator animator;
    public AudioSource footstepSource;

    void Update()
    {
        bool isWalking = animator.GetBool("isWalking");

        if (isWalking)
        {
            if (!footstepSource.isPlaying)
                footstepSource.Play();
        }
        else
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
        }
    }
}
