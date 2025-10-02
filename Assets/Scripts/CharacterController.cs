using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    [SerializeField] private float rotSpeed = 3.0f;

    [Header("ジャンプした際の頭の角度")]
    [SerializeField] private float jumpRot = 45.0f;

    [Header("爆発パーティクル")]
    [SerializeField] private ParticleSystem explosion;

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource audioSource2;

    [SerializeField] AudioClip[] clip;

    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject resultText;

    // Start is called before the first frame update
    void Start()
    {
        scoreText.text = "SCORE: " + GameManager.Instance.score;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.isGameOver == false)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log("jump");
                Vector2 power = new Vector2(0.0f, jumpPower);
                rb.velocity = Vector2.zero;
                rb.AddForce(power);
                transform.eulerAngles = new Vector3(0, 0, jumpRot);
            }
        }
    }

    void FixedUpdate()
    {
        if(GameManager.Instance.isGameOver == false)
        {
            rb.AddForce(new Vector3(0, gravity, 0));
            if (rb.velocity.y < minYVeclocity)
            {
                rb.velocity = new Vector2(0, minYVeclocity);
            }

            Vector3 rot = transform.eulerAngles;

            Debug.Log(transform.eulerAngles.z);
            if (transform.eulerAngles.z < 360 && transform.eulerAngles.z > 270 || transform.eulerAngles.z >= 0 && transform.eulerAngles.z <= jumpRot + 0.1f && rb.velocity.y <= 0)
            {
                transform.eulerAngles = new Vector3(0, 0, transform.eulerAngles.z - rotSpeed);
            }
            else
            {
                Debug.Log("範囲外の角度です");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("ゲームオーバー");

        GameManager.Instance.isGameOver = true;

        audioSource2.PlayOneShot(clip[1]);

        resultText.SetActive(true);

        explosion.Play();
        audioSource.Stop();
        rb.velocity = Vector2.zero;
        GetComponent<SpriteRenderer>().enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("ポイントゲット");

        audioSource2.PlayOneShot(clip[0]);

        GameManager.Instance.score++;

        scoreText.text = "SCORE: " + GameManager.Instance.score;
    }
}
