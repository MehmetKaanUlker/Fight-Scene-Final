using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject startMenu;
    public GameObject InGameMenu;
    public GameObject gameOverMenu;

    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI resultText;

    public PlayerMovement playerMovement;

    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {

        Time.timeScale = 1f;

        startMenu.SetActive(true);
        InGameMenu.SetActive(false);
        gameOverMenu.SetActive(false);

        playerMovement.canMove = false;

        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "FIGHT!";
        yield return new WaitForSeconds(1f);

        startMenu.SetActive(false);
        InGameMenu.SetActive(true);

        playerMovement.canMove = true;
    }

    public void ShowWin()
    {
        if (gameEnded) return;

        gameEnded = true;
        resultText.text = "YOU WIN!";
        EndGame();
    }

    public void ShowLose()
    {
        if (gameEnded) return;

        gameEnded = true;
        resultText.text = "YOU LOSE!";
        EndGame();
    }

    void EndGame()
    {
        gameOverMenu.SetActive(true);
        InGameMenu.SetActive(false);

        playerMovement.canMove = false;

    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}