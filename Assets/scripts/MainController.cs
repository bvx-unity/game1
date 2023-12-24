using System.Collections.Generic;
using UnityEngine;

public class MainController : MonoBehaviour
{

    private int frame = 0;

    public List<Block> blocks = new List<Block>();

    private int blocksCount = 0;

    void AddBlocks()
    {
        for (int i = 0; i < 10; i++)
        {
            var blk = new GameObject("Block" + blocksCount);

            var blockCmp = blk.AddComponent<Block>();

            blocksCount++;

            blockCmp.setCol(i);
            blockCmp.setBlocks(blocks);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        AddBlocks();

    }

    // Update is called once per frame
    void Update()
    {
        frame++;


        if (frame % 100 == 0)
        {
            if (blocksCount < 90)
            {
                AddBlocks();
            }
        }


    }
}
