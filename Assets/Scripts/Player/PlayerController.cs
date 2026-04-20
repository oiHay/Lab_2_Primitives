using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private float _moveSpeed;
    
    [Header("Bounder Parameters")]
    [SerializeField] private float _minBoundZ;
    [SerializeField] private float _maxBoundZ;
    [SerializeField] private float _BoundX;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        HandleMoveInput();
        HandleBounder();
    }

    private void HandleMoveInput()
    {
        float _horizontalInput = Input.GetAxis("Horizontal");
        float _verticalInput = Input.GetAxis("Vertical");
        
        _rb.AddForce(Vector3.forward * (_moveSpeed * _verticalInput));
        _rb.AddForce(Vector3.right * (_moveSpeed * _horizontalInput));
    }

    private void HandleBounder()
    {
        Vector3 pos = transform.position; // a variável pos pega os valores do transform.position
        Vector3 vel = _rb.linearVelocity; // a variável vel pega os valores da velocidade do rb

        if (pos.z >= _maxBoundZ || pos.z <= _minBoundZ) // se pos.z for menor/maior/igual os valores limites
        {
            vel.z = 0f; // a velocidade é zerada, força para de ser adicionada
        }
        
        pos.z = Mathf.Clamp(pos.z, _minBoundZ, _maxBoundZ); // determina os valores limites de z
        
        // faz com que o player apareça do lado oposto da tela caso ele saia da mesma pela horizontal
        if (pos.x >= _BoundX)
        {
            pos.x = -_BoundX;
        }
        else if (pos.x <= -_BoundX)
        {
            pos.x = _BoundX;
        }

        _rb.linearVelocity = vel; // valor da velocidade de rb se torna o valor da variável vel
        transform.position = pos; // valor do transform.position se torna o valor da variável pos
    }
}
