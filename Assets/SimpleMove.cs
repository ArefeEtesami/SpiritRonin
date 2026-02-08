using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMove : MonoBehaviour
{
    public Vector2 moveDirection;
    public float speed = 2f;

    void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }
}
