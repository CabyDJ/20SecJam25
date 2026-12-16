using UnityEngine;

public class InputDeviceTracker : MonoBehaviour
{
    public static InputDeviceTracker instance;
    public bool keyboardInput { get; private set; }
    public string currentDevice;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        //DontDestroyOnLoad(transform.gameObject);
    }

    public void SetControlScheme(string controlScheme)
    {
        currentDevice = controlScheme;

        if (currentDevice.Equals("Keyboard&Mouse"))
            keyboardInput = true;
        else
            keyboardInput = false;
    }
}
