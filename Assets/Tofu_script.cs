using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;

public class Tofu_script : MonoBehaviour
{
    public Rigidbody2D TofuRigidBody;
    public float jumpStrngth;
    public float jumpSmoothingAngle;
    public LogicScript logic;
    public bool TofuAlive= true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    // Update is called once per frame
    void Update()
    {
        GameObject tofuObject = gameObject;
        Vector3 tofuPosition= tofuObject.transform.position;
        float YtofuPosition = tofuPosition.y;
        if (Input.GetKeyDown(KeyCode.Space) &&TofuAlive)
        {
            TofuRigidBody.linearVelocity = Vector2.up * jumpStrngth;

        }
        TofuRigidBody.rotation= TofuRigidBody.linearVelocity.y*jumpSmoothingAngle;
        if (YtofuPosition>6||YtofuPosition<-6 )
        {
            logic.gameOver();
            TofuAlive = false;
        }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        TofuAlive = false;
    }
    
}
