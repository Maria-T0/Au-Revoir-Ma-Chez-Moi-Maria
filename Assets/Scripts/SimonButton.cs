using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SimonButton : MonoBehaviour
{
    // Represents one clickable Simon Says button and its visual/audio feedback.
    [SerializeField] private Image overlayImage; // the image you have over the button
    [SerializeField] private AudioSource noteAudioSource;
    [SerializeField] private Color flashColor = new Color(1f, 1f, 1f, 0.6f);

    private bool usingButtonImage;
    private Color originalColor;

    private void Awake()
    {
        // Use the assigned overlay, or fall back to this button's Image component.
        if (overlayImage == null)
        {
            overlayImage = GetComponent<Image>();
            usingButtonImage = overlayImage != null;
        }

        if (overlayImage != null)
        {
            originalColor = overlayImage.color;

            if (!usingButtonImage)
            {
                overlayImage.enabled = false;
            }
        }
    }

    public IEnumerator Flash(float duration)
    {
        // Play the button note and show the flash color for the requested duration.
        if (noteAudioSource != null)
        {
            if (noteAudioSource.clip != null)
            {
                noteAudioSource.PlayOneShot(noteAudioSource.clip);
            }
            else
            {
                noteAudioSource.Play();
            }
        }

        if (overlayImage != null)
        {
            overlayImage.color = flashColor;

            if (!usingButtonImage)
            {
                overlayImage.enabled = true;
            }
        }

        yield return new WaitForSeconds(duration);

        if (overlayImage != null)
        {
            overlayImage.color = originalColor;

            if (!usingButtonImage)
            {
                overlayImage.enabled = false;
            }
        }
    }
}