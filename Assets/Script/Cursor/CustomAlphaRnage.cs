using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CustomAlphaRnage : MonoBehaviour
{
    private Image _image;

    private void OnEnable()
    {
        _image = GetComponent<Image>();
        _image.alphaHitTestMinimumThreshold = 0.2f;
    }
}
