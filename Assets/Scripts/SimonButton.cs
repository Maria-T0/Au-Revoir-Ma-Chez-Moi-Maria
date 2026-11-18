using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SimonButton : MonoBehaviour
{
    [SerializeField] private Image overlayImage; // the image you have over the button
    [SerializeField] private AudioSource noteAudioSource;
    [SerializeField] private Color flashColor = new Color(1f, 1f, 1f, 0.6f);

    private void Awake()
    {
        if (overlayImage != null) overlayImage.enabled = false;
    }

    public IEnumerator Flash(float duration)
    {
        if (noteAudioSource != null)
        {
            noteAudioSource.Play();
        }

        overlayImage.color = flashColor;
        overlayImage.enabled = true;
        yield return new WaitForSeconds(duration);
        overlayImage.enabled = false;
    }
}