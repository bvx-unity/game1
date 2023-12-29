using UnityEngine;

public class Footer : MonoBehaviour
{
    private const float top = -5f;

    private const float side = -2.35f;


    private GameObject footerGO;
    private Transform footerTrans;



    void Start()
    {
        footerGO = gameObject;
        footerTrans = footerGO.transform;

        //Debug.Log("pos " + icon3tran.position);

        var spriteRenderer = footerGO.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");
        var texture = Resources.Load<Texture2D>("back/background4");

        //Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 490, 650), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        Vector3 v2 = new Vector3(side, top, 2);

        footerTrans.position = v2;
        //footerTrans.localScale = new Vector2(0.46f, 0.48f);

        footerGO.tag = "back";

    }

    public void Update()
    {


    }
}