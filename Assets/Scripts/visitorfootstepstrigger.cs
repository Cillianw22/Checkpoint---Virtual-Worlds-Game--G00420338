using UnityEngine;

public class VisitorFootstepsTrigger : MonoBehaviour
{
    public AudioSource footstepSource;
    public string idleZoneTag = "IdleZone";

    private int idleZoneCount = 0;

    void Awake()
    {
        if (!footstepSource) footstepSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        // Start footsteps by default (unless already inside a zone)
        StartFootsteps();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(idleZoneTag)) return;

        idleZoneCount++;
        Debug.Log($"Entered IdleZone: {other.name} (count={idleZoneCount})");

        StopFootsteps();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(idleZoneTag)) return;

        idleZoneCount = Mathf.Max(0, idleZoneCount - 1);
        Debug.Log($"Exited IdleZone: {other.name} (count={idleZoneCount})");

        if (idleZoneCount == 0)
            StartFootsteps();
    }

    void StartFootsteps()
    {
        if (!footstepSource) return;

        // IMPORTANT: for walking loops, the AudioSource should have Loop enabled
        if (!footstepSource.isPlaying)
            footstepSource.Play();
    }

    void StopFootsteps()
    {
        if (!footstepSource) return;

        if (footstepSource.isPlaying)
            footstepSource.Stop();
    }
}
