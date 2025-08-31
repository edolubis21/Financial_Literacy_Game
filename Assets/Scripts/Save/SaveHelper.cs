using UnityEngine;
using System.IO;

public class SaveHelperV2 : MonoBehaviour
{
    [SerializeField] SaveDataV2 _newSaveDataToSet;

    public void SetSaveData()
    {
        SaveV2.Data = _newSaveDataToSet;
        SaveV2.SaveDataToFile();
        Debug.Log("Data value has been set to " + SaveV2.SaveFilePath);
    }

    public void ResetSaveData()
    {
        SaveV2.Data = new SaveDataV2();
        SaveV2.SaveDataToFile();
        Debug.Log("Data value has been reset to default value");
    }

    public void DeleteSaveData()
    {
        if (File.Exists(SaveV2.SaveFilePath))
        {
            File.Delete(SaveV2.SaveFilePath);
            Debug.Log("SaveData has been deleted in " + SaveV2.SaveFilePath);
        }
        else
        {
            Debug.Log("Encrypted Save Data not found");
        }

        if (File.Exists(SaveV2.UnencryptedSaveFilePath))
        {
            File.Delete(SaveV2.UnencryptedSaveFilePath);
        }
        else
        {
            Debug.Log("Unencrypted Save Data not found");
        }
    }

    public void OpenSaveDataFolder()
    {
        System.Diagnostics.Process.Start(Application.persistentDataPath);
    }
}
