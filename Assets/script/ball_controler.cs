using System.Collections;
using System.Collections.Generic;
using System.Net.Security;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;


public class ball_controler : MonoBehaviour
{
    public float Ballvelocity = 10f;
    public float velocityMulty = 1;
    public Game_Manager game_manager;

    AudioSource _audioSource;



    private Rigidbody2D _rb;
    float _lastHorizontalDirection = 1f;
    public float timeAlive = 0f;

    // Start is called before the first frame update
    void Start()
    {
        _rb = this.gameObject.GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();

        LaunchBall(0);

    }

    // Update is called once per frame
    void FixedUpdate()
    {


        if (_rb.velocity.magnitude > Ballvelocity)
        {
            _rb.velocity = _rb.velocity.normalized * Ballvelocity;
        }

        if (Mathf.Abs(_rb.velocity.x) >= Ballvelocity * 0.3f)
        {
            _lastHorizontalDirection = Mathf.Sign(_rb.velocity.x);
        }
        else
        {
            float yDirection = Mathf.Sign(_rb.velocity.y);

            if (yDirection == 0f)
            {
                yDirection = 1f;
            }

            float minX = 0.3f;
            float y = Mathf.Sqrt(1f - minX * minX);

            _rb.velocity = new Vector2(
                _lastHorizontalDirection * minX,
                yDirection * y
            ) * Ballvelocity;

        }
    }
    void LaunchBall(int dir)
    {
        velocityMulty = 1f;
        timeAlive = 0f;
        Ballvelocity = 10f;

        this.transform.position = new Vector3(0, 0, 0);
        if (dir == 0)
        {
            _lastHorizontalDirection = Random.value > 0.5f ? 1f : -1f;
        }
        else
        {
            _lastHorizontalDirection = dir;
        }



        float yVelocity = Random.Range(-0.7f, 0.7f);

        _rb.velocity = new Vector2(
            _lastHorizontalDirection,
            yVelocity
        ).normalized * Ballvelocity;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall_R"))
        {
            LaunchBall(-1);
            Debug.Log("patatade");
            game_manager.puntosjugador1++;
            
            
        }
        if (collision.gameObject.CompareTag("Wall_L"))
        {
            LaunchBall(1);
            Debug.Log("patataiz");
            game_manager.puntosjugador2++;
        }

        Debug.Log ("ballhit");
        _audioSource.Play();
        _audioSource.pitch = Random.Range(0.8f, 1.2f);
        
        game_manager.UpdatePointsText();
    }
    private void Update()
    {
        timeAlive += Time.deltaTime;
        if(timeAlive > 2f && velocityMulty < 2f)
        {
            velocityMulty += 0.25f;
           
            Ballvelocity *= velocityMulty;
            timeAlive = 0f;
        }
    }

}


