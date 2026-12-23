using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public static partial class EventBus<T> where T : IEvent {
    public delegate void Event(T e);
    public static event Event OnEvent;

    public static void Raise(T e) {
        OnEvent?.Invoke(e);
    }
}
