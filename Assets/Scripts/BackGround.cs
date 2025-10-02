using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGround : MonoBehaviour
{
    [SerializeField] private int layer;
    [SerializeField] private float speed;

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(speed, 0.0f, 0.0f);

        if (transform.localPosition.x < GameManager.Instance.backgroundController.GetEndXPos())
        {
            GameManager.Instance.backgroundController.GenerateBackground(layer);
            Destroy(gameObject);
        }
    }
}
