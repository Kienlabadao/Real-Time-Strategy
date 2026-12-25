using System;

public interface ISelectable {
    public event EventHandler OnHovered;
    public event EventHandler OnUnhovered;
    public event EventHandler OnSelected;
    public event EventHandler OnDeselected;

    public void Hover();
    public void Unhover();
    public void Select();
    public void Deselect();
}
