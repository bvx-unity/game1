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


    void AddBlock(int row, int col, int missingBlocks = 0)
    {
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

        //AddHeader();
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

        // Debug.LogWarning("Update");

        // if (Input.GetMouseButton(0))
        // {
        //     Debug.LogError("Click");
        // }

        if (!ignoreInput.Value)
        {
            if (MissingBlocks())
            {
                if (ignoreInput.CompareAndSet(false, true))
                {
                    ReplaceMissingBlocks();
                    ignoreInput.CompareAndSet(true, false);

                }
            }
            else
            {
                if (!Falling())
                {
                    var updateRequired = true;
                    if (!CheckFor3Row())
                    {
                        if (!CheckFor3Col())
                        {
                            updateRequired = false;
                        }
                    }

                    if (updateRequired)
                    {

                        if (ignoreInput.CompareAndSet(false, true))
                        {
                            ReplaceMissingBlocks();
                            ignoreInput.CompareAndSet(true, false);

                        }

                    }
                }
            }
        }



    }

    private bool MissingBlocks()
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
            if (missingBlocks > 0)
            {
                for (var m = 9 - missingBlocks; m < 9; m++)
                {
                    AddBlock(m, j, missingBlocks);
                    //Debug.Log("Adding block " + m + " col " + j + " missing " + missingBlocks);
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


}
