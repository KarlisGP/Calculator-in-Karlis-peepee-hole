
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BasedButtonEffect : MonoBehaviour
{
    [Header("Button References")]
    public Button button;
    public Image background;
    
    [Header("Button Colors")]
    public Color normalColor = new Color(0.8f, 0.25f, 0.05f);
    public Color pressedColor = new Color(1f, 0.75f, 0.1f);

    [Header("Glow Settings")]
    public Image glow;
    public Color glowColor = new Color(0f, 0.8f, 1f);

    [Range(0f, 1f)]
    public float glowIntensity = 0.8f;

    [Header("Animation Settings")]
    public float pressScale = 0.9f;
    public float effectDuration = 0.2f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip buttonSound;

    [Header("Astronaut Animation")]
    public AstronautManager astronautManager;
    public GameObject animationPrefab;
    public float animationDuration = 1.5f;

    private Vector3 originalScale;
    private Coroutine effectRoutine;

    void Awake()
    {
        originalScale = transform.localScale;

        if (background != null)
            background.color = normalColor;

        ResetGlow();
    }

    void OnEnable()
    {
        if (button != null)
            button.onClick.AddListener(PressButton);
    }

    void OnDisable()
    {
        if (button != null)
            button.onClick.RemoveListener(PressButton);

        if (effectRoutine != null)
        {
            StopCoroutine(effectRoutine);
            effectRoutine = null;
        }

        transform.localScale = originalScale;

        if (background != null)
            background.color = normalColor;

        ResetGlow();
    }

    void PressButton()
    {
        // Play button sound
        if (audioSource != null && buttonSound != null)
        {
            audioSource.PlayOneShot(buttonSound);
        }

        // Restart button visual effect
        if (effectRoutine != null)
        {
            StopCoroutine(effectRoutine);
        }

        effectRoutine = StartCoroutine(ButtonEffect());

        // Play astronaut animation prefab
        if (astronautManager != null && animationPrefab != null)
        {
            astronautManager.PlayCustomAnimation(
                animationPrefab,
                animationDuration
            );
        }
    }

    IEnumerator ButtonEffect()
    {
        float duration = Mathf.Max(0.01f, effectDuration);
        float timer = 0f;

        Vector3 pressedScale = originalScale * pressScale;

        // BUTTON PRESS: shrink, change color and show glow
        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);

            // Shrink button
            transform.localScale = Vector3.Lerp(
                originalScale,
                pressedScale,
                t
            );

            // Change background color
            if (background != null)
            {
                background.color = Color.Lerp(
                    normalColor,
                    pressedColor,
                    t
                );
            }

            // Fade glow in
            if (glow != null)
            {
                glow.color = new Color(
                    glowColor.r,
                    glowColor.g,
                    glowColor.b,
                    Mathf.Lerp(0f, glowIntensity, t)
                );
            }

            yield return null;
        }

        // BUTTON RELEASE: restore size, color and glow
        timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);

            // Restore button size
            transform.localScale = Vector3.Lerp(
                pressedScale,
                originalScale,
                t
            );

            // Restore background color
            if (background != null)
            {
                background.color = Color.Lerp(
                    pressedColor,
                    normalColor,
                    t
                );
            }

            // Fade glow out
            if (glow != null)
            {
                glow.color = new Color(
                    glowColor.r,
                    glowColor.g,
                    glowColor.b,
                    Mathf.Lerp(glowIntensity, 0f, t)
                );
            }

            yield return null;
        }

        // Reset everything
        transform.localScale = originalScale;

        if (background != null)
            background.color = normalColor;

        ResetGlow();

        effectRoutine = null;
    }

    void ResetGlow()
    {
        if (glow != null)
        {
            glow.color = new Color(
                glowColor.r,
                glowColor.g,
                glowColor.b,
                0f
            );
        }
    }
}
