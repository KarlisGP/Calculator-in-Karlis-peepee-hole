using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float pressedScale = 0.9f;
    [SerializeField] private float pressDuration = 0.06f;
    [SerializeField] private float releaseDuration = 0.25f;

    // Curve goes 0 -> slightly over 1 -> 1, so the button "pops back"
    [SerializeField] private AnimationCurve releaseCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.6f, 1.2f),
        new Keyframe(1f, 1f));

    private Vector3 baseScale;
    private Coroutine routine;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        transform.localScale = baseScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Press());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Release());
    }

    private IEnumerator Press()
    {
        Vector3 from = transform.localScale;
        Vector3 to = baseScale * pressedScale;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / pressDuration;
            transform.localScale = Vector3.Lerp(from, to, t);
            yield return null;
        }
        transform.localScale = to;
    }

    private IEnumerator Release()
    {
        Vector3 from = transform.localScale;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / releaseDuration;
            float k = releaseCurve.Evaluate(Mathf.Clamp01(t));
            transform.localScale = Vector3.LerpUnclamped(from, baseScale, k);
            yield return null;
        }
        transform.localScale = baseScale;
    }
}