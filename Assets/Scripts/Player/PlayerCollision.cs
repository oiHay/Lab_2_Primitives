using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public static event Action OnDamageTaken;
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PowerUp")) return; // se o player colidir com o trigger de algo que não é o power up, o código não lê nada abaixo
        
        Debug.Log("pegou PowerUp");
        
        Destroy(other.gameObject); // destroi o objeto que o player colidiu
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!collision.gameObject.CompareTag("Enemy")) return; // se o player colidir algo que não é o inimigo, o código não lê nada abaixo
        
        OnDamageTaken?.Invoke();
    }
}
