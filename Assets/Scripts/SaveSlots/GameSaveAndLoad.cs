using UnityEngine;
using System.IO;
using System;
public class GameSaveAndLoad : MonoBehaviour
{
    #region Variables
#if UNITY_EDITOR
    string _selectedFilePath = $"{Application.dataPath}/SelectedSlot.json";
#else
    string _selectedFilePath = $"{Application.persistentDataPath}/SelectedSlot.json";
#endif
    string _filePath;

    public GameSaveData gameData = new GameSaveData();

    public GameObject playerReference;
    #endregion

    #region Select Save Slot
    public void GetSelectedFilePath()
    {
        _filePath = $"{Application.dataPath}/{File.ReadAllText(_selectedFilePath)}.json";
    }
    #endregion

    #region Save 
        void GetDataToSave()
    {
        if (playerReference == null)
        {
            return;
        }
        gameData.characterName = playerReference.name;
        gameData.playerPosition = playerReference.transform.position;
        gameData.playerRotation = playerReference.transform.rotation.eulerAngles;
        DateTime currentDateTime = DateTime.Now;
        gameData.systemTimeDate = $"{currentDateTime}";

    }
        void SaveGameDataToJson(GameSaveData data, string path)
    {
        string lineToFormatIntoJson = JsonUtility.ToJson(data);
        File.WriteAllText(path, lineToFormatIntoJson);
    }
        public void SaveGame()
    {
        GetSelectedFilePath();
        GetDataToSave();
        SaveGameDataToJson(gameData, _filePath);
    }
    #endregion

    #region Load
    GameSaveData LoadDataFromJson()
    {
        string loadedDataFromFile = File.ReadAllText(_filePath);
        return JsonUtility.FromJson<GameSaveData>(loadedDataFromFile);
    }
    void SendDataToGame()
    {
        if (!playerReference)
        {
            return;
        }
        playerReference.transform.position = gameData.playerPosition;
        playerReference.transform.rotation = Quaternion.Euler(gameData.playerRotation);
    }

    public void LoadGame()
    {
        GetSelectedFilePath();
        gameData = LoadDataFromJson();
        SendDataToGame();
    }
    #endregion

}
