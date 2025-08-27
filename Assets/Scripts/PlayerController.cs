using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float x;
    private float y;
    private float _speed = 10f;
    Vector3 move;
    Rigidbody rb;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

   
    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        move = new Vector3(x, 0, y);
        rb.MovePosition(transform.position + move * Time.deltaTime * _speed);

    }
}
