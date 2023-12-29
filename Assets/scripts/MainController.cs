using System;
using System.Collections;
using UnityEngine;

public class MainController : MonoBehaviour
{

    const int WAIT_FRAMES = 25;

    private int frame = 0;

    public Block[][] blocks;

    private int blocksCount = 0;
    private int waitTillFrame = 0;
    private Footer backCmp;
    private Header headCmp;

    private AtomicBoolean ignoreInput = new();

    void AddBlock(int row, int col)
    {
        var blk = new GameObject("Block" + blocksCount);

        var blockCmp = blk.AddComponent<Block>();

        blocksCount++;
        blockCmp.col = col;
        blockCmp.startRow = row;
        blockCmp.controller = this;

        if (row == 9)
        {
            row = 8;
        }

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

    }

    // Update is called once per frame
    void Update()
    {
        frame++;

        if (!Falling())
        {
            CheckFor3();
        }

    }

    private void CheckFor3()
    {
        throw new NotImplementedException();
    }

    private bool Falling()
    {
        for (var i = 0; i < blocks.Length; i++)
        {
            for (var j = 0; j < blocks[i].Length; j++)
            {
                if (blocks[i][j].falling)
                {

                    return true;
                }
            }
        }
        return false;
    }

    private void DestroyAllBlocks()
    {
        var allBocks = GameObject.FindGameObjectsWithTag("block");

        foreach (var b in allBocks)
        {
            Destroy(b);
        }

    }

    internal IEnumerator Clicked(int row, int col)
    {

        try
        {
            if (ignoreInput.CompareAndSet(false, true))
            {

                Destroy(blocks[row][col].gameObject);
                for (var i = row; i < 8; i++)
                {
                    blocks[i][col] = blocks[i + 1][col];
                    blocks[i][col].row = i;
                }
                AddBlock(9, col);
            }
        }
        finally
        {
            ignoreInput.CompareAndSet(true, false);
        }

        yield return null;
    }


}
