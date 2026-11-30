using System.IO;
using UnityEngine;
using UnityEngine.UI;


public class CheckContinue : MonoBehaviour
{
    public Button toggleButton;
    public string fileName;

    private void OnEnable()
    {
#if UNITY_EDITOR
        string _selectedFilePath = $"{Application.dataPath}/{fileName}.json";
#else
    string _selectedFilePath = $"{Application.persistentDataPath}/{fileName}.json";
#endif
        if (File.Exists(_selectedFilePath))
        {
            toggleButton.interactable = true;
        }
        else
        {
            toggleButton.interactable = false;
        }
    }
}
