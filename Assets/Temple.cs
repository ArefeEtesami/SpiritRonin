using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Temple : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Temple hit by: " + other.name);

        if (other.CompareTag("Enemy"))
        {
            GameManager.instance.GameOver();
            Destroy(other.gameObject);
        }
    }
}
