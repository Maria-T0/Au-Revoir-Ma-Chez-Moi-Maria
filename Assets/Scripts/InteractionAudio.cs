using UnityEngine;

public static class InteractionAudio
{
    public static void Play(AudioSource audioSource, Vector3 position, Transform objectBeingDestroyed = null)
    {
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
