using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Vector2 weakDirection;
    public GameObject arrow;

    void Start()
    {
        SetRandomDirection();
    }

    void SetRandomDirection()
    {
        int r = Random.Range(0, 4);

        Vector2 dir = Vector2.up;
        float rotZ = 0f;

        switch (r)
        {
            case 0: // up
                dir = Vector2.up;
                rotZ = 0f;
                break;

            case 1: // down
                dir = Vector2.down;
                rotZ = 180f;
                break;

            case 2: // right
                dir = Vector2.right;
                rotZ = -90f;
                break;

            case 3: // left
                dir = Vector2.left;
                rotZ = 90f;
                break;
        }

        weakDirection = dir;

        if (arrow != null)
            arrow.transform.localRotation = Quaternion.Euler(0, 0, rotZ);
    }

    public void OnSwipe(Vector2 swipeDir)
    {
        float dot = Vector2.Dot(swipeDir.normalized, weakDirection);

        if (dot > 0.9f)
        {
            AudioManager.instance.PlayEnemySlice();
            ScoreManager.instance.AddScore(5); 
            Destroy(gameObject);
        }
    }
}