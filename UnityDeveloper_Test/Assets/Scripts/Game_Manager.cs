using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Game_Manager : MonoBehaviour
{
    [Header("Timer")]
    public float timeLimit = 120f; // 2 minutes
    private float currentTime;

    public TextMeshProUGUI timerText;

    [Header("Player")]
    public Graviti_control player;

    private bool gameOver = false;

    public int totalCubes = 5;
    private int collectedCubes = 0;

    public TextMeshProUGUI gameOverText;

    // Start is called before the first frame update
    void Start()
    {
        currentTime = timeLimit;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver) return;

        UpdateTimer();
        CheckFallCondition();
    }

    void UpdateTimer()
    {
        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            GameOver("Time Up!");
        }

        DisplayTime();
    }
    void DisplayTime()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }
    void CheckFallCondition()
    {
        if (!player.IsGrounded())
        {
            // If falling too long → game over
            if (player.GetFallTime() > 60f)
            {
                GameOver("Fell into void!");
            }
            if (currentTime <= 0)
            {
                currentTime = 0;

                if (collectedCubes < totalCubes)
                {
                    GameOver("Time Up! Not all cubes collected");
                }
            }
        }
    }
    void GameOver(string reason)
    {
        
        {
            gameOver = true;

            Debug.Log("GAME OVER: " + reason);

            // Show UI
            if (gameOverText != null)
            {
                gameOverText.gameObject.SetActive(true);
                gameOverText.text = "GAME OVER\n" + reason;
            }

            // Stop game
            Time.timeScale = 0f;
        }
    }
     

    public void CollectCube()
    {
        collectedCubes++;

        Debug.Log("Collected: " + collectedCubes + "/" + totalCubes);



        if (collectedCubes >= totalCubes)
        {
            WinGame();
        }
    }
    void WinGame()
    {
        Debug.Log("YOU WIN!");

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "YOU WIN!";
        }

        Time.timeScale = 0f;
    }


}
