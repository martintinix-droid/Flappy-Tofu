using System;
using UnityEngine;

public class WallMiddle : MonoBehaviour
{
    public LogicScript logic;
    public int AddedScore = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic= GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.gameObject.layer == 3)
        {
            Console.WriteLine("Pipe collicion");
            logic.addScore(AddedScore);
        }
        
    }
}
