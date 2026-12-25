using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Unit : MonoBehaviour, ISelectable, IMoveable {
    public event EventHandler OnHovered;
    public event EventHandler OnUnhovered;
    public event EventHandler OnSelected;
    public event EventHandler OnDeselected;

    protected NavMeshAgent navMeshAgent;

    protected void Awake() {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    protected void Start() {
        EventBus<OnAnyUnitSpawned>.Raise(new OnAnyUnitSpawned {
            unit = this
        });
    }

    public void MoveTo(Vector3 position) {
        navMeshAgent.SetDestination(position);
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

    public float GetAgentRadius() {
        return navMeshAgent.radius;
    }
}
