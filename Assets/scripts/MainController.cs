using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainController : MonoBehaviour
{

    private int frame = 0;

    public Block[][] blocks;

    private int blocksCount = 0;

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
            if (!CheckFor3Row())
            {
                if (!CheckFor3Col())
                {

                }
            }
        }

    }

    private bool CheckFor3Col()
    {
        List<Block> matchRow = new();
        var currentColour = -1;
        for (var j = 0; j < blocks.Length; j++)
        {
            for (var i = 0; i < blocks.Length; i++)
            {


                if (currentColour != blocks[i][j].iconNum || j == blocks.Length + 1)
                {

                    if (matchRow.Count > 2)
                    {
                        foreach (var db in matchRow)
                        {

                            DestroyBlock(db.row, db.col);
                        }
                        return true;
                    }

                    currentColour = blocks[i][j].iconNum;
                    matchRow = new()
                    {
                        blocks[i][j]
                    };
                }
                else
                {
                    matchRow.Add(blocks[i][j]);
                }

            }
        }
        return false;
    }

    private bool CheckFor3Row()
    {
        List<Block> matchRow = new();
        var currentColour = -1;
        for (var i = 0; i < blocks.Length; i++)
        {

            for (var j = 0; j < blocks[i].Length; j++)
            {
                if (currentColour != blocks[i][j].iconNum || j == blocks[i].Length + 1)
                {

                    if (matchRow.Count > 2)
                    {
                        foreach (var db in matchRow)
                        {

                            DestroyBlock(db.row, db.col);
                        }
                        return true;
                    }

                    currentColour = blocks[i][j].iconNum;
                    matchRow = new()
                    {
                        blocks[i][j]
                    };
                }
                else
                {
                    matchRow.Add(blocks[i][j]);
                }

            }
        }
        return false;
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

    private void DestroyBlock(int row, int col)
    {
        Destroy(blocks[row][col].gameObject);
        for (var i = row; i < 8; i++)
        {
            blocks[i][col] = blocks[i + 1][col];
            blocks[i][col].row = i;
        }
        AddBlock(9, col);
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


}
