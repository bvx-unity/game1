using System;
using System.Collections.Generic;
using UnityEngine;



public class MainController : MonoBehaviour
{

    const int MAX_BLOCKS = 190;

    private int frame = 0;

    public Block[] blocks = null;

    private int blocksCount = 0;

    public Block lastBlock = null;

    void AddBlocks()
    {
        for (int i = 0; i < 10; i++)
        {
            var blk = new GameObject("Block" + blocksCount);

            var blockCmp = blk.AddComponent<Block>();

            if (blocksCount == MAX_BLOCKS - 1)
            {
                lastBlock = blockCmp;
            }

            blocksCount++;

            blockCmp.setCol(i);
            blockCmp.setBlocks(blocks);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        blocks = new Block[10];

        AddBlocks();

    }

    // Update is called once per frame
    void Update()
    {
        frame++;


        if (frame % 100 == 0)
        {
            if (blocksCount < MAX_BLOCKS)
            {
                AddBlocks();
            }
        }


        if (lastBlock != null && !lastBlock.getDirection())
        {
            DestroyAllBlocks();
            lastBlock = null;
            for (var i = 0; i < blocks.Length; i++)
            {
                blocks[i] = null;
            }
            blocksCount = 0;
        }

    }

    private void DestroyAllBlocks()
    {
        var allBocks = GameObject.FindGameObjectsWithTag("block");

        foreach (var b in allBocks)
        {
            Destroy(b);
        }

    }
}
