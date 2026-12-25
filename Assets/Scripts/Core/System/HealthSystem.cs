using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour {
    [SerializeField] private GameObject hasHealthGameObject;

    public event EventHandler OnReset;
    public event EventHandler OnDamaged;
    public event EventHandler OnHealed;
    public event EventHandler OnDied;

    private IHasHealth hasHealth;
    private float healthAmountMax;
    private float healthAmount;

    private void OnValidate() {
        if (!hasHealthGameObject.TryGetComponent<IHasHealth>(out _)) {
            Debug.LogError(
                $"Game Object {hasHealthGameObject.name} does not have a component that implements IHasHealth!",
                this
            );
        }
    }

    private void Awake() {
        hasHealth = hasHealthGameObject.GetComponent<IHasHealth>();
        if (hasHealth == null) {
            Debug.LogError($"Game Object {hasHealthGameObject} does not have a component that implements IHasHealth!");
        }
    }

    private void Start() {
        SetHealthAmountMax();

        ResetHealthSystem();
    }

    public void Damage(float damageAmount) {
        healthAmount -= damageAmount;
        healthAmount = Mathf.Clamp(healthAmount, 0f, healthAmountMax);

        OnDamaged?.Invoke(this, EventArgs.Empty);
        if (IsDead()) {
            OnDied?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Heal(float healAmount) {
        healthAmount += healAmount;
        healthAmount = Mathf.Clamp(healthAmount, 0, healthAmountMax);

        OnHealed?.Invoke(this, EventArgs.Empty);
    }

    public void HealFull() {
        Heal(healthAmountMax);
    }

    public void InstaKill() {
        Damage(healthAmountMax);
    }

    public bool IsDead() {
        return healthAmount == 0f;
    }

    public bool IsFullHealth() {
        return healthAmount == healthAmountMax;
    }

    public float GetHealthAmountMax() {
        return healthAmountMax;
    }

    public void SetHealthAmountMax() {
        healthAmountMax = hasHealth.GetHealthAmountMax();
    }

    public float GetHealthAmount() {
        return healthAmount;
    }

    public float GetMissingHealthAmount() {
        return GetHealthAmountMax() - GetHealthAmount();
    }

    public float GetHealthAmountNormalized() {
        return healthAmount / healthAmountMax;
    }

    public void ResetHealthSystem() {
        healthAmount = GetHealthAmountMax();

        OnReset?.Invoke(this, EventArgs.Empty);
    }
}
