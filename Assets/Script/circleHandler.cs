using UnityEngine;
using UnityEngine.UI;

public class circleHandler : MonoBehaviour
{
    [Range(0, 100)]
    [SerializeField] float fillValue;
    [SerializeField] float fillValue2;
    [SerializeField] Image circleFillImage;
    [SerializeField] Image CircleFillImage2;
    [SerializeField] RectTransform handlerEdgeImage;
    [SerializeField] RectTransform handlerEdgeImage2;
    [SerializeField] RectTransform fillHandler;
    [SerializeField] RectTransform fillHandler2;
    public static circleHandler instance;
    [SerializeField] RectTransform parentImage;
    [SerializeField] RectTransform childImage;
    [SerializeField] RectTransform childImageRed;
    [SerializeField] RectTransform parentImageRed;
    void Start()
    {
        instance = this;
        fillValue = GameHud.instance.Meter1.fillAmount;
        fillValue2 = GameHud.instance.Meter2.fillAmount;
    }
    void Update()
    {
        FillCircleValue(fillValue);
        FillCircleValue1(fillValue2);
        childImage.transform.position = parentImage.transform.position;
        childImage.transform.rotation = parentImage.transform.rotation;
        childImageRed.transform.position = parentImageRed.transform.position;
        childImageRed.transform.rotation = parentImageRed.transform.rotation;
    }
    void FillCircleValue(float value)
    {
        GameHud.instance.Meter1.fillAmount = GameManager.instance.ChanceNumber / 100;
        GameHud.instance.Meter1.fillAmount = GameHud.instance.Meter1.fillAmount < 0.010f ? 0.010f : GameHud.instance.Meter1.fillAmount;
        circleFillImage.fillAmount = GameHud.instance.Meter1.fillAmount;
        float angle = (GameHud.instance.Meter1.fillAmount) * 360;
        fillHandler.localEulerAngles = new Vector3(0, 0, -angle);
        handlerEdgeImage.localEulerAngles = new Vector3(0, 0, -angle);
    }
    void FillCircleValue1(float value)
    {
        GameHud.instance.Meter2.fillAmount = GameManager.instance.ChanceNumber / 100;
        GameHud.instance.Meter2.fillAmount = GameHud.instance.Meter2.fillAmount < 0.010f ? 0.010f : GameHud.instance.Meter2.fillAmount;
        CircleFillImage2.fillAmount = GameHud.instance.Meter2.fillAmount;
        float angle = (GameHud.instance.Meter1.fillAmount) * 360;
        fillHandler2.localEulerAngles = new Vector3(0, 0, angle);
        handlerEdgeImage2.localEulerAngles = new Vector3(0, 0, angle);
    }
}
