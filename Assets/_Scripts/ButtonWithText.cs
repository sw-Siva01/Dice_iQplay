using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonWithText : Button
{
    private SelectableTextColorSync sync;

    public DateTime lastExitTime;

    protected override void Awake()
    {
        base.Awake();
        sync = GetComponent<SelectableTextColorSync>();
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);
        sync?.UpdateTextColor(MapState(state));
    }

    public override void OnPointerExit(PointerEventData eventData)
    {


        //  DebugHelper.Log("OnPointerExit");
        lastExitTime = DateTime.Now;
        base.OnPointerExit(eventData);
        if (IsInteractable())
            DoStateTransition(SelectionState.Normal, false);
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (DateTime.Now - lastExitTime < TimeSpan.FromSeconds(0.05))
            return;
        base.OnPointerEnter(eventData);
        // DebugHelper.Log("OnPointerEnter");
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        //DebugHelper.Log("OnPointerDown");
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        if (!CursorController.IsMobile())
            return;


        if (IsInteractable())
            DoStateTransition(SelectionState.Normal, false);
    }


    private Selectionstate MapState(SelectionState state)
    {
        return state switch
        {
            SelectionState.Normal => Selectionstate.Normal,
            SelectionState.Highlighted => Selectionstate.Highlighted,
            SelectionState.Pressed => Selectionstate.Pressed,
            SelectionState.Selected => Selectionstate.Selected,
            SelectionState.Disabled => Selectionstate.Disabled,
            _ => Selectionstate.Normal
        };
    }
}
