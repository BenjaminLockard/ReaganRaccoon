
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;

public class MainMenuNavigation : MonoBehaviour
{
    [Header("Menu Buttons")]
    public Button startButton;
    public Button quitButton;

    [Header("Reagan")]
    public RectTransform reaganImage;
    public float jumpHeight = 35f;
    public float jumpDuration = 0.35f;

    [Header("Start Game Jump")]
    public float startJumpHeight = 120f;
    public float startJumpDuration = 0.8f;

    [Header("Button Colors")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private Button[] buttons;
    private int selectedIndex = 0;
    private Vector2 originalPosition;
    private Coroutine jumpRoutine;
    private bool startingGame = false;

    void Start()
    {
        buttons = new Button[] { startButton, quitButton };

        if (reaganImage != null)
            originalPosition = reaganImage.anchoredPosition;

        SetupHover(startButton, 0);
        SetupHover(quitButton, 1);

        SelectButton(0, false);
    }

    void Update()
    {
        if (startingGame || Keyboard.current == null)
            return;

        var keyboard = Keyboard.current;

        bool previous =
            keyboard.wKey.wasPressedThisFrame ||
            keyboard.aKey.wasPressedThisFrame ||
            keyboard.upArrowKey.wasPressedThisFrame ||
            keyboard.leftArrowKey.wasPressedThisFrame;

        bool next =
            keyboard.sKey.wasPressedThisFrame ||
            keyboard.dKey.wasPressedThisFrame ||
            keyboard.downArrowKey.wasPressedThisFrame ||
            keyboard.rightArrowKey.wasPressedThisFrame;

        if (previous)
        {
            SelectButton(
                (selectedIndex - 1 + buttons.Length)
                % buttons.Length, true);
        }
        else if (next)
        {
            SelectButton(
                (selectedIndex + 1)
                % buttons.Length, true);
        }

        if (keyboard.eKey.wasPressedThisFrame ||
            keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.enterKey.wasPressedThisFrame ||
            keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            if (buttons[selectedIndex] != null &&
                buttons[selectedIndex].interactable)
            {
                buttons[selectedIndex].onClick.Invoke();
            }
        }
    }

    void SetupHover(Button button, int index)
    {
        if (button == null)
            return;

        EventTrigger trigger =
            button.GetComponent<EventTrigger>();

        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry =
            new EventTrigger.Entry();

        entry.eventID = EventTriggerType.PointerEnter;

        entry.callback.AddListener((data) =>
        {
            SelectButton(index, true);
        });

        trigger.triggers.Add(entry);
    }

    void SelectButton(int index, bool jump)
    {
        if (startingGame)
            return;

        selectedIndex = index;

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null &&
                buttons[i].targetGraphic != null)
            {
                buttons[i].targetGraphic.color =
                    i == selectedIndex
                    ? selectedColor
                    : normalColor;
            }
        }

        if (jump && reaganImage != null)
        {
            if (jumpRoutine != null)
                StopCoroutine(jumpRoutine);

            reaganImage.anchoredPosition =
                originalPosition;

            jumpRoutine = StartCoroutine(
                Jump(jumpHeight, jumpDuration));
        }
    }

    public void StartGameWithJump()
    {
        if (startingGame)
            return;

        startingGame = true;

        if (jumpRoutine != null)
            StopCoroutine(jumpRoutine);

        if (startButton != null)
            startButton.interactable = false;

        if (quitButton != null)
            quitButton.interactable = false;

        StartCoroutine(StartGameSequence());
    }

    IEnumerator StartGameSequence()
    {
        if (reaganImage != null)
        {
            reaganImage.anchoredPosition =
                originalPosition;

            yield return StartCoroutine(
                Jump(startJumpHeight, startJumpDuration));
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            "SprintSceneB");
    }

    IEnumerator Jump(float height, float duration)
    {
        float elapsed = 0f;
        duration = Mathf.Max(0.01f, duration);

        while (elapsed < duration)
        {
            if (reaganImage == null)
                yield break;

            elapsed += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            float currentHeight =
                Mathf.Sin(progress * Mathf.PI) * height;

            reaganImage.anchoredPosition =
                originalPosition + Vector2.up * currentHeight;

            yield return null;
        }

        if (reaganImage != null)
            reaganImage.anchoredPosition = originalPosition;

        jumpRoutine = null;
    }
}

