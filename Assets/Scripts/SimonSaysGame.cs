using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SimonSaysGame : MonoBehaviour
{
    // Controls the Simon Says sequence, round progression, sounds, and puzzle completion.
    [SerializeField] private SimonButton[] buttons;   // drag your 4 buttons here
    [SerializeField] private float startDelay = 3f;
    [SerializeField] private float sequenceStartPause = 0.5f;
    [SerializeField] private float flashDuration = 0.5f;
    [SerializeField] private float inputFlashDuration = 0.25f;
    [SerializeField] private float gapBetweenFlashes = 0.25f;
    [SerializeField] private float roundCompletePause = 0.25f;
    [SerializeField] private AudioSource roundCompleteAudioSource;
    [SerializeField] private AudioSource failureAudioSource;
    [SerializeField] private GameObject simonCanvas;

    private const int MaxRounds = 5;

    private List<int> sequence = new List<int>();
    private int playerIndex;
    private bool acceptingInput = false;
    private playerMovement playerMovement;
    private bool startupStarted;

    public void BeginAfterDelay()
    {
        // Called when the memory-box UI opens; the preview runs before the first round.
        if (startupStarted)
        {
            return;
        }

        startupStarted = true;
        WireButtonClicks();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(StartAfterDelay());
    }

    private IEnumerator StartAfterDelay()
    {
        // Show random button flashes during startup while input remains disabled.
        float endTime = Time.time + startDelay;

        while (Time.time < endTime)
        {
            if (buttons != null && buttons.Length > 0)
            {
                int randomButton = Random.Range(0, buttons.Length);
                yield return buttons[randomButton].Flash(flashDuration);
            }

            float remainingTime = endTime - Time.time;
            if (remainingTime > 0f)
            {
                yield return new WaitForSeconds(Mathf.Min(gapBetweenFlashes, remainingTime));
            }
        }

        StartGame();
    }

    private void StartGame()
    {
        // Reset progress and begin the first round after the battery requirement is met.
        if (!BatteryEnabled.isBatteryCollected)
        {
            return;
        }

        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<playerMovement>();
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementLocked(true);
        }

        sequence.Clear();
        StartCoroutine(NextRound());
    }

    private void WireButtonClicks()
    {
        // Connect each UI Button automatically so scene OnClick events are not required.
        if (buttons == null)
        {
            return;
        }

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null)
            {
                continue;
            }

            Button button = buttons[i].GetComponent<Button>();
            if (button != null)
            {
                int buttonIndex = i;
                button.onClick.AddListener(() => OnButtonPressed(buttonIndex));
            }
        }
    }

    private IEnumerator NextRound()
    {
        // Add one random button and play the complete sequence back to the player.
        sequence.Add(Random.Range(0, buttons.Length));
        playerIndex = 0;

        yield return PlaySequence();

        acceptingInput = true;
    }

    private IEnumerator PlaySequence()
    {
        // Display the sequence one button at a time while input is disabled.
        acceptingInput = false;              // lock input during playback
        yield return new WaitForSeconds(sequenceStartPause);

        foreach (int index in sequence)
        {
            yield return buttons[index].Flash(flashDuration);
            yield return new WaitForSeconds(gapBetweenFlashes);
        }
    }

    // Called by each button's OnClick (or via pointer handlers)
    public void OnButtonPressed(int index)
    {
        // Receive the player's button choice and provide immediate feedback.
        if (!acceptingInput) return;

        StartCoroutine(ProcessButtonPress(index));
    }

    private IEnumerator ProcessButtonPress(int index)
    {
        // Flash the selected button, then compare it with the expected sequence value.
        acceptingInput = false;
        yield return buttons[index].Flash(inputFlashDuration);

        if (index == sequence[playerIndex])
        {
            playerIndex++;
            if (playerIndex >= sequence.Count)
            {
                acceptingInput = false;
                if (roundCompleteAudioSource != null)
                {
                    roundCompleteAudioSource.Play();
                }

                if (sequence.Count >= MaxRounds)
                {
                    if (playerMovement != null)
                    {
                        playerMovement.SetMovementLocked(false);
                    }

                    MemoryBox memoryBox = FindAnyObjectByType<MemoryBox>();
                    if (memoryBox != null)
                    {
                        memoryBox.CompleteSimonSays();
                    }

                    if (simonCanvas != null)
                    {
                        simonCanvas.SetActive(false);
                    }

                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;

                    yield break;
                }

                StartCoroutine(NextRoundAfterAudio());
            }
            else
            {
                acceptingInput = true;
            }
        }
        else
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        // Play the failure sound, clear progress, and restart from round one.
        acceptingInput = false;
        if (playerMovement != null)
        {
            playerMovement.SetMovementLocked(true);
        }

        if (failureAudioSource != null)
        {
            failureAudioSource.Play();
        }

        StartCoroutine(RestartAfterFailure());
    }

    private IEnumerator NextRoundAfterAudio()
    {
        // Give feedback briefly, then begin the next round.
        yield return new WaitForSeconds(roundCompletePause);
        StartCoroutine(NextRound());
    }

    private IEnumerator RestartAfterFailure()
    {
        // Pause after the failure sound before starting the new sequence.
        yield return WaitForAudio(failureAudioSource);
        yield return new WaitForSeconds(0.5f);
        sequence.Clear();
        StartCoroutine(NextRound());
    }

    private IEnumerator WaitForAudio(AudioSource audioSource)
    {
        // Wait until an optional audio source has finished playing.
        if (audioSource != null)
        {
            while (audioSource.isPlaying)
            {
                yield return null;
            }
        }
    }
}