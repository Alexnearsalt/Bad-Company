using System;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class HoverArrow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public event Action<bool> HoverChanged;
    public bool ReactToSelection { get; set; }

    private bool pointerOver;
    private bool selected;
    private bool last;

    private bool Current => pointerOver || (ReactToSelection && selected);

    public void OnPointerEnter(PointerEventData _) { pointerOver = true; Refresh(); }
    public void OnPointerExit(PointerEventData _) { pointerOver = false; Refresh(); }
    public void OnSelect(BaseEventData _) { selected = true; Refresh(); }
    public void OnDeselect(BaseEventData _) { selected = false; Refresh(); }

    private void OnDisable()
    {
        pointerOver = false;
        selected = false;
        Refresh();
    }

    private void Refresh()
    {
        var now = Current;
        if (now == last) 
            return;
        last = now;
        HoverChanged?.Invoke(now);
    }
}