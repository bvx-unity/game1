using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;



public class MainController : MonoBehaviour
{

    const int MAX_BLOCKS = 190;

    private int frame = 0;

    public Block[][] blocks;

    private int blocksCount = 0;

    void AddBlocks(int row)
    {


        for (int i = 0; i < 9; i++)
        {
            var blk = new GameObject("Block" + blocksCount);

            var blockCmp = blk.AddComponent<Block>();

            blocksCount++;
            blockCmp.col = i;
            blockCmp.row = row;
            blockCmp.controller = this;

            blocks[row][i] = blockCmp;

        }
    }

    // Start is called before the first frame update
    void Start()
    {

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

    }

    private void DestroyAllBlocks()
    {
        var allBocks = GameObject.FindGameObjectsWithTag("block");

        foreach (var b in allBocks)
        {
            Destroy(b);
        }

    }

    internal void Clicked(int row, int col)
    {
        Destroy(blocks[row][col].gameObject);
        blocks[row][col] = null;
    }
}
