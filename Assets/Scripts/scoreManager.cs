using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class scoreManager : MonoBehaviour
{
    public GameObject ball;
    public Transform ballSpawnPoint;
    public TextMeshProUGUI Player1ScoreText;
    public TextMeshProUGUI Player2ScoreText;
    public TextMeshProUGUI WinText;
    int player1Score = 0;
    int player2Score = 0;
    int currentPlayer = 1; // 1 for player 1, 2 for player 2
    bool gameEnded = false;

    public void addScore(int input)
    {
        if (gameEnded) return; // Don't add score if game has ended

        if (input == 1)
        {
            // Brick hit - add point to current player
            if (currentPlayer == 1)
            {
                player1Score++;
                Player1ScoreText.text = "Player 1: " + player1Score.ToString();
                CheckWinCondition();
            }
            else if (currentPlayer == 2)
            {
                player2Score++;
                Player2ScoreText.text = "Player 2: " + player2Score.ToString();
                CheckWinCondition();
            }
        }
        else if (input == 0)
        {
            // Wall hit - current player scores
            if (currentPlayer == 1)
            {
                player1Score++;
                Player1ScoreText.text = "Player 1: " + player1Score.ToString();
                CheckWinCondition();
            }
            else if (currentPlayer == 2)
            {
                player2Score++;
                Player2ScoreText.text = "Player 2: " + player2Score.ToString();
                CheckWinCondition();
            }

            // Reset ball if game hasn't ended
            if (!gameEnded)
            {
                ResetBall();
            }
        }
    }

    void CheckWinCondition() // Checks if either player has reached the win condition (5 points)
    {
        if (player1Score >= 5)
        {
            gameEnded = true;
            WinText.text = "Player 1 Wins!";
            if (ball != null)
            {
                ball.SetActive(false);
            }

            // If we're already on Level 2, end the game here. Otherwise advance to Level 2.
            var activeSceneName = SceneManager.GetActiveScene().name;
            if (activeSceneName != "Level 2")
            {
                SceneManager.LoadScene("Level 2");
            }
        }
        else if (player2Score >= 5)
        {
            gameEnded = true;
            WinText.text = "Player 2 Wins!";
            if (ball != null)
            {
                ball.SetActive(false);
            }

            // If we're already on Level 2, end the game here. Otherwise advance to Level 2.
            var activeSceneName = SceneManager.GetActiveScene().name;
            if (activeSceneName != "Level 2")
            {
                SceneManager.LoadScene("Level 2");
            }
        }
    }

    public void SwitchPlayer() // Switches the current player
    {
        currentPlayer = (currentPlayer == 1) ? 2 : 1;
    }

    public void SetCurrentPlayer(int player) 
    {
        currentPlayer = player;
    }

    void ResetBall() // Resets the ball to spawn point with random direction
    {
        if (ball != null && ballSpawnPoint != null)
        {
            ball.SetActive(true);
            ball.transform.position = ballSpawnPoint.position;
            // Give ball a more horizontal direction for faster gameplay
            float randomX = Random.Range(-1f, 1f);
            float randomY = Random.Range(-0.2f, 0.2f);
            ball.GetComponent<ball>().direction = new Vector2(randomX, randomY).normalized;
        }
    }

    public void ResetScores() // Resets all scores and game state for a new game
    {
        player1Score = 0;
        player2Score = 0;
        currentPlayer = 1;
        gameEnded = false;
        Player1ScoreText.text = "Player 1: 0";
        Player2ScoreText.text = "Player 2: 0";
        WinText.text = "";
        ball.SetActive(true);
    }
}