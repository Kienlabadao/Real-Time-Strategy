using System.Collections.Generic;

public struct OnDeselectedEvent : IEvent {
    public HashSet<ISelectable> selectedSelectableHashSet;
}
