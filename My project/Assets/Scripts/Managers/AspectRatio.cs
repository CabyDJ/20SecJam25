using UnityEngine;

public class AspectRatio : MonoBehaviour
{
    [SerializeField]
    Camera cam;


    private bool _isFullscreen;
    public bool IsFullscreen
    {
        get { return _isFullscreen; }
        set
        {
            if (_isFullscreen == value) return;
            _isFullscreen = value;
            if (OnVariableChange != null)
                OnVariableChange(_isFullscreen);
        }
    }
    public delegate void OnVariableChangeDelegate(bool newVal);
    public event OnVariableChangeDelegate OnVariableChange;

    private void Awake()
    {

    }

    void Start()
    {
        OnVariableChange += VariableChangeHandler;

        IsFullscreen = Screen.fullScreen;
        Adjust();
    }
    private void VariableChangeHandler(bool newVal)
    {
        //Debug.Log("change");
        Adjust();
    }

    public void Adjust()
    {
        float targetaspect = 16.0f / 9.0f;

        float windowaspect = (float)Screen.width / (float)Screen.height;

        float scaleheight = windowaspect / targetaspect;

        //cam = GetComponent<Camera>();

        if (scaleheight < 1.0f)
        {
            Rect rect = cam.rect;

            rect.width = 1.0f;
            rect.height = scaleheight;
            rect.x = 0;
            rect.y = (1.0f - scaleheight) / 2.0f;

            cam.rect = rect;
        }
        else
        {
            float scalewidth = 1.0f / scaleheight;

            Rect rect = cam.rect;

            rect.width = scalewidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scalewidth) / 2.0f;
            rect.y = 0;

            cam.rect = rect;
        }
    }

    private void Update()
    {
        IsFullscreen = Screen.fullScreen;
        //Debug.Log("FS " + IsFullscreen);

        //if (Screen.fullScreen)
        //{
        //    Adjust();
        //}
    }
}
