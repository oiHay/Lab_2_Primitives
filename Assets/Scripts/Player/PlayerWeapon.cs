using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private WeaponBase defaultWeapon;
    private WeaponBase _currentWeapon;

    private void Start()
    {
        EquipWeapon(defaultWeapon);
    }

    public void EquipWeapon(WeaponBase newWeapon)
    {
        if (_currentWeapon != null)
            _currentWeapon.Deactivate(gameObject);

        _currentWeapon = newWeapon;
        _currentWeapon.Activate(gameObject);
    }

    private void Update()
    {
        if (Input.GetButton("Fire1"))
            _currentWeapon.Fire();
    }
}
