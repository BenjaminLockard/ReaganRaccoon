
using UnityEngine;

public class Goal : MonoBehaviour
{
    private LoadNext loadNext;

    public string name;

    [Header("Minigame Timer")]
    public MinigameTimer minigameTimer;

    private bool goalReached = false;

    void Start()
    {
        loadNext = GetComponent<LoadNext>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (goalReached)
            return;

        if (other.gameObject.CompareTag("Player"))
        {
            goalReached = true;

            // Stop the timer immediately.
            if (minigameTimer != null)
            {
                minigameTimer.StopTimer();
            }

            Debug.Log("PLATFORMER WON - Goal reached!");

            // Original scene transition.
            loadNext.switchScene("switchback", name);
        }
    }
}
