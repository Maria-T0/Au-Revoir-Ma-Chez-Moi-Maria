using UnityEngine;

public static class InteractionAudio
{
    // Shared helper for safely playing sounds during object interactions.
    public static void Play(AudioSource audioSource, Vector3 position, Transform objectBeingDestroyed = null)
    {
        // Ignore missing audio and preserve sounds when their source object is destroyed.
        if (audioSource == null || audioSource.clip == null)
        {
            return;
        }

        if (objectBeingDestroyed != null && audioSource.transform.root == objectBeingDestroyed.root)
        {
            AudioSource.PlayClipAtPoint(audioSource.clip, position, audioSource.volume);
        }
        else
        {
            audioSource.PlayOneShot(audioSource.clip);
        }
    }
}
