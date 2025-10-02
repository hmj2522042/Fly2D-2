using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallGenerator : MonoBehaviour
{
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private float generateDelayTime; // ŽŸ‚Ì•Ç¶¬‚Ü‚Å‚ÌŽžŠÔ
    [SerializeField] private float minY;
    [SerializeField] private float maxY;
    [SerializeField] private float startX;

    private float time;

    private void Start()
    {
        Instantiate(wallPrefab, new Vector3(startX, Random.Range(minY, maxY), 0.0f), Quaternion.identity);
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.isGameOver == false)
        {
            // •Ç‚Ì¶¬
            if (time > generateDelayTime)
            {
                Instantiate(wallPrefab, new Vector3(startX, Random.Range(minY, maxY), 0.0f), Quaternion.identity);
                time = 0.0f;
            }
            time += Time.deltaTime;
        }
    }
}
