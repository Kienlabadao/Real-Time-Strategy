using System;
using UnityEngine;

public class MoveCommand : BaseCommand<MoveCommandSO> {
    protected override MoveCommandSO GetBaseCommandSORef() {
        foreach (BaseCommandSO baseCommandSO in
            baseCommandable.GetAvailableCommandListSO().baseCommandSOArray
        ) {
            if (baseCommandSO is MoveCommandSO moveCommandSO) {
                return moveCommandSO;
            }
        }

        throw new InvalidOperationException(
            $"No {nameof(MoveCommandSO)} found in {nameof(baseCommandable)}'s available action list."
        );
    }

    public override void Initialize(BaseCommandable baseCommandable) {
        base.Initialize(baseCommandable);
    }

    public override bool CanHandle(RaycastHit hit) {
        return baseCommandable is IMoveable;
    }

    public override void Handle(RaycastHit hit) {
        IMoveable moveable = baseCommandable as IMoveable;

        moveable.GetNavMeshAgent().SetDestination(hit.point);
    }
}
