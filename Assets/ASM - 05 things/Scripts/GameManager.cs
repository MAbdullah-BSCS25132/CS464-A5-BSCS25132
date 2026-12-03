using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    int lastSecond = -1;
    public GameObject restartPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI liveScoreText;
    public int coinsToWin = 20;
    public GameObject nextLevelButton;
    public TextMeshProUGUI levelText;
    public string levelName = "Level 1";
    public bool enableBonus = true;
    public TextMeshProUGUI timerText;
    public float timeLimit = 60f;
    float timeLeft;
    bool gameOver = false;
    public GameObject redCoinPrefab;
    public GameObject blueCoinPrefab;
    public int blueCoinCount = 50;
    public float blueSpawnRadius = 6f; // how far from the ball coins can appear
    public TextMeshProUGUI bonusText;
    int bonusCollected = 0;
    public float areaX = 9f;
    public float areaZ = 9f;

    int redCoinScore;          // the score at which red coin appears
    bool redCoinSpawned = false; // makes sure it spawns only once
    public TextMeshProUGUI heartsText;
    public TextMeshProUGUI livesText;
    public int startLives = 3;

    int lives;
    Health playerHealth;
    Rigidbody playerRb;
    Vector3 startPos;
    void Awake()
    {
        timeLeft = timeLimit;
        instance = this;
        restartPanel.SetActive(false); // hide panel at start
        redCoinScore = Random.Range(1, 11); // gives a number from 1 to 10
        levelText.text = levelName;
        lives = startLives;
    }
    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        playerHealth = p.GetComponent<Health>();
        playerRb = p.GetComponent<Rigidbody>();
        startPos = p.transform.position; // we respawn here

        heartsText.text = "Hearts: " + playerHealth.current;
        livesText.text = "Lives: " + lives;
    }
    void Update()
    {
        if (gameOver) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame("Time's Up! :(");
        }

        //timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
        int sec = Mathf.CeilToInt(timeLeft);
        if (sec != lastSecond)
        {
            lastSecond = sec;
            timerText.SetText("Time: {0:0}", sec);
        }
    }
    public void CoinCollected(int score)
    {
        if (gameOver) return;
        //heartsText.text = "Hearts: " + Mathf.Max(playerHealth.current, 0);

        //if (Input.GetKeyDown(KeyCode.H)) playerHealth.TakeDamage(1); // TEST ONLY, delete later

        playerScore = score;
        Debug.Log("Score: " + score);
        liveScoreText.text = "Score: " + score;

        if (enableBonus && !redCoinSpawned && score == redCoinScore)
        {
            SpawnRedCoin();
        }

        if (score >= coinsToWin)
        {
            EndGame("You Win!", true);
        }
    }
    void SpawnRedCoin()
    {
        redCoinSpawned = true;

        Vector3 pos = new Vector3(
            Random.Range(-areaX, areaX),
            0.5f,
            Random.Range(-areaZ, areaZ)
        );

        Instantiate(redCoinPrefab, pos, redCoinPrefab.transform.rotation);
        Debug.Log("Red coin spawned at score " + redCoinScore);
    }
    public void SpawnBlueCoins(Vector3 center)
    {
        bonusCollected = 0;
        bonusText.gameObject.SetActive(true); // show the hidden text
        bonusText.text = "BonusCoins: 0/" + blueCoinCount;
        for (int i = 0; i < blueCoinCount; i++)
        {
            // pick a random direction on a circle, and a random distance from the ball
            Vector2 dir = Random.insideUnitCircle.normalized;
            float distance = Random.Range(2f, blueSpawnRadius);

            float x = Mathf.Clamp(center.x + dir.x * distance, -areaX, areaX);
            float z = Mathf.Clamp(center.z + dir.y * distance, -areaZ, areaZ);

            Vector3 pos = new Vector3(x, 0.5f, z);
            Instantiate(blueCoinPrefab, pos, blueCoinPrefab.transform.rotation);
        }
    }
    public void BlueCoinCollected()
    {
        bonusCollected++;
        bonusText.text = "BonusCoins: " + bonusCollected + "/" + blueCoinCount;
    }
    int playerScore = 0;
    public void EndGame(string message, bool won = false)
    {
        if (gameOver) return;

        gameOver = true;
        scoreText.text = message + "\nTotal Score: " + playerScore;
        nextLevelButton.SetActive(won); // show Next Level only if the player won
        restartPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void LoadNextLevel()
    {
        Time.timeScale = 1f; // un-pause

        int next = SceneManager.GetActiveScene().buildIndex + 1;

        if (next >= SceneManager.sceneCountInBuildSettings)
            next = 0; // after the last level, go back to Level 1

        SceneManager.LoadScene(next);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // un-pause the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void UpdateHearts()
    {
        heartsText.text = "Hearts: " + Mathf.Max(playerHealth.current, 0);
        if (playerHealth.current <= 0 && !gameOver) LoseLife();
    }
    void LoseLife()
    {
        lives--;
        livesText.text = "Lives: " + Mathf.Max(lives, 0);

        if (lives <= 0)
        {
            EndGame("Game Over!");
            return;
        }

        // respawn immediately
        playerRb.linearVelocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;
        playerRb.transform.position = startPos;
        playerHealth.ResetHealth(2f); // full hearts and 2 seconds of protection
        heartsText.text = "Hearts: " + playerHealth.current;
    }
}