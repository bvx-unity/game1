using UnityEngine;

public class Block : MonoBehaviour
{

    private const float colwidth = 0.5f;
    private const float rowheight = 0.5f;
    private const float speed = 1f;
    private const float floor = -3.0f;

    private const float side = -2.2f;

    private GameObject icon3;
    private Transform icon3tran;
    public bool direction = true;
    private int col;

    public int row { get; set; }

    private Block[] blocks = null;

    void Start()
    {
        icon3 = gameObject;
        icon3tran = icon3.transform;

        //Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = icon3.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");

        var texture = Icon.randomText();

        //Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 38, 38), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        Vector2 v2 = new Vector2(side + ((float)col * colwidth), floor + ((float)row * rowheight));

        icon3.transform.position = v2;

        icon3.tag = "block";

    }

    public void setCol(int col)
    {
        this.col = col;
    }

    public bool getDirection()
    {
        return direction;
    }

    public void Update()
    {

        Vector2 position = icon3tran.position;

        if (direction)
        {

            if (position.y - speed < floor)
            {
                direction = false;
                blocks[col] = this;

                //Debug.LogError("SETTING GO " + col);
            }
            else
            {

                if (blocks != null && blocks.Length > col)
                {
                    var go = blocks[col];

                    if (go is null)
                    {
                        //Debug.LogError("GO IS NULL" + col);
                    }

                    if (go != null)
                    {
                        Vector2 goPos = go.transform.position;

                        if (position.y - speed < goPos.y + rowheight && position.x == goPos.x)
                        {
                            direction = false;
                            blocks[col] = this;
                        }
                    }
                }
            }

            if (direction)
            {
                position.y = position.y - speed;
                icon3tran.position = position;
            }


        }
        //Debug.LogWarning("pos " + icon3tran.position);

        if (Input.GetMouseButtonDown(0) && gameObject.name == "Block0")
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            var worldpos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var vppos = Camera.main.ScreenToViewportPoint(Input.mousePosition);

            Debug.LogError("click " + gameObject.name);
            Debug.LogError("ray:" + ray);
            Debug.LogError("mi:" + Input.mousePosition);
            Debug.LogError("wp:" + worldpos);
            Debug.LogError("my wp:" + gameObject.transform.position + " my lp:" + gameObject.transform.localPosition);
            Debug.LogError("vp:" + vppos);
            Debug.LogError("my cam" + Camera.main.transform.position);
            //

        }

    }

    internal void setBlocks(Block[] blocks)
    {
        //Debug.LogError("setting" + blocks.Length);
        this.blocks = blocks;
    }
}