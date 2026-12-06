using TMPro;
using UnityEngine;

// Singleton that owns the game state (playing / over) and shows the "You Won" / "You Lose" message.
// The player and the enemy only report to it - they don't decide who won.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject resultPanel;   // dark panel over the whole screen, hidden at start
    [SerializeField] private TMP_Text resultText;      // centered UI text (anchors 0.5 / 0.5) inside the panel
    [SerializeField] private string winMessage = "You Won";
    [SerializeField] private string loseMessage = "You Lose";

    private bool isGameOver;   // true after someone won, so the game ends only once

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        HideResult();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Safe to call from any script, even if there is no GameManager in the scene.
    public static bool IsGameOver()
    {
        return Instance != null && Instance.isGameOver;
    }

    // Called by the enemy when its health reaches 0.
    public void PlayerWon()
    {
        EndGame(winMessage);
    }

    // Called by the player when its health reaches 0.
    public void PlayerLost()
    {
        EndGame(loseMessage);
    }

    // Ends the game once and shows the result on the screen.
    private void EndGame(string message)
    {
        if (isGameOver)
            return;

        isGameOver = true;
        Debug.Log(message);
        ShowResult(message);
    }

    private void HideResult()
    {
        if (resultPanel == null || resultText == null)
        {
            Debug.LogError("GameManager: Result Panel or Result Text is not assigned in the Inspector.", this);
            return;
        }

        resultPanel.SetActive(false);
    }

    // Shows the panel with "You Won" / "You Lose" in the middle of the screen.
    private void ShowResult(string message)
    {
        if (resultPanel == null || resultText == null)
            return;

        resultText.text = message;
        resultText.gameObject.SetActive(true);
        resultPanel.SetActive(true);
    }
}
