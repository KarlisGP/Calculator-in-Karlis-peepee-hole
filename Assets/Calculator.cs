using System.Collections;
using System.Globalization;
using UnityEngine;
using TMPro;

public class Calculator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text display;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private ScreenFlash screenFlash;

    [Header("Count-up animation")]
    [SerializeField] private float countDuration = 0.5f;
    [SerializeField] private AnimationCurve countCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Feedback")]
    [SerializeField] private double bigResultThreshold = 1000000;
    [SerializeField] private float equalsShakeDuration = 0.25f;
    [SerializeField] private float equalsShakeStrength = 0.15f;

    private double storedValue = 0;
    private string currentInput = "";
    private string pendingOperator = "";
    private bool justCalculated = false;

    private double displayedValue = 0;   // what the screen currently shows
    private Coroutine countRoutine;

    // ---------- Buttons ----------

    public void PressDigit(int digit)
    {
        if (justCalculated)
        {
            currentInput = "";
            justCalculated = false;
        }

        if (currentInput == "0") currentInput = "";

        currentInput += digit.ToString();
        ShowTyped();
    }

    public void PressOperator(string op)
    {
        if (currentInput != "")
        {
            double value = double.Parse(currentInput, CultureInfo.InvariantCulture);

            if (pendingOperator == "")
                storedValue = value;
            else if (!TryApply(storedValue, value, pendingOperator, out storedValue))
                return;

            currentInput = "";
        }

        pendingOperator = op;
        justCalculated = false;
        ShowResult(storedValue);
    }

    public void PressEquals()
    {
        if (pendingOperator == "" || currentInput == "") return;

        double value = double.Parse(currentInput, CultureInfo.InvariantCulture);

        if (!TryApply(storedValue, value, pendingOperator, out storedValue))
            return;

        ShowResult(storedValue);
        currentInput = storedValue.ToString(CultureInfo.InvariantCulture);
        pendingOperator = "";
        justCalculated = true;

        // The big moment: shake!
        if (cameraShake != null)
            cameraShake.Shake(equalsShakeDuration, equalsShakeStrength);

        // Big result: gold flash
        if (screenFlash != null && System.Math.Abs(storedValue) >= bigResultThreshold)
            screenFlash.Flash(new Color(1f, 0.85f, 0.2f), 0.6f);
    }

    public void PressClear()
    {
        StopCount();
        storedValue = 0;
        displayedValue = 0;
        currentInput = "";
        pendingOperator = "";
        justCalculated = false;
        display.text = "0";
    }

    // ---------- Logic ----------

    private bool TryApply(double a, double b, string op, out double result)
    {
        result = 0;
        switch (op)
        {
            case "+": result = a + b; break;
            case "-": result = a - b; break;
            case "*": result = a * b; break;
            case "/":
                if (b == 0)
                {
                    PressClear();
                    display.text = "Error";

                    // Error: red flash + stronger shake
                    if (screenFlash != null) screenFlash.Flash(Color.red, 0.6f);
                    if (cameraShake != null) cameraShake.Shake(0.4f, equalsShakeStrength * 2f);
                    return false;
                }
                result = a / b;
                break;
        }
        return true;
    }

    // ---------- Display ----------

    // Typed digits show instantly (no animation)
    private void ShowTyped()
    {
        StopCount();
        display.text = currentInput;
        displayedValue = double.Parse(currentInput, CultureInfo.InvariantCulture);
    }

    // Results count from the old value to the new one
    private void ShowResult(double target)
    {
        StopCount();

        if (System.Math.Abs(displayedValue - target) < 0.0001)
        {
            display.text = FormatNumber(target);
            displayedValue = target;
            return;
        }

        countRoutine = StartCoroutine(CountTo(displayedValue, target));
    }

    private IEnumerator CountTo(double from, double to)
    {
        float t = 0f;

        while (t < countDuration)
        {
            t += Time.deltaTime;
            float k = countCurve.Evaluate(Mathf.Clamp01(t / countDuration));
            displayedValue = from + (to - from) * k;
            display.text = displayedValue.ToString("0.##", CultureInfo.InvariantCulture);
            yield return null;
        }

        displayedValue = to;
        display.text = FormatNumber(to);
        countRoutine = null;
    }

    private void StopCount()
    {
        if (countRoutine != null)
        {
            StopCoroutine(countRoutine);
            countRoutine = null;
        }
    }

    private string FormatNumber(double value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }
}