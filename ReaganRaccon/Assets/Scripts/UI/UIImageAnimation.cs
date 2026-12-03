
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIImageAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    public Sprite[] frames;

    [Min(0.1f)]
    public float framesPerSecond = 12f;

    public bool loop = true;

    private Image targetImage;
    private int currentFrame;
    private float timer;

    void Awake()
    {
        targetImage = GetComponent<Image>();
    }

    void OnEnable()
    {
        currentFrame = 0;
        timer = 0f;

        if (frames != null && frames.Length > 0)
        {
            targetImage.sprite = frames[0];
        }
    }

    void Update()
    {
        if (frames == null || frames.Length < 2)
            return;

        timer += Time.unscaledDeltaTime;

        float frameDuration =
            1f / Mathf.Max(0.1f, framesPerSecond);

        while (timer >= frameDuration)
        {
            timer -= frameDuration;

            if (currentFrame < frames.Length - 1)
            {
                currentFrame++;
            }
            else if (loop)
            {
                currentFrame = 0;
            }
            else
            {
                timer = 0f;
                return;
            }

            targetImage.sprite = frames[currentFrame];
        }
    }
}
