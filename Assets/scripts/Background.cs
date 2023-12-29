using UnityEngine;

public class Background : MonoBehaviour
{
    private const float top = -5f;

    private const float side = -2.3f;


    private GameObject backgroundGO;
    private Transform backgroundTrans;



    void Start()
    {
        backgroundGO = gameObject;
        backgroundTrans = backgroundGO.transform;

        //Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = backgroundGO.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");
        var texture = Resources.Load<Texture2D>("back/background4");

        Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 490, 1060), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        Vector2 v2 = new Vector2(side, top);

        backgroundTrans.position = v2;
        //backgroundTrans.localScale = new Vector2(0.46f, 0.48f);

        backgroundGO.tag = "back";

    }

    public void Update()
    {


    }
}