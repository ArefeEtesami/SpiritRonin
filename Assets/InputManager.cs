using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    Vector2 startPos;
    Vector2 endPos;

    float tapThreshold = 50f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            endPos = Input.mousePosition;
            HandleInput();
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log("Mouse Down");
                startPos = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0))
            {
                Debug.Log("Mouse Up");
                endPos = Input.mousePosition;
                HandleInput();
            }
        }
    }

    void HandleInput()
    {
        float distance = Vector2.Distance(startPos, endPos);

        if (distance < tapThreshold)
        {
            HandleTap();
        }
        else
        {
            HandleSwipe();
        }
    }

    void HandleTap()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(startPos);
        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit != null)
        {
            hit.SendMessage("OnTap", SendMessageOptions.DontRequireReceiver);
        }
    }

    void HandleSwipe()
    {
        Vector2 startWorld = Camera.main.ScreenToWorldPoint(startPos);
        Vector2 endWorld = Camera.main.ScreenToWorldPoint(endPos);

        Vector2 swipeDir = (endPos - startPos).normalized;

        RaycastHit2D hit = Physics2D.Linecast(startWorld, endWorld);

        if (hit.collider != null)
        {
            hit.collider.SendMessage(
                "OnSwipe",
                swipeDir,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }
}