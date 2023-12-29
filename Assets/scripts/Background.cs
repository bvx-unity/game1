using UnityEngine;

public class Background : MonoBehaviour
{
    private const float top = 3.0f;

    private const float side = -2.2f;


    private GameObject backgroundGO;
    private Transform backgroundTrans;



    void Start()
    {
        backgroundGO = gameObject;
        backgroundTrans = backgroundGO.transform;

        //Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = backgroundGO.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");
        var texture = Resources.Load<Texture2D>("back/background1");

        Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 38, 38), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        Vector2 v2 = new Vector2(side, top);

        backgroundTrans.position = v2;

        backgroundGO.tag = "back";

    }

    public void Update()
    {


    }
}