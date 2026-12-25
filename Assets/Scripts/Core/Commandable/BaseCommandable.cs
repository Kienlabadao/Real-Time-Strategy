using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HealthSystem))]
public abstract class BaseCommandable : MonoBehaviour, ISelectable, IHasHealth {
    [Header("Settings")]
    [Tooltip("Defines the commands available to this commandable.")]
    [SerializeField] protected BaseCommandListSO availableCommandListSO;


    public event EventHandler OnHovered;
    public event EventHandler OnUnhovered;
    public event EventHandler OnSelected;
    public event EventHandler OnDeselected;

    protected HealthSystem healthSystem;
    protected Dictionary<BaseCommandSO, BaseCommand> baseCommandDictionary;

    public abstract float GetHealthAmountMax();

    protected virtual void OnValidate() {
        if (availableCommandListSO == null) {
            Debug.LogError($"{nameof(availableCommandListSO)} is required.", this);
        }
    }

    protected virtual void Awake() {
        healthSystem = GetComponent<HealthSystem>();

        InitializeBaseCommandDictionary();
    }

    private void InitializeBaseCommandDictionary() {
        BaseCommandSO[] baseCommandSOArray = availableCommandListSO.baseCommandSOArray;

        baseCommandDictionary = new Dictionary<BaseCommandSO, BaseCommand>(baseCommandSOArray.Length);

        foreach (BaseCommandSO baseCommandSO in baseCommandSOArray) {
            BaseCommand baseCommand = baseCommandSO.AddComponentTo(gameObject);
            baseCommand.Initialize(this);

            baseCommandDictionary[baseCommandSO] = baseCommand;
        }
    }

    public void Hover() {
        OnHovered?.Invoke(this, EventArgs.Empty);
    }

    public void Unhover() {
        OnUnhovered?.Invoke(this, EventArgs.Empty);
    }

    public void Select() {
        OnSelected?.Invoke(this, EventArgs.Empty);
    }

    public void Deselect() {
        OnDeselected?.Invoke(this, EventArgs.Empty);
    }

    public float GetHealthAmount() {
        return healthSystem.GetHealthAmount();
    }

    public float GetMissingHealthAmount() {
        return healthSystem.GetMissingHealthAmount();
    }

    public bool IsFullHealth() {
        return healthSystem.IsFullHealth();
    }

    public bool CanHandle(BaseCommandSO baseCommandSO, RaycastHit hit) {
        if (!baseCommandDictionary.TryGetValue(baseCommandSO, out BaseCommand baseCommand)) {
            throw new KeyNotFoundException(
                $"No BaseCommand component registered for '{baseCommandSO.name}' " +
                $"on GameObject '{gameObject.name}'."
            );
        }

        return baseCommand.CanHandle(hit);
    }

    public void Handle(BaseCommandSO baseCommandSO, RaycastHit hit) {
        if (!baseCommandDictionary.TryGetValue(baseCommandSO, out BaseCommand baseCommand)) {
            throw new KeyNotFoundException(
                $"No BaseCommand component registered for '{baseCommandSO.name}' " +
                $"on GameObject '{gameObject.name}'."
            );
        }

        baseCommand.Handle(hit);
    }

    public BaseCommandListSO GetAvailableCommandListSO() {
        return availableCommandListSO;
    }
}

public abstract class BaseCommandable<T> : BaseCommandable where T : CommandableSO {
    [Tooltip("Defines the commandable's properties, such as its name, health, and other configuration.")]
    [SerializeField] protected T commandableSO;

    protected override void OnValidate() {
        base.OnValidate();

        if (commandableSO == null) {
            Debug.LogError($"{nameof(commandableSO)} is required.", this);
        }
    }

    public override float GetHealthAmountMax() {
        return commandableSO.healthMax;
    }
}