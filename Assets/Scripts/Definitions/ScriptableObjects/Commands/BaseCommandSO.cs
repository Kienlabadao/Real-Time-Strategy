using UnityEngine;

public abstract class BaseCommandSO : ScriptableObject {
    public abstract BaseCommand AddComponentTo(GameObject gameObject);
}