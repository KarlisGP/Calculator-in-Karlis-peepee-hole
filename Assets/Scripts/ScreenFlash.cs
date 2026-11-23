using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ScreenFlash : MonoBehaviour
{
    [SerializeField] private float duration = 0.35f;

    // 1 = full flash, 0 = invisible. Starts at 1 and fades out.
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    private Image image;
    private Coroutine routine;

    private void Awake()
    {
        image = GetComponent<Image>();
        image.raycastTarget = false;
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
    }

    public void Flash(Color color, float maxAlpha = 0.5f)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(DoFlash(color, maxAlpha));
    }

    private IEnumerator DoFlash(Color color, float maxAlpha)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float a = fadeCurve.Evaluate(t / duration) * maxAlpha;
            image.color = new Color(color.r, color.g, color.b, a);
            yield return null;
        }

        image.color = new Color(color.r, color.g, color.b, 0f);
        routine = null;
    }
}