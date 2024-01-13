using UnityEngine;

public class Block : MonoBehaviour
{

    private static System.Random rnd = new System.Random();

    private const float colwidth = 0.5f;
    private const float rowheight = 0.5f;
    private const float speed = 0.01f;
    private const float floor = -3.0f;

    private const float side = -2.2f;
    public int iconNum { get; private set; }
    private GameObject icon3;
    private Transform icon3tran;
    public int col { get; set; }
    public int row { get; set; }

    public bool falling { get; set; } = false;

    public bool markForDelete { get; set; } = false;


    public MainController controller;
    internal int startRow;

    void Start()
    {

        iconNum = rnd.Next(Icon.GetCount());

        icon3 = gameObject;
        icon3tran = icon3.transform;

        //Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = icon3.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");

        var texture = Icon.GetTexture(iconNum);

        //Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 38, 38), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        Vector2 v2 = new Vector2(side + ((float)col * colwidth), floor + ((float)startRow * rowheight));

        icon3.transform.position = v2;

        icon3.tag = "block";

    }

    public void Update()
    {

        Vector2 position = icon3tran.position;

        var ypos = floor + ((float)row * rowheight);

        if (position.y > ypos)
        {
            falling = true;
            position.y = position.y - speed;
            if (position.y < ypos)
            {
                position.y = ypos;
            }
            icon3tran.position = position;
        }
        else
        {
            falling = false;
        }

        var down = Input.GetMouseButtonDown(0);
        var up = Input.GetMouseButtonUp(0);
        var pressed = Input.GetMouseButton(0);


        if (down || up || pressed)
        {

            var worldpos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            var myloc = gameObject.transform.localPosition;

            if (worldpos.x >= myloc.x && worldpos.x <= myloc.x + colwidth)
            {
                if (worldpos.y >= myloc.y && worldpos.y <= myloc.y + rowheight)
                {
                    if (down)
                    {
                        Debug.Log("Clicked Down " + row + ":" + col);
                    }
                    else if (up)
                    {
                        Debug.Log("Clicked Up" + row + ":" + col);
                    }
                    else if (pressed)
                    {
                        Debug.Log("Clicked pressed" + row + ":" + col);
                    }


                    //StartCoroutine(controller.Clicked(row, col));
                }
            }

        }

    }
}