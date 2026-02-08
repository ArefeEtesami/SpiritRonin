using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoodSpirit : MonoBehaviour
{
    public void OnTap()
    {
        AudioManager.instance.PlayGoodSpirit();
        ScoreManager.instance.AddScore(2);
        Destroy(gameObject);
    }

    public void OnSwipe(Vector2 dir)
    {
        Destroy(gameObject);
    }
}