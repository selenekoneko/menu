using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ResolutionManager : MonoBehaviour
{
    #region Variables
    [SerializeField] TMP_Dropdown _resolutionDropDown;
    List<Resolution> _avalaibleResolutions = new List<Resolution>();
    int _currentResolutionIndex = -1;
    #endregion
    #region Properties
    public int CurrentResolution
    {
        get { return _currentResolutionIndex; }
        set { _currentResolutionIndex = value; }
    }
    #endregion
    #region Unity Functions
    private void Start()
    {
        BuildUniqueResolutions();
        _resolutionDropDown.ClearOptions();
        List<string> resolutionOptions = new List<string>();
        for (int i = 0; i < _avalaibleResolutions.Count; i++)
        {
            string formattedOption = $"{_avalaibleResolutions[i].width} x {_avalaibleResolutions[i].height}";
            resolutionOptions.Add(formattedOption);
            if (CurrentResolution == -1)
            {
                if (_avalaibleResolutions[i].width == Screen.width && _avalaibleResolutions[i].height == Screen.height)
                {
                    CurrentResolution = i;
                }
            }
        }
        if (CurrentResolution == -1)
        {
            CurrentResolution = _avalaibleResolutions.Count - 1;
        }
        _resolutionDropDown.AddOptions(resolutionOptions);
        _resolutionDropDown.SetValueWithoutNotify(CurrentResolution);
        _resolutionDropDown.RefreshShownValue();
    }
    #endregion
    #region Private Functions
    private void BuildUniqueResolutions()
    {
        _avalaibleResolutions.Clear();
        Resolution[] allResolutions = Screen.resolutions;
     //   Debug.Log(allResolutions.Length);

        for (int currentAvailableResolution = 0; currentAvailableResolution < allResolutions.Length; currentAvailableResolution++)
        {
            int existingIndex = -1;
            Resolution candidate = allResolutions[currentAvailableResolution];
            for (int checkMatching = 0; checkMatching < _avalaibleResolutions.Count; checkMatching++)
            {
                if (_avalaibleResolutions[checkMatching].width == candidate.width && _avalaibleResolutions[checkMatching].height == candidate.height)
                {
                    existingIndex = checkMatching;
                    break;
                }

            }
            if (existingIndex == -1)
            {
                _avalaibleResolutions.Add(candidate);
            }
            else
            {
                if (GetRefreshRate(candidate) > GetRefreshRate(_avalaibleResolutions[existingIndex]))
                {
                    _avalaibleResolutions[existingIndex] = candidate;
                }
            }
        }
     //   Debug.Log(_avalaibleResolutions.Count);
    }
    private double GetRefreshRate(Resolution resolution)
    {
        return resolution.refreshRateRatio.value;
    }
    #endregion
    #region Public Functions
    public void SetResolution(int selectedIndex)
    {
        if (selectedIndex < 0 || selectedIndex >= _avalaibleResolutions.Count)
        {
            return;
        }
        CurrentResolution = selectedIndex;
        Resolution resolution = _avalaibleResolutions[CurrentResolution];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode, resolution.refreshRateRatio);
    }
    #endregion
}

