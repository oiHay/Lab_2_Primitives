using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    public WeaponData data;
    
    public abstract void Activate(GameObject player);
    public abstract void Deactivate(GameObject player);
    public abstract void Fire();
}
