using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_controler : MonoBehaviour
{
    public float moveSpeed = 15f;
    public float toplimit;// limit del toop
    public float botlimit;// limit del botom
    public bool useArrowKeys = false;//if true, arrow used, if false, w and s used

    public bool IA;
    public GameObject ball;
    public float IAFollowTolerance;

    void Update()
    {
        if (IA == false)
        {
            MovePaddle();
        }
        else
        {
            MovePaddleIA();
        }
    }
    void MovePaddle()
    {
        this.gameObject.transform.position = new Vector3(this.gameObject.transform.position.x, ConstrainPaddle(), this.gameObject.transform.position.z);
    }
    float ConstrainPaddle()

    {
        float nuevaY = this.gameObject.transform.position.y + (PaddleDirection() * moveSpeed * Time.deltaTime);

        if (nuevaY < botlimit)
        {
            nuevaY = botlimit;
        }
        if (nuevaY > toplimit)
        {
            nuevaY = toplimit;
        }

        return nuevaY;
    }




    float PaddleDirection()
    {
        float direccion = 0f;
        if (useArrowKeys == true)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                direccion = 1f;
                Debug.Log("UpArrow key is pressed ");
            }

            if (Input.GetKey(KeyCode.DownArrow))
            {
                direccion = -1f;
                Debug.Log("DownArrow key is pressed");
            }

        }
        else
        {
            if (Input.GetKey(KeyCode.W))
            {
                direccion = 1f;
                Debug.Log("W key is pressed ");
            }

            if (Input.GetKey(KeyCode.S))
            {
                direccion = -1f;
                Debug.Log(" S key is pressed");
            }
        }
        return direccion;
    }
    void MovePaddleIA()
    {
        float direccion = 0;
        float diferencia = ball.transform.position.y - transform.position.y;


        if (diferencia > IAFollowTolerance)
        {
            direccion = 1;
        }
        else if (diferencia < -IAFollowTolerance)
        {
            direccion = -1;
        }

        float nuevaY = this.gameObject.transform.position.y + (direccion * moveSpeed * Time.deltaTime);

        if (nuevaY < botlimit)
        {
            nuevaY = toplimit;
        }
        if (nuevaY > toplimit)
        {
            nuevaY = botlimit;
        }

        transform.position=new Vector3(transform.position.x,nuevaY,transform.position.z);
    }
}



