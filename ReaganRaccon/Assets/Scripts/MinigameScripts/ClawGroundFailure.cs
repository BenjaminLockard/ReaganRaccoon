
using UnityEngine;

public class ClawGroundFailure : MonoBehaviour
{
    public static bool ClawFailed { get; private set; }

    private bool resultDecided = false;

    void Awake()
    {
        ClawFailed = false;
        resultDecided = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore collisions after winning or losing.
        if (resultDecided)
            return;

        // Player catches a prize.
        if (other.CompareTag("Prize"))
        {
            ClawFailed = false;
            resultDecided = true;

            Debug.Log("CLAW WON - Reward allowed!");
        }

        // Player hits the ground without a prize.
        else if (other.CompareTag("Lose"))
        {
            ClawFailed = true;
            resultDecided = true;

            Debug.Log("CLAW LOST - Reward blocked!");
        }
    }

    public static void ResetResult()
    {
        ClawFailed = false;
    }
}

