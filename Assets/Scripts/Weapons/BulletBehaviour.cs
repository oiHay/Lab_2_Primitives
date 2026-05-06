using System;
using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    public float damage;

    private void OnTriggerEnter(Collider other)
    {
        IDamageable damageable = other.GetComponent<IDamageable>();
        
        if(damageable !=null)
            damageable.TakeDamage(damage);
        
        Destroy(gameObject);
    }
}
