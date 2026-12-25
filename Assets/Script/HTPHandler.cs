using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class HTPHandler : MonoBehaviour
{
    [Header("Dynamic Size Related Components")]
    [SerializeField] private RectTransform PopupImg;
    [SerializeField] private Vector2 PortrailSize = new(1040, 1430);
    [SerializeField] private Vector2 LandscapeSize = new(1650, 1430);
    private Vector2Int LastRes = Vector2Int.zero;

    private void Update()
    {
        if (PopupImg != null && (Screen.width != LastRes.x || Screen.height != LastRes.y))
        {
            UpdatePopupSize();
            LastRes = new Vector2Int(Screen.width, Screen.height);
        }
    }

    private void UpdatePopupSize()
    {
        float currentAR = CurrentAspectRatio;
        currentAR = currentAR <= 0.5f ? 0.5f : currentAR >= 1f ? 1f : currentAR;
        PopupImg.sizeDelta = Vector2.Lerp(PortrailSize, LandscapeSize, Mathf.InverseLerp(0.5f, 1f, currentAR));
    }

    private float CurrentAspectRatio => (float)Screen.width / Screen.height;
}