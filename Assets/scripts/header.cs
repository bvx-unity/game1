using UnityEngine;

public class Header : MonoBehaviour
{
    private const float top = 1.5f;

    private const float side = -2.35f;


    private GameObject headerGO;
    private Transform headerTrans;



    void Start()
    {
        headerGO = gameObject;
        headerTrans = headerGO.transform;

        //Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = headerGO.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");
        var texture = Resources.Load<Texture2D>("back/background4");

        //Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 700, 490, 360), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        Vector3 v2 = new Vector3(side, top, -2);

        headerTrans.position = v2;
        //headerTrans.localScale = new Vector2(0.46f, 0.48f);

        headerGO.tag = "back";

    }

    public void Update()
    {


    }
}