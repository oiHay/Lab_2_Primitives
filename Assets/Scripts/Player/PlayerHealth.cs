using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        Debug.Log(currentHealth);
    }

    private void OnEnable()
    {
        PlayerCollision.OnDamageTaken += HandleHealthOnCollision;
    }
    
    private void OnDisable()
    {
        PlayerCollision.OnDamageTaken -= HandleHealthOnCollision;
    }

    private void HandleHealthOnCollision()
    {
        currentHealth--;

        if (currentHealth <= 0)
        {
            HandleDeath();
        }
    }

    private void HandleDeath()
    {
        Destroy(gameObject);
    }
}
