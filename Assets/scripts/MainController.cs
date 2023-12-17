using System.Collections.Generic;
using UnityEngine;

public class MainController : MonoBehaviour
{

    private List<Block> blocks = new List<Block>();

    private int frame = 0;

    void AddBlocks()
    {
        for (int i = 0; i < 10; i++)
        {
            blocks.Add(new Block(i));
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
            if (blocks.Count < 190)
            {
                AddBlocks();
            }
        }

        foreach (Block b in blocks)
        {
            b.Move();
        }
    }
}
