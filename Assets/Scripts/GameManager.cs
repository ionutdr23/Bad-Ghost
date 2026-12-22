using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float timeLeft = 180f;
    public TMP_Text timerText;
    public TMP_Text counterText;
    public TMP_Text resultText;
    public GameObject resultPanel;
    public PlayerMovement playerMovement;
    public TMP_Text penaltyText;
    public GameObject startPanel;

    private int touristsLeft;
    private bool gameOver = false;

    void Start()
    {
        touristsLeft = GameObject.FindGameObjectsWithTag("Tourist").Length;
        resultPanel.SetActive(false);
        UpdateCounter();
        penaltyText.gameObject.SetActive(false);
        startPanel.SetActive(true);
        playerMovement.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame("Sunrise! The tourists stayed...");
        }

        int minutes = (int)(timeLeft / 60f);
        int seconds = (int)(timeLeft % 60f);
        timerText.text = minutes + ":" + seconds.ToString("00");
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        playerMovement.enabled = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TouristLeft()
    {
        touristsLeft--;
        UpdateCounter();

        if (touristsLeft <= 0)
        {
            EndGame("The house is yours again!");
        }
    }

    public void LoseTime(float seconds)
    {
        timeLeft -= seconds;
        penaltyText.text = "-" + seconds + " seconds!";
        penaltyText.gameObject.SetActive(true);

        CancelInvoke("HidePenalty");
        Invoke("HidePenalty", 1.5f);
    }

    void HidePenalty()
    {
        penaltyText.gameObject.SetActive(false);
    }

    void UpdateCounter()
    {
        counterText.text = "Tourists: " + touristsLeft;
    }

    void EndGame(string message)
    {
        gameOver = true;
        resultText.text = message;
        resultPanel.SetActive(true);
        playerMovement.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}