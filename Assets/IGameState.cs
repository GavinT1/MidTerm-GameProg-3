
using UnityEngine;
public interface IGameState
{
    void Enter();
    void Tick();
    void Exit();
}

public class PlayingState : IGameState
{
    public void Enter() { Time.timeScale = 1f; }
    public void Tick() { /* gameplay logic here */ }
    public void Exit() { }
}

public class PausedState : IGameState
{
    public void Enter() { Time.timeScale = 0f; }
    public void Tick() { /* maybe show pause menu */ }
    public void Exit() { }
}

public class GameOverState : IGameState
{
    public void Enter() { Time.timeScale = 0.7f; }
    public void Tick() { /* wait for restart input */ }
    public void Exit() { }
}
