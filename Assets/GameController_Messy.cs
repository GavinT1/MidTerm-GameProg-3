using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController I;
    public Transform firePoint;

    IGameState currentState;

    void Awake() { I = this; SetState(new PlayingState()); }
    void Update() { currentState?.Tick(); }

    public void SetState(IGameState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void TogglePause()
    {
        if (currentState is PausedState) SetState(new PlayingState());
        else SetState(new PausedState());
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GameOver()
    {
        SetState(new GameOverState());
    }
}
