using UnityEngine;
using UnityEngine.InputSystem;

public class GamePauseDeviceController : MonoBehaviour
{
    public GameObject keyboard;
    public GameObject Gamepad;

    [SerializeField]
    private PlayerInput playerInput;

    private bool isPaused = true;
    private bool isUsingKB;

    private void Start()
    {
        if (InputDeviceTracker.instance is not null)
            isUsingKB = InputDeviceTracker.instance.keyboardInput;

        if (!isUsingKB)
        {
            Gamepad.SetActive(true);
        }
        else
        {
            keyboard.SetActive(true);
        }
    }

    private void Update()
    {
        if (isPaused && !GameManager.instance.GetPauseStatus())
        {
            Gamepad.SetActive(false);
            keyboard.SetActive(false);
            gameObject.SetActive(false);
        }

        if (isUsingKB && !playerInput.currentControlScheme.Equals("Keyboard&Mouse"))
        {
            keyboard.SetActive(false);
            Gamepad.SetActive(true);
            isUsingKB = false;
        }
        else if(!isUsingKB && playerInput.currentControlScheme.Equals("Keyboard&Mouse"))
        {
            keyboard.SetActive(true);
            Gamepad.SetActive(false);
            isUsingKB = true;
        }
    }

}
