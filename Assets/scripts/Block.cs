using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
using UnityEngine;

public class Block
{

    private const float colwidth = 0.5f;

    private GameObject icon3;
    private Transform icon3tran;
    private bool direction = false;



    public Block(float col)
    {
        icon3 = new GameObject();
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
    }

    public void Move()
    {

        Vector2 position = icon3tran.position;

        if (direction)
        {
            position.y = position.y + 0.005f;
        }
        else
        {
            position.y = position.y - 0.005f;
        }

        if (position.y < 1f)
        {
            direction = true;
        }

        if (position.y > 11f)
        {
            direction = false;
        }

        icon3tran.position = position;

        //Debug.LogWarning("pos " + icon3tran.position);

    }

}