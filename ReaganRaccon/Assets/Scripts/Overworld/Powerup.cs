
using System.Collections;
using UnityEngine;

public class Powerup : MonoBehaviour
{
    public string id;
    public bool active = true;
    private bool consumed = false;

    public GameObject reaganBody;
    public ReaganControls reaganControls;
    public MoneyManager moneyManager;
    public TimeManager timeManager;
    public UIManager uiManager;

    private SpriteRenderer spriteRenderer;

    public AudioSource audioSource;
    public AudioClip powerupSound;

    // Behavior tracking
    private float behaviorTimer = 0f;

    // Cotton-specific tracking
    private float cottonPhaseTimer = 0f;
    private int cottonPhase = 0;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (active &&
            collision.CompareTag("Reagan") &&
            !reaganControls.iFrames)
        {
            powerupBehavior();

            audioSource.PlayOneShot(powerupSound, 0.8f);

            active = false;
            spriteRenderer.enabled = false;
        }
    }

    public void powerupBehavior()
    {

        consumed = true;

        switch (id)
        {
            case "kibble":
                StartKibble();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Kibble", "Dogs will ignore you", 15f));
                break;

            case "sandwich":
                break;

            case "caramel":
                StartCaramel();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Honey", "Drop less money", 30f));
                break;

            case "cotton":
                StartCotton();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Donut", "Turbo mode", 14f));
                break;

            case "wine":
                StartWine();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Margarita", "Money Multiplier", 30f));
                break;

            case "coffee":
                StartCoffee();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Black Coffee", "Faster movement", 30f));
                break;

            case "tea":
                behaviorTea();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Herbal Tea", "+15 seconds time", 5f));
                break;

            case "soda":
                StartSoda();
                StartCoroutine(uiManager.PowerupDisplay(
                    "Grape Soda", "Move slow, better dashes", 15f));
                break;

            case "pills":
                break;
        }
    }

    // ==========================================
    // START BEHAVIORS
    // ==========================================

    public void StartKibble()
    {
        reaganControls.kibble = true;
        behaviorTimer = 15f;
    }

    public void StartCaramel()
    {
        reaganControls.caramel = true;
        behaviorTimer = 30f;
    }

    public void StartWine()
    {
        moneyManager.wine = true;
        behaviorTimer = 30f;
    }

    public void StartCoffee()
    {
        reaganControls.maxSpeed += 3.5f;
        reaganControls.acceleration += 7.5f;

        behaviorTimer = 30f;
    }

    public void StartSoda()
    {
        reaganControls.soda = true;

        reaganControls.maxSpeed -= 3.5f;
        reaganControls.dashSpeed += 2f;
        reaganControls.deceleration -= 2.5f;
        reaganControls.dashCooldown -= 0.5f;

        behaviorTimer = 15f;
    }

    public void StartCotton()
    {
        cottonPhase = 0;
        cottonPhaseTimer = 2f;
    }

    public void behaviorTea()
    {
        timeManager.ChangeTime(30);
    }

    // ==========================================
    // END BEHAVIORS
    // ==========================================

    public void EndBehavior()
    {
        switch (id)
        {
            case "kibble":
                reaganControls.kibble = false;
                break;

            case "caramel":
                reaganControls.caramel = false;
                break;

            case "wine":
                moneyManager.wine = false;
                break;

            case "coffee":
                reaganControls.maxSpeed -= 3.5f;
                reaganControls.acceleration -= 7.5f;
                break;

            case "soda":
                reaganControls.soda = false;

                reaganControls.maxSpeed += 3.5f;
                reaganControls.dashSpeed -= 2f;
                reaganControls.deceleration += 2.5f;
                reaganControls.dashCooldown += 0.5f;
                break;
        }
        behaviorTimer = 0f;
    }

    // ==========================================
    // COTTON BEHAVIOR
    // ==========================================

    private void UpdateCotton()
    {
        cottonPhaseTimer -= Time.deltaTime;

        if (cottonPhaseTimer > 0f)
            return;

        switch (cottonPhase)
        {
            // Initial 2-second delay
            case 0:
                reaganControls.kibble = true;
                reaganControls.soda = true;

                reaganControls.maxSpeed += 7.5f;
                reaganControls.deceleration += 7.5f;
                reaganControls.acceleration += 7.5f;
                reaganControls.dashSpeed += 7.5f;

                cottonPhase = 1;
                cottonPhaseTimer = 8f;
                break;

            // First 8 seconds end
            case 1:
                reaganControls.kibble = false;
                reaganControls.soda = false;

                reaganControls.maxSpeed -= 12.5f;
                reaganControls.deceleration -= 15f;
                reaganControls.acceleration -= 7.5f;
                reaganControls.dashSpeed -= 12.5f;

                cottonPhase = 2;
                cottonPhaseTimer = 4f;
                break;

            // Final 4 seconds end
            case 2:
                reaganControls.maxSpeed += 5f;
                reaganControls.deceleration += 7.5f;
                reaganControls.dashSpeed += 5f;

                cottonPhase = 3;
                break;
            case 3:
                consumed = false;
                break;
        }
    }

    // ==========================================
    // UPDATE
    // ==========================================

    private void Update()
    {
        if (consumed) {
            if (id == "cotton")
            {
                UpdateCotton();
            }
            else if (behaviorTimer > 0f)
            {
                behaviorTimer -= Time.deltaTime;

                if (behaviorTimer <= 0f)
                {
                    EndBehavior();
                    consumed = false;
                }
            }
        }
    }

    // ==========================================
    // INITIALIZATION
    // ==========================================

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = active;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }
}
