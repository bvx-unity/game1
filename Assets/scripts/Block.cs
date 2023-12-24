using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;

public class Block : MonoBehaviour
{

    private const float colwidth = 0.5f;

    private GameObject icon3;
    private Transform icon3tran;
    private bool direction = true;
    private float col;
    private List<Block> blocks;

    void Start()
    {
        icon3 = gameObject;
        icon3tran = icon3.transform;

        Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = icon3.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");

        var texture = Icon.randomText();

        //Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 38, 38), new Vector2(16, 16));

        spriteRenderer.sprite = sprite;

        Vector2 v2 = new Vector2(3.3f + (col * colwidth), 11f);

        icon3.transform.position = v2;

        icon3.tag = "block";

    }

    public void setCol(float col)
    {
        this.col = col;
    }

    public void Update()
    {

        Vector2 position = icon3tran.position;

        if (direction)
        {
            position.y = position.y - 0.005f;
        }

        if (position.y < 2f)
        {
            direction = false;
        }

        // check for collision
        //var otherBlocks = new Block[0]; //GameObject.FindGameObjectsWithTag("block");

        foreach (var go in blocks)
        {

            if (go.name != icon3.name)
            {

                Vector2 goPos = go.transform.position;

                if (position.y < goPos.y + 0.5f && position.x == goPos.x)
                {
                    direction = false;
                }
            }
        }

        icon3tran.position = position;

        //Debug.LogWarning("pos " + icon3tran.position);

    }

    internal void setBlocks(List<Block> blocks)
    {
        this.blocks = blocks;
    }
}