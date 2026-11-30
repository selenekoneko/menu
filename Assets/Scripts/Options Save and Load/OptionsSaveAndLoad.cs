using UnityEngine;
using System.IO;

public class OptionsSaveAndLoad : MonoBehaviour
{
    #region Variables
#if UNITY_EDITOR    
    string filePath = $"{Application.dataPath}/OptionsData.json";
#else
    string filePath = $"{Application.persistentDataPath}/OptionsData.json";
#endif

    OptionsData data = new OptionsData();

    [SerializeField] AudioAsset audioData;
#endregion
    #region Save
    void GetDataToSaveFromGame()
    {
        data.audioVolume = new float[audioData.audioSliderOptions.Length];
        for (int currentAudioIndex = 0; currentAudioIndex < data.audioVolume.Length; currentAudioIndex++)
        {
            data.audioVolume[currentAudioIndex] = audioData.audioSliderOptions[currentAudioIndex].volume;
        }
    }

    void SaveOptionsDataToJson(OptionsData dataToSave, string path)
    {
        string dataFormattedForJsonSave = JsonUtility.ToJson(data);
        File.WriteAllText(path, dataFormattedForJsonSave);
    }
    public void SaveOptions()
    {
        GetDataToSaveFromGame();
        SaveOptionsDataToJson(data, filePath);
    }


    #endregion
    #region Load
    OptionsData LoadOptionsDataFromJson()
    {
        string dataFormattedFromJsonLoad = File.ReadAllText(filePath);
        return JsonUtility.FromJson<OptionsData>(dataFormattedFromJsonLoad);
    }

    void SendDataToGameFromLoad()
    {
        for (int currentAudioIndex = 0; currentAudioIndex < data.audioVolume.Length; currentAudioIndex++)
        {
            audioData.audioSliderOptions[currentAudioIndex].volume = data.audioVolume[currentAudioIndex];
        }
    }
    public void LoadOptionsData()
    {
        data = LoadOptionsDataFromJson();
        SendDataToGameFromLoad();
    }
    #endregion

    private void Awake()
    {
        if (File.Exists(filePath))
        {
            LoadOptionsData();
        }
    }
}

