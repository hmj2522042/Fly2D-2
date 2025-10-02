using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Wall : MonoBehaviour
{
    [SerializeField] private float speed;


    // Update is called once per frame
    void FixedUpdate()
    {
        if(GameManager.Instance.isGameOver == false)
        {
            transform.position -= new Vector3(speed, 0, 0);
        }
        if(transform.localPosition.x < -16.0f)
        {
            Destroy(gameObject);
        }
    }
}
