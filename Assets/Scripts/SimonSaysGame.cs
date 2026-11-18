using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SimonSaysGame : MonoBehaviour
{
    [SerializeField] private SimonButton[] buttons;   // drag your 4 buttons here
    [SerializeField] private Text statusText;         // or TMP_Text if using TextMeshPro
    [SerializeField] private float flashDuration = 0.4f;
    [SerializeField] private float gapBetweenFlashes = 0.2f;

    private List<int> sequence = new List<int>();
    private int playerIndex;
    private bool acceptingInput = false;
    private playerMovement playerMovement;

    public void StartGame()
    {
        if (!BatteryEnabled.isBatteryCollected)
        {
            statusText.text = "Insert the battery first.";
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

    private IEnumerator NextRound()
    {
        sequence.Add(Random.Range(0, buttons.Length));
        playerIndex = 0;

        statusText.text = "Watch...";
        yield return PlaySequence();

        statusText.text = "Your turn!";
        acceptingInput = true;
    }

    private IEnumerator PlaySequence()
    {
        acceptingInput = false;              // lock input during playback
        yield return new WaitForSeconds(1f); // small pause before showing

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

        StartCoroutine(buttons[index].Flash(flashDuration));

        if (index == sequence[playerIndex])
        {
            playerIndex++;
            if (playerIndex >= sequence.Count)
            {
                acceptingInput = false;
                statusText.text = "Correct!";
                StartCoroutine(NextRound());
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
            playerMovement.SetMovementLocked(false);
        }
        statusText.text = $"Wrong! You reached level {sequence.Count}. Tap Start to retry.";
    }
}