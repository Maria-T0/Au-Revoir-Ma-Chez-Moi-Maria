using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SimonSaysGame : MonoBehaviour
{
    [SerializeField] private SimonButton[] buttons;   // drag your 4 buttons here
    [SerializeField] private float startDelay = 3f;
    [SerializeField] private float sequenceStartPause = 2f;
    [SerializeField] private float flashDuration = 0.7f;
    [SerializeField] private float inputFlashDuration = 0.25f;
    [SerializeField] private float gapBetweenFlashes = 0.6f;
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
        sequence.Add(Random.Range(0, buttons.Length));
        playerIndex = 0;

        yield return PlaySequence();

        acceptingInput = true;
    }

    private IEnumerator PlaySequence()
    {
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
        if (!acceptingInput) return;

        StartCoroutine(ProcessButtonPress(index));
    }

    private IEnumerator ProcessButtonPress(int index)
    {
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
        yield return WaitForAudio(roundCompleteAudioSource);
        StartCoroutine(NextRound());
    }

    private IEnumerator RestartAfterFailure()
    {
        yield return WaitForAudio(failureAudioSource);
        yield return new WaitForSeconds(0.5f);
        sequence.Clear();
        StartCoroutine(NextRound());
    }

    private IEnumerator WaitForAudio(AudioSource audioSource)
    {
        if (audioSource != null)
        {
            while (audioSource.isPlaying)
            {
                yield return null;
            }
        }
    }
}