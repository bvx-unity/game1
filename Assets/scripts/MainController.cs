using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainController : MonoBehaviour
{

    private int frame = 0;
    private int replaceFrame = 0;

    public Block[][] blocks;

    private int blocksCount = 0;

    private Footer backCmp;
    private Header headCmp;

    private AtomicBoolean ignoreInput = new();
    private GameObject button;
    private GameObject text;
    private TextMeshProUGUI textMesh;
    private int[] missingBlockCount = new int[9];

    void AddBlock(int row, int col, int missingBlocks = 0)
    {
        
        Debug.Log("Adding block " + blocksCount + " @ " + row + " col " + col + " missing " + missingBlocks);
        var blk = new GameObject("Block" + blocksCount);

        var blockCmp = blk.AddComponent<Block>();

        blocksCount++;
        blockCmp.col = col;
        blockCmp.startRow = row + missingBlocks;
        blockCmp.controller = this;

        blockCmp.row = row;

        blocks[row][col] = blockCmp;

    }

    void AddBlocks(int row)
    {


        for (int i = 0; i < 9; i++)
        {
            AddBlock(row, i);
        }
    }

    void AddFooter()
    {
        var back = new GameObject("footer");

        backCmp = back.AddComponent<Footer>();

    }

    void AddHeader()
    {
        var back = new GameObject("header");

        headCmp = back.AddComponent<Header>();

    }

    // Start is called before the first frame update
    void Start()
    {

        AddHeader();
        AddFooter();

        blocks = new Block[9][];

        for (var i = 0; i < 9; i++)
        {
            blocks[i] = new Block[9];
            AddBlocks(i);
        }

        AddButton();

    }

    private void AddButton()
    {

        var position = new Vector2(-0.5f, -4.5f);
        var size = new Vector2(1, 1);

        button = new GameObject("Button");
        var spriteRenderer = button.AddComponent<SpriteRenderer>();
        //var sprite = Resources.Load<Sprite>("fudgefuckericons/icons_08");

        var texture = Resources.Load<Texture2D>("ui/buttons/play");

        //Debug.LogError("error!" + texture);

        var sprite = Sprite.Create(texture, new Rect(0, 0, 112, 110), new Vector2(0, 0));

        spriteRenderer.sprite = sprite;

        button.transform.position = position;

    }

    // Update is called once per frame
    void Update()
    {
        frame++;

        if (!ignoreInput.Value)
        {

            if (!Falling())
            {
                if (MissingBlocks())
                {
                    if (ignoreInput.CompareAndSet(false, true))
                    {
                        ReplaceMissingBlocks();
                        replaceFrame = frame;
                        ignoreInput.CompareAndSet(true, false);

                    }
                }

                var updateRequired = true;
                if (CheckBlocks())
                {
                    DestroyBlocks();

                    updateRequired = false;
                }


                if (updateRequired)
                {

                    if (ignoreInput.CompareAndSet(false, true))
                    {
                        ReplaceMissingBlocks();
                        ignoreInput.CompareAndSet(true, false);

                    }

                }

                var down = Input.GetMouseButtonDown(0);
                var up = Input.GetMouseButtonUp(0);
                var pressed = Input.GetMouseButton(0);


                if (up)
                {

                    var worldpos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                    var myloc = button.transform.localPosition;

                    if (worldpos.x >= myloc.x && worldpos.x <= myloc.x + 1)
                    {
                        if (worldpos.y >= myloc.y && worldpos.y <= myloc.y + 1)
                        {

                            if (ignoreInput.CompareAndSet(false, true))
                            {
                                //Debug.Log("Clicked Play");
                                DestroyAllBlocks();
                                ReplaceMissingBlocks();
                                ignoreInput.CompareAndSet(true, false);
                            }
                            //StartCoroutine(controller.Clicked(row, col));
                        }
                    }
                }
            }
        }

    }

    private void UpdateDebugData()
    {
        if (text == null)
        {
            text = GameObject.Find("DebugText");
            Debug.Log("got text " + text);
            textMesh = text.GetComponent<TextMeshProUGUI>();
            var comps = text.GetComponents<Component>();
            foreach (var comp in comps)
            {
                Debug.Log("got text " + comp);
            }



        }

        var status = "Frame: " + frame + "\n" +
        "ignoreInput: " + ignoreInput.Value + "\n" +
        "Falling: " + Falling() + "\n" +
        "Missing Blocks: " + MissingBlocks() + "\n" +
        "Replace Frame:" + replaceFrame + "\n" +
        "Missing Block Counts: ";

        for (var col = 0; col < missingBlockCount.Length; col++)
        {
            status += missingBlockCount[col] + " ";
        }

        status += "\n";

        textMesh.SetText(status);
    }

    private bool MissingBlocks()
    {
        if (blocks != null)
        {
            for (var i = 0; i < blocks.Length; i++)
            {
                for (var j = 0; j < blocks[i].Length; j++)
                {
                    if (blocks[i][j] is null)
                    {

                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void ReplaceMissingBlocks()
    {
        for (var j = 0; j < 9; j++)
        {

            var missingBlocks = 0;

            for (var i = 0; i < 9; i++)
            {
                if (blocks[i][j] is null)
                {
                    missingBlocks++;
                }
                else
                {
                    if (missingBlocks > 0)
                    {
                        blocks[i - missingBlocks][j] = blocks[i][j];
                        blocks[i][j].row = i - missingBlocks;
                    }
                }

            }

            missingBlockCount[j] = missingBlocks;

            if (missingBlocks > 0)
            {
                for (var m = 0; m < missingBlocks; m++)
                {
                    var newRow = (9 - missingBlocks) + m;
                    AddBlock(newRow, j, missingBlocks);
                    //Debug.Log("Adding block " + m + " col " + j + " missing " + missingBlocks);
                }
            }
        }
    }

    private void DestroyBlocks()
    {

        for (var row = 0; row < blocks.Length; row++)
        {

            for (var col = 0; col < blocks[row].Length; col++)
            {

                if (blocks[row][col].markForDelete)
                {
                    DestroyBlock(row, col);
                }

            }
        }

    }

    /**
    * Check for blocks for +3 in row or col
    * and potential moves
*/
    private bool CheckBlocks()
    {

        for (var row = 0; row < blocks.Length; row++)
        {

            for (var col = 0; col < blocks[row].Length; col++)
            {

                if (CheckBlock(row, col))
                {
                    return true;
                }

            }
        }
        return false;
    }

    private bool CheckBlock(int row, int col)
    {

        if (!blocks[row][col].markForDelete)
        {
            var iconNum = blocks[row][col].iconNum;

            // check row
            var countForward = BlockCountForward(row, col, iconNum);

            if (countForward > 2)
            {
                for (var delCol = 0; delCol < countForward; delCol++)
                {
                    blocks[row][col + delCol].markForDelete = true;
                }

                return true;
            }

            // check col
            var countUp = BlockCountUp(row, col, iconNum);

            if (countUp > 2)
            {
                for (var delRow = 0; delRow < countUp; delRow++)
                {
                    blocks[row + delRow][col].markForDelete = true;
                }

                return true;
            }
            else if (countForward > 1 && countUp > 1)
            {
                blocks[row][col].markForDelete = true;
                blocks[row + 1][col].markForDelete = true;
                blocks[row][col + 1].markForDelete = true;
                blocks[row + 1][col + 1].markForDelete = true;
            }
        }

        return false;

    }

    private int BlockCountForward(int row, int col, int iconNum)
    {
        var countForward = 1;
        for (var checkCol = col + 1; checkCol < 9; checkCol++)
        {
            var checkColIcon = blocks[row][checkCol].iconNum;
            if (checkColIcon == iconNum)
            {
                countForward++;
            }
            else
            {
                break;
            }
        }
        return countForward;
    }

    private int BlockCountUp(int row, int col, int iconNum)
    {
        var countUp = 1;
        for (var checkRow = row + 1; checkRow < 9; checkRow++)
        {
            var checkRowIcon = blocks[checkRow][col].iconNum;
            if (checkRowIcon == iconNum)
            {
                countUp++;
            }
            else
            {
                break;
            }
        }
        return countUp;
    }

    private bool Falling()
    {
        if (blocks != null)
        {
            for (var i = 0; i < blocks.Length; i++)
            {
                for (var j = 0; j < blocks[i].Length; j++)
                {
                    if (blocks[i][j] != null && blocks[i][j].falling)
                    {

                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void DestroyAllBlocks()
    {
        for (var i = 0; i < blocks.Length; i++)
        {
            for (var j = 0; j < blocks[i].Length; j++)
            {
                DestroyBlock(i, j);
            }
        }

    }

    private void DestroyBlock(int row, int col)
    {
        Destroy(blocks[row][col].gameObject);
        blocks[row][col] = null;
        //Debug.Log("Destroy block " + row + " " + col);
    }

    internal IEnumerator Clicked(int row, int col)
    {

        try
        {
            if (ignoreInput.CompareAndSet(false, true))
            {
                DestroyBlock(row, col);
            }
        }
        finally
        {
            ignoreInput.CompareAndSet(true, false);
        }

        yield return null;
    }

    void Awake()
    {
        // Uncommenting this will cause framerate to drop to 10 frames per second.
        // This will mean that FixedUpdate is called more often than Update.
        //Application.targetFrameRate = 10;
        StartCoroutine(Loop());
    }

    // Update both CountsPerSecond values every second.
    IEnumerator Loop()
    {
        while (true)
        {
            UpdateDebugData();
            yield return new WaitForSeconds(0.2f);

        }
    }


}
