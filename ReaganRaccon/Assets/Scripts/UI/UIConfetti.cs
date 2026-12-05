
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UIConfetti : MonoBehaviour
{
    [Header("Timing")]
    public float launchDelay = 1.2f;

    [Header("Confetti Settings")]
    public int piecesPerSide = 60;
    public float launchSpeed = 850f;
    public float gravity = 900f;
    public float spread = 12f;
    public float paperWidth = 6f;
    public float paperHeight = 11f;

    [Header("Launch Positions")]
    public float cornerOffset = 10f;

    private RectTransform panel;
    private Coroutine launchRoutine;

    private Color[] colors =
    {
        new Color32(255, 66, 107, 255),
        new Color32(255, 150, 51, 255),
        new Color32(255, 224, 51, 255),
        new Color32(72, 220, 101, 255),
        new Color32(53, 186, 250, 255),
        new Color32(168, 85, 247, 255)
    };

    private class ConfettiPiece
    {
        public RectTransform rect;
        public Vector2 velocity;
        public float spin;
    }

    private List<ConfettiPiece> pieces =
        new List<ConfettiPiece>();

    void OnEnable()
    {
        panel = GetComponent<RectTransform>();

        if (panel == null)
            return;

        launchRoutine = StartCoroutine(DelayedBurst());
    }

    IEnumerator DelayedBurst()
    {
        yield return new WaitForSecondsRealtime(
            launchDelay);

        Canvas.ForceUpdateCanvases();

        CreateBurst(-1);
        CreateBurst(1);

        launchRoutine = null;
    }

    void CreateBurst(int side)
    {
        for (int i = 0; i < piecesPerSide; i++)
        {
            GameObject paper = new GameObject(
                "ConfettiPaper",
                typeof(RectTransform),
                typeof(Image));

            paper.transform.SetParent(transform, false);

            RectTransform rect =
                paper.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);

            rect.sizeDelta = new Vector2(
                paperWidth,
                paperHeight);

            rect.anchoredPosition = new Vector2(
                side * (panel.rect.width / 2f + cornerOffset),
                -panel.rect.height / 2f);

            rect.localRotation = Quaternion.Euler(
                0, 0, Random.Range(0f, 360f));

            Image image = paper.GetComponent<Image>();

            image.color =
                colors[Random.Range(0, colors.Length)];

            image.raycastTarget = false;

            float angle = side == -1 ? 55f : 125f;

            angle += Random.Range(-spread, spread);

            float radians = angle * Mathf.Deg2Rad;

            float speed =
                launchSpeed * Random.Range(0.7f, 1.3f);

            Vector2 velocity = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)) * speed;

            pieces.Add(new ConfettiPiece
            {
                rect = rect,
                velocity = velocity,
                spin = Random.Range(-500f, 500f)
            });
        }
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            ConfettiPiece piece = pieces[i];

            if (piece.rect == null)
            {
                pieces.RemoveAt(i);
                continue;
            }

            piece.velocity.y -= gravity * dt;

            piece.rect.anchoredPosition +=
                piece.velocity * dt;

            piece.rect.Rotate(
                0, 0, piece.spin * dt);

            Vector3 screenPosition =
                RectTransformUtility.WorldToScreenPoint(
                    null, piece.rect.position);

            if (screenPosition.y < -50f &&
                piece.velocity.y < 0f)
            {
                Destroy(piece.rect.gameObject);
                pieces.RemoveAt(i);
            }
        }
    }

    void OnDisable()
    {
        if (launchRoutine != null)
        {
            StopCoroutine(launchRoutine);
            launchRoutine = null;
        }

        foreach (ConfettiPiece piece in pieces)
        {
            if (piece.rect != null)
                Destroy(piece.rect.gameObject);
        }

        pieces.Clear();
    }
}
