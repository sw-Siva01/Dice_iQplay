using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using Unity.VisualScripting;

[RequireComponent(typeof(Image))]
public class TransparentButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{

    [Header("Interactivity")]
    public bool interactable = true;
    public bool checkAlpha = true;

    private Image _image;
    private Texture2D _texture;
    public enum ButtonMode
    {
        SpriteSwap,
        ColorChange
    }

    [Header("Mode Settings")]
    public ButtonMode buttonMode = ButtonMode.SpriteSwap;

    [Header("Sprite Swap Settings")]
    public Sprite normalSprite;
    public Sprite pressedSprite;
    public Sprite disabledSprite;

    [Header("Color Change Settings")]
    public Color normalColor = Color.white;
    public Color pressedColor = Color.gray;
    public Color disabledColor;
    public UnityEvent onButtonPressed;

    void Awake()
    {
        _image = GetComponent<Image>();

        if (buttonMode == ButtonMode.SpriteSwap && normalSprite != null)
        {
            _image.sprite = normalSprite;
        }
        else
        {
            _image.color = normalColor;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!interactable) return;
        if (!IsPointOverTransparentArea(eventData))
        {
            if (buttonMode == ButtonMode.SpriteSwap)
            {
                if (pressedSprite != null) _image.sprite = pressedSprite;
            }
            else
            {
                _image.color = pressedColor;
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!interactable) return;

        if (buttonMode == ButtonMode.SpriteSwap)
        {
            _image.sprite = normalSprite;
        }
        else
        {
            _image.color = normalColor;
        }
    }

    public void SetInteractable(bool state)
    {
        interactable = state;

        if (buttonMode == ButtonMode.SpriteSwap)
        {
            if (!state && disabledSprite != null)
            {
                _image.sprite = disabledSprite;
            }
            else if (state && normalSprite != null)
            {
                _image.sprite = normalSprite;
            }
        }
        else
        {
            _image.color = state ? normalColor : disabledColor;
        }



    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!interactable) return;
        if (!IsPointOverTransparentArea(eventData))
        {
            onButtonPressed?.Invoke();
        }
    }

    private bool IsPointerOverGameObject(PointerEventData eventData)
    {
        if (!IsPointOverTransparentArea(eventData))
        {
            return RectTransformUtility.RectangleContainsScreenPoint(
                transform as RectTransform,
                eventData.position,
                eventData.pressEventCamera
            );
        }
        return false;
    }

    private bool IsPointOverTransparentArea(PointerEventData eventData)
    {
        if (!checkAlpha)
            return false;
        _texture = _image.sprite.texture;
        RectTransform rectTransform = _image.rectTransform;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPoint);
        Rect rect = rectTransform.rect;
        float normalizedX = (localPoint.x - rect.x) / rect.width;
        float normalizedY = (localPoint.y - rect.y) / rect.height;
        if (normalizedX < 0 || normalizedX > 1 || normalizedY < 0 || normalizedY > 1)
        {
            return true;
        }
        int x = Mathf.RoundToInt(normalizedX * _texture.width);
        int y = Mathf.RoundToInt(normalizedY * _texture.height);
        Color pixelColor = _texture.GetPixel(x, y);
        return pixelColor.a <= 0.3f;
    }
}
