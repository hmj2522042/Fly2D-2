using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    [SerializeField] private List<MyList> backGround = new List<MyList>();
    [SerializeField] private float[] speed;

    [SerializeField] private float startX;
    [SerializeField] private float endX;
    [SerializeField]private int backGroundType; // 0~3

    // Update is called once per frame
    void Start()
    {
        GameObject obj = Instantiate(backGround[backGroundType].array[0], new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        obj.transform.SetParent(transform);

        for (int i = 1;i < 5;i++)
        {
            obj = Instantiate(backGround[backGroundType].array[i], new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            obj.transform.SetParent(transform);

            obj = Instantiate(backGround[backGroundType].array[i], new Vector3(startX, 0.0f, 0.0f), Quaternion.identity);
            obj.transform.SetParent(transform);
        }
    }

    public void GenerateBackground(int layer)
    {
        GameObject obj = Instantiate(backGround[backGroundType].array[layer], new Vector3(startX, 0.0f, 0.0f), Quaternion.identity);
        obj.transform.SetParent(transform);
    }

    public float GetEndXPos()
    {
        return endX;
    }
}

[System.Serializable]
class MyList
{
    public List<GameObject> array = new List<GameObject>();
}
