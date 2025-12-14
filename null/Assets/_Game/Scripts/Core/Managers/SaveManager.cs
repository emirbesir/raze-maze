// using System;
// using System.IO;
// using UnityEngine;

// [Serializable]
// public class SaveData
// {
//     public int levelIndex = 0;

//     // Audio Settings
//     public float musicVolume = 1f;
//     public float sfxVolume = 1f;

//     // Upgrade Levels
//     public int visionLevel = 0;
//     public int sniffLevel = 0;
//     public int hearLevel = 0;
// }

// public class SaveManager : SingletonMonoBehaviour<SaveManager>
// {
//     private const string SaveFileName = "save.teamnull";

//     private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

//     protected override void Awake()
//     {
//         base.Awake();
//     }

//     public void Save(SaveData data)
//     {
//         try
//         {
//             string json = JsonUtility.ToJson(data, true);
//             File.WriteAllText(SavePath, json);
//         }
//         catch (Exception e)
//         {
//             Debug.LogError($"Failed to save: {e.Message}\n{e.StackTrace}");
//         }
//     }

//     public SaveData Load()
//     {
//         try
//         {
//             if (!File.Exists(SavePath))
//             {
//                 return new SaveData();
//             }

//             string json = File.ReadAllText(SavePath);
//             var data = JsonUtility.FromJson<SaveData>(json);
//             return data ?? new SaveData();
//         }
//         catch (Exception e)
//         {
//             Debug.LogError($"Failed to load: {e.Message}\n{e.StackTrace}");
//             return new SaveData();
//         }
//     }

//     public void DeleteSave()
//     {
//         try
//         {
//             if (File.Exists(SavePath))
//             {
//                 File.Delete(SavePath);
//             }
//         }
//         catch (Exception e)
//         {
//             Debug.LogError($"Failed to delete save: {e.Message}\n{e.StackTrace}");
//         }
//     }
// }
