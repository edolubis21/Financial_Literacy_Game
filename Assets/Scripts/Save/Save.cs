using UnityEngine;
using System.IO;

public static class SaveV2
{
    private const string FileName = "gamev2";
    private const string FileFormat = ".dat";
    private const string JsonEncryptedKey = "#kJ83DAlowjkf39(#($%0_+[]:#dDA'a";
    private static readonly bool SaveUnencryptedDataFlag = true;

    public static SaveDataV2 Data;

#if UNITY_STANDALONE_WIN || UNITY_WEBGL || UNITY_EDITOR
    public static readonly string SaveFilePath = Path.Combine(Application.persistentDataPath, FileName + FileFormat);
    public static readonly string UnencryptedSaveFilePath = Path.Combine(Application.persistentDataPath, $"Unencrypted_{FileName}.txt");
#elif UNITY_ANDROID
    public static readonly string SaveFilePath = $"data/data/{Application.identifier}/files/{FileName}{FileFormat}";
    public static readonly string UnencryptedSaveFilePath = $"data/data/{Application.identifier}/files/Unencrypted_{FileName}.txt";
#else
    public static readonly string SaveFilePath = Path.Combine(Application.persistentDataPath, FileName + FileFormat); // fallback
    public static readonly string UnencryptedSaveFilePath = Path.Combine(Application.persistentDataPath, $"Unencrypted_{FileName}.txt");
#endif

    public static void Initialize()
    {
        Data = LoadData();
    }

    public static void SaveDataToFile()
    {
        SaveDataToFile(Data);
    }

    private static void SaveDataToFile(SaveDataV2 data)
    {
        if (data == null)
        {
            Debug.LogWarning("SaveDataToFile: Data is null. Aborting save.");
            return;
        }

        string json = JsonUtility.ToJson(data);
        var crypto = new AesEncryptionService();
        byte[] encryptedData = crypto.EncryptMessage(json, JsonEncryptedKey);

        try
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }

            File.WriteAllBytes(SaveFilePath, encryptedData);

            if (SaveUnencryptedDataFlag)
            {
                SaveUnencryptedData(data);
            }

            Debug.Log("Save completed successfully.");
        }
        catch (IOException ex)
        {
            Debug.LogError($"Failed to save data: {ex.Message}");
        }
    }

    private static SaveDataV2 LoadData()
    {
        if (!File.Exists(SaveFilePath))
        {
            Debug.Log("Save file not found. Creating new SaveDataV2.");
            return new SaveDataV2();
        }

        try
        {
            var crypto = new AesEncryptionService();
            byte[] encryptedBytes = File.ReadAllBytes(SaveFilePath);
            string decryptedJson = crypto.DecryptMessage(encryptedBytes, JsonEncryptedKey);

            SaveDataV2 loadedData = JsonUtility.FromJson<SaveDataV2>(decryptedJson);

            if (loadedData == null)
            {
                Debug.LogWarning("Loaded save data is null. Creating new SaveDataV2.");
                return new SaveDataV2();
            }

            if (loadedData.CurrentVersion != SaveDataV2.Version)
            {
                Debug.LogWarning("Save Data version mismatch. Creating new save data.");
                return new SaveDataV2();
            }

            return loadedData;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to load data: {ex.Message}. Creating new SaveDataV2.");
            return new SaveDataV2();
        }
    }

    public static void DeleteSaveData()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
                Debug.Log("Encrypted save file deleted.");
            }

            if (File.Exists(UnencryptedSaveFilePath))
            {
                File.Delete(UnencryptedSaveFilePath);
                Debug.Log("Unencrypted save file deleted.");
            }

            Data = new SaveDataV2(); // Reset in-memory data
        }
        catch (IOException ex)
        {
            Debug.LogError($"Failed to delete save data: {ex.Message}");
        }
    }


    public static void SaveUnencryptedData(SaveDataV2 data)
    {
        try
        {
            string json = JsonUtility.ToJson(data);
            if (File.Exists(UnencryptedSaveFilePath))
            {
                File.Delete(UnencryptedSaveFilePath);
            }

            File.WriteAllText(UnencryptedSaveFilePath, json);
            Debug.Log("Unencrypted save completed.");
        }
        catch (IOException ex)
        {
            Debug.LogError($"Failed to save unencrypted data: {ex.Message}");
        }
    }
}
