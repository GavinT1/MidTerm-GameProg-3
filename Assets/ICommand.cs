public interface ICommand { void Execute(); }

public class ShootCommand : ICommand
{
    public void Execute() => GameplayFactory.I.SpawnBullet(GameController.I.firePoint.position, GameController.I.firePoint.rotation);
}

public class PauseCommand : ICommand
{
    public void Execute() => GameController.I.TogglePause();
}

public class RestartCommand : ICommand
{
    public void Execute() => GameController.I.RestartGame();
}
