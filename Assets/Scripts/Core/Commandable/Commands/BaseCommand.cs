using UnityEngine;

/// <summary>
/// Non-generic base class for all command components.
/// Provides common functionality and allows different command types
/// to be referenced through a single BaseCommand type.
/// </summary>
public abstract class BaseCommand : MonoBehaviour {
    protected BaseCommandable baseCommandable;

    public abstract bool CanHandle(RaycastHit hit);

    public abstract void Handle(RaycastHit hit);

    public virtual void Initialize(BaseCommandable baseCommandable) {
        this.baseCommandable = baseCommandable;
    }
}

/// <summary>
/// Generic base class for command components that need a strongly typed
/// reference to their corresponding BaseCommandSO.
/// 
/// Inheriting from this class allows concrete commandss to access
/// their specific ScriptableObject fields without casting.
/// </summary>
/// <typeparam name="T">The specific BaseCommandSO type associated with this command.</typeparam>
public abstract class BaseCommand<T> : BaseCommand where T : BaseCommandSO {
    protected T baseCommandSO;

    protected abstract T GetBaseCommandSORef();

    public override void Initialize(BaseCommandable baseCommandable) {
        base.Initialize(baseCommandable);

        baseCommandSO = GetBaseCommandSORef();
    }
}
