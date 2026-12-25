using DG.Tweening;
using System.Collections;
using TMPro;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class Circularslider : MonoBehaviour
{
    public static Circularslider instance;
    [SerializeField] Image radialImage;
    [SerializeField] Button randomizeButton;
    [SerializeField] RectTransform pointerImage;
    [SerializeField] float radius = 100f;
    [SerializeField] float animationDuration = 0.5f;
    [SerializeField] Coroutine animationCoroutine;
    [SerializeField] RectTransform parentImage;
    [SerializeField] RectTransform childImage;
    [SerializeField] RectTransform handle;

    private void Awake()
    {
        instance=this;
    }
    void Start()
    {
        childImage = GetComponent<RectTransform>();
        parentImage = GetComponent<RectTransform>();
    }
    public void RandomizeValue(float value)
    {
        StartSmoothUpdate(value);
    }
    public void ResetSlider()
    {
        Debug.Log("Check44");
        StartSmoothUpdate(0f);
    }
    private void StartSmoothUpdate(float targetValue)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(AnimateRadialSlider(targetValue));
    }
    private IEnumerator AnimateRadialSlider(float targetValue)
    {
        float startAngle = radialImage.rectTransform.rotation.eulerAngles.z;
        float targetAngle = -targetValue * 360f; // Negative for clockwise rotation
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            float angle = Mathf.LerpAngle(startAngle, targetAngle, t);
            UpdatePointer(angle); // Pass angle instead of value now
            yield return null;
        }
        UpdatePointer(targetAngle);
    }
    private void UpdatePointer(float value)
    {
        float angle = value * 360f;
        float radians = angle * Mathf.Deg2Rad;
        float radius = (radialImage.rectTransform.rect.width / 2f) - (pointerImage.sizeDelta.x / 2f);
        Vector2 position = new Vector2(
            Mathf.Sin(radians),
            Mathf.Cos(radians)
        ) * radius;
    }
    private Coroutine rotateCoroutine;
    public void AssignSliderValue(float value)
    {
        GameHud.instance.setAutosliderSound();
        Debug.Log($"min: {GameManager.instance.MinValue}, max: {GameManager.instance.MaxValue}, target value: {value}");
        Vector3 targetRot = Vector3.back * Mathf.Lerp(0f, 360f, value);

        if (rotateCoroutine != null)
            StopCoroutine(rotateCoroutine);

        rotateCoroutine = StartCoroutine(SmoothRotateHandle(targetRot)); 
    }
    private IEnumerator SmoothRotateHandle(Vector3 targetEulerAngles)
    {
        float startValue = 0f;
        float endValue = GameHud.instance.Main_Slider.value * 100f;
        float animatedValue = startValue;

        DOTween.To(() => animatedValue, x => animatedValue = x, endValue, 0.3f)
            .OnUpdate(() =>
            {

                GameHud.instance.MainSlider_value.text = animatedValue.ToString("F2");
            });
        Quaternion startRotation = handle.localRotation;
        Quaternion targetRotation = Quaternion.Euler(targetEulerAngles);
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);

            handle.localRotation = Quaternion.Lerp(startRotation, targetRotation, t);
            yield return null;
        }

        handle.localRotation = targetRotation;
        AudioController.instance.autoSliderSound.loop = false;
    }
}

