using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class BaseUnit : BaseCommandable<UnitSO>, IMoveable {
    protected NavMeshAgent navMeshAgent;

    protected override void Awake() {
        base.Awake();

        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    protected void Start() {
        EventBus<OnAnyUnitSpawned>.Raise(new OnAnyUnitSpawned {
            unit = this
        });
    }

    public NavMeshAgent GetNavMeshAgent() {
        return navMeshAgent;
    }

    public float GetAgentRadius() {
        return navMeshAgent.radius;
    }
}
