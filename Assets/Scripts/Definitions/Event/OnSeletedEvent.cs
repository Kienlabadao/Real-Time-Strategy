using System.Collections.Generic;

public struct OnSeletedEvent : IEvent {
    public HashSet<ISelectable> selectedSelectableHashSet;
}
