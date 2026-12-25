using UnityEngine;

[CreateAssetMenu(
    fileName = "_BaseCommandListSO",
    menuName = "Scriptable Objects/Commandss/BaseCommandListSO",
    order = 0
)]
public class BaseCommandListSO : ScriptableObject {
    public BaseCommandSO[] baseCommandSOArray;
}
