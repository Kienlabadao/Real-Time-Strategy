using UnityEngine;

[CreateAssetMenu(
    fileName = "MoveCommandSO",
    menuName = "Scriptable Objects/Actions/MoveCommandSO",
    order = 1
)]
public class MoveCommandSO : BaseCommandSO {
    public override BaseCommand AddComponentTo(GameObject gameObject) {
        return gameObject.AddComponent<MoveCommand>();
    }
}