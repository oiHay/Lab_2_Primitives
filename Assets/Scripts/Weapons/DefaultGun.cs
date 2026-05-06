using UnityEngine;

public class DefaultGun : WeaponBase
{
    private float nextFireTime;
    
    public override void Activate(GameObject player)
    {
        gameObject.SetActive(true);
    }

    public override void Deactivate(GameObject player)
    {
        gameObject.SetActive(false);
    }

    public override void Fire()
    {
        if(Time.time < nextFireTime) return;

        nextFireTime = Time.time + data.fireRate;
        
        GameObject bullet = Instantiate
            (
                
                )
    }
}
