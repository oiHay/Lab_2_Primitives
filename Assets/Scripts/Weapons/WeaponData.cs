using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Card Parameters")]
    public GameObject cardPrefab;
    public string cardName;
    public string cardDescription;

    [Header("Weapon Parameters")] 
    public GameObject projectile;
    public float damage;
    public float bulletSpeed;
    public float fireRate;
    public float reloadSpeed;
}
