using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    Rigidbody2D rb;
    [Header("重力関連")]
    [SerializeField] private float gravity = -40.0f;
    [SerializeField] private float minYVeclocity = -20.0f;

    [Header("ジャンプ力")]
    [SerializeField] private float jumpPower = 1000.0f;

    [Header("角速度")]
    [SerializeField] private float rotSpeed = -3.0f;

    private float rotZ;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();    
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Debug.Log("jump");
            Vector2 power = new Vector2(0.0f, jumpPower);
            rb.velocity = Vector2.zero;
            rb.AddForce(power);
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(new Vector3(0, gravity, 0));
        if(rb.velocity.y < minYVeclocity)
        {
            rb.velocity = new Vector2(0, minYVeclocity);
        }

        Debug.Log(transform.localRotation);
        if(transform.eulerAngles.z > -90)
        {
            transform.eulerAngles = new Vector3(0, 0, transform.eulerAngles.z + rotSpeed);
        }
    }
}
