using System;
using UnityEngine;

public class Unit : MonoBehaviour, ISelectable {
    public event EventHandler OnHovered;
    public event EventHandler OnUnhovered;
    public event EventHandler OnSelected;
    public event EventHandler OnDeselected;

    public void Deselect() {
        OnDeselected?.Invoke(this, EventArgs.Empty);
    }

    public void Hover() {
        OnHovered?.Invoke(this, EventArgs.Empty);
    }

    public void Select() {
        OnSelected?.Invoke(this, EventArgs.Empty);
    }

    public void Unhover() {
        OnUnhovered?.Invoke(this, EventArgs.Empty);
    }
}
