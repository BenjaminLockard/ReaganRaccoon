
using UnityEngine;
using System.Collections;

public class MashingEffects : MonoBehaviour
{
    [Header("Minigame References")]
    public MashingMinigame mashingMinigame;
    public MinigameTimer minigameTimer;

    [Header("Animation Objects")]
    public Transform hand;
    public Transform button;

    [Header("Animation Settings")]
    public float handPressDistance = 0.3f;
    public float buttonPressDistance = 0.08f;
    public float pressDuration = 0.08f;

    private float previousCount;
    private bool gameWon;

    private Vector3 handOriginalPosition;
    private Vector3 buttonOriginalPosition;

    private Coroutine pressRoutine;

    void Start()
    {
        if (mashingMinigame == null)
        {
            Debug.LogError("Mashing Minigame not assigned!");
            enabled = false;
            return;
        }

        previousCount = mashingMinigame.timesToMash;

        if (hand != null)
            handOriginalPosition = hand.localPosition;

        if (button != null)
            buttonOriginalPosition = button.localPosition;
    }

    void LateUpdate()
    {
        if (gameWon || mashingMinigame == null)
            return;

        float currentCount = mashingMinigame.timesToMash;

        if (currentCount < previousCount)
        {
            if (pressRoutine != null)
                StopCoroutine(pressRoutine);

            pressRoutine = StartCoroutine(PressButton());
        }

        previousCount = currentCount;

        if (currentCount <= 0f)
        {
            gameWon = true;

            if (minigameTimer != null)
                minigameTimer.StopTimer();

            Debug.Log("MASHING COMPLETE - Timer stopped!");
        }
    }

    IEnumerator PressButton()
    {
        if (hand != null)
        {
            hand.localPosition = handOriginalPosition
                + Vector3.down * handPressDistance;
        }

        if (button != null)
        {
            button.localPosition = buttonOriginalPosition
                + Vector3.down * buttonPressDistance;
        }

        yield return new WaitForSecondsRealtime(
            pressDuration);

        if (hand != null)
            hand.localPosition = handOriginalPosition;

        if (button != null)
            button.localPosition = buttonOriginalPosition;

        pressRoutine = null;
    }
}
