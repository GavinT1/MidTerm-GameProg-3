using UnityEngine;

public class InputHandler : MonoBehaviour
{
    ICommand shoot = new ShootCommand();
    ICommand pause = new PauseCommand();
    ICommand restart = new RestartCommand();

    void Update()
    {
        if (Input.GetMouseButton(0)) shoot.Execute();
        if (Input.GetKeyDown(KeyCode.Escape)) pause.Execute();
        if (Input.GetKeyDown(KeyCode.R)) restart.Execute();
    }
}
