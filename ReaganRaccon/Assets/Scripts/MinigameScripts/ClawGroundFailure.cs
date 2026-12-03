
using UnityEngine;

public class ClawGroundFailure : MonoBehaviour
{
    public ClawMinigame claw;
    public MinigameFailure minigameFailure;

    private bool failureTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (failureTriggered || claw == null)
            return;

        if (other.GetComponentInParent<ClawMinigame>() != claw)
            return;

        if (minigameFailure == null)
        {
            Debug.LogWarning("MinigameFailure not assigned!");
            return;
        }

        failureTriggered = true;

        Debug.Log("CLAW HIT GROUND!");

        minigameFailure.TriggerFailure();
    }
}

