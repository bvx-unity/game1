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

        var gameObject = new GameObject();
        var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");

        var texture = Resources.Load<Texture2D>("icons/icons_08");

        Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 38, 38), new Vector2(16, 16));

        spriteRenderer.sprite = sprite;

        Vector2 v2 = new Vector2(0, 5);

        gameObject.transform.position = v2;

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

        //Debug.LogWarning("pos " + icon3tran.position);

    }
}
