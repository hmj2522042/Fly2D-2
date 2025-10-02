using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool isGameOver { get; set; }
    public BackgroundController backgroundController { get; set; }

    public int score;
    public int highScore = 0;
    // ƒVƒ“ƒOƒ‹ƒgƒ“ˆ—
    public static GameManager Instance { get; private set; }
    void Awake()
    {
        Application.targetFrameRate = 60;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // ‚·‚Å‚É‚ ‚é‚È‚ç©•ª‚ğÁ‚·
            return;
        }

        Instance = this;
    }
    private void Start()
    {
        isGameOver = false;
        backgroundController = GameObject.Find("BackGroundController").GetComponent<BackgroundController>();
    }
}
