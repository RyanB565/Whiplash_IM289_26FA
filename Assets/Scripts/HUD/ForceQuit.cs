using UnityEngine;
using UnityEngine.InputSystem;

public class ForceQuit : MonoBehaviour
{
    private InputAction quit;
    void Start()
    {
        quit = InputSystem.actions.FindAction("Quit");
        quit.started += Quit_started;
    }

    private void Quit_started(InputAction.CallbackContext obj)
    {
        Application.Quit();
    }
}
