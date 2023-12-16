using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainController : MonoBehaviour
{

    private GameObject icon3;
    private Transform icon3tran;
    private bool direction = true;

    // Start is called before the first frame update
    void Start()
    {
        icon3 = GameObject.Find("icons_03");
        icon3tran = icon3.transform;

        Debug.Log("pos " + icon3tran.position);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 position = icon3tran.position;

        if (direction)
        {
            position.x = position.x + 0.001f;
        }
        else
        {
            position.x = position.x - 0.001f;
        }

        if (position.x > 1.1f)
        {
            direction = false;
        }

        if (position.x < -1.1f)
        {
            direction = true;
        }

        icon3tran.position = position;

        Debug.LogWarning("pos " + icon3tran.position);

    }
}
