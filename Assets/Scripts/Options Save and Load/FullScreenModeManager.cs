using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FullScreenModeManager : MonoBehaviour
{
    [SerializeField] Toggle _fullScreen, _borderless, _windowed;

   public void SetFullscreen(bool isOn)
    {
        if (isOn)
        {
            Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
        }
    }
   public void SetWindowed(bool isOn)
    {
        if (isOn)
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
    }
   public void SetBorderlessWindow(bool isOn)
    {
        if (isOn)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
    }

    private void Start()
    {
        if (Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen)
        {
            _fullScreen.SetIsOnWithoutNotify(true);
        }
        else if (Screen.fullScreenMode == FullScreenMode.Windowed)
        {
            _windowed.SetIsOnWithoutNotify(true);
        }
        else if (Screen.fullScreenMode == FullScreenMode.FullScreenWindow)
        {
            _borderless.SetIsOnWithoutNotify(true);
        }
    }
}
