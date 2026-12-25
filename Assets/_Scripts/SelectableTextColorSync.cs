using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Selectable))]
public class SelectableTextColorSync : MonoBehaviour
{
    [Header("Text Color Settings")]
    public Color normalColor = Color.white;
    public Color disabledColor = Color.gray;
    public Color selectedColor = Color.white;
    public Graphic[] textElements;

    private Selectable selectable;
    Selectionstate s;

    public bool deSelectObject = true;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        UpdateTextColor(selectable.interactable
            ? Selectionstate.Normal
            : Selectionstate.Disabled);
    }

    public void UpdateTextColor(Selectionstate state, bool istoggle = false, bool istoggleon = false)
    {
        if (textElements == null || textElements.Length == 0) return;
        Color target = state == Selectionstate.Disabled ? disabledColor : normalColor;


        if (istoggle && state != Selectionstate.Disabled)
        {
            if (istoggleon || state != Selectionstate.Normal)
                target = selectedColor;
            else
                target = disabledColor;
        }
        foreach (var t in textElements)
        {
            if (t != null)
                t.color = target;
        }

        if (state == Selectionstate.Selected && deSelectObject)
            StartCoroutine(ClearSelectionNextFrame());
    }


    private IEnumerator ClearSelectionNextFrame()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);

    }
}

public enum Selectionstate
{
    Normal,
    Highlighted,
    Pressed,
    Selected,
    Disabled,
}
