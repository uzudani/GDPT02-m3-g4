using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Rigidbody2D _rb;
    private float _x;
    private float _y;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>(); //Cerco il componente RigidBody2D e lo metto dentro la mia variabile
    }

    void Update()
    {
        _x = Input.GetAxis("Horizontal");
        _y = Input.GetAxis("Vertical");
    }

    private void FixedUpdate()
    {
        Vector2 _direction = new Vector2(_x, _y); //Do una direzione al mio vettore basandomi sui due assi
        Vector2 _velocity = _direction.normalized * _speed; //Moltiplico il mio vettore per la velocita'
        _rb.velocity = _velocity;
    }
}
