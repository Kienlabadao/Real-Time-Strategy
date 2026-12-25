using UnityEngine.AI;

public interface IMoveable {
    public NavMeshAgent GetNavMeshAgent();

    public float GetAgentRadius();
}
