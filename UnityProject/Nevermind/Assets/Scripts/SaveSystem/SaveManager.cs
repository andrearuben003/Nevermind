using Nevermind.LevelSystem;
using UnityEngine;

namespace Nevermind.SaveSystem
{
    public class SaveManager : MonoBehaviour
    {
        private static SaveManager instance;
        
        [SerializeField]
        private SaveSO save;
        [SerializeField, Tooltip("If true and in the editor, will not use the PlayerPrefs")]
        private bool ignorePlayerPrefs;

        public static int CompletedLevelCount {get => instance.save.CompletedLevelCount; set => instance.save.CompletedLevelCount = value;}
        public static CheckpointRecording RecordedCheckpoint {get => instance.save.RecordedCheckpoint; set => instance.save.RecordedCheckpoint = value;}
        public static float MasterVolume {get => instance.save.MasterVolume; set => instance.save.MasterVolume = value;}
        public static float MusicVolume {get => instance.save.MusicVolume; set => instance.save.MusicVolume = value;}
        public static float SfxVolume {get => instance.save.SfxVolume; set => instance.save.SfxVolume = value;}
        public static int ControlScheme {get => instance.save.ControlScheme; set => instance.save.ControlScheme = value;}

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var prefab =  Resources.Load<SaveManager>("Save Manager");
            if (prefab != null) Instantiate(prefab).name = "Save Manager";
        }
        
        private void Awake()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
            
#if UNITY_EDITOR
            if (ignorePlayerPrefs) return;
#endif
            loadFromPP();
        }

        private void OnApplicationQuit()
        {
#if UNITY_EDITOR
            if (ignorePlayerPrefs) return;
#endif
            saveToPP();
        }

        private void saveToPP()
        {
            PlayerPrefs.SetInt(PlayerPrefsKeys.Completed, save.CompletedLevelCount);
            PlayerPrefs.SetString(PlayerPrefsKeys.Checkpoint, JsonUtility.ToJson(save.RecordedCheckpoint, true));
            PlayerPrefs.SetFloat(PlayerPrefsKeys.MasterVol, save.MasterVolume);
            PlayerPrefs.SetFloat(PlayerPrefsKeys.MusicVol, save.MusicVolume);
            PlayerPrefs.SetFloat(PlayerPrefsKeys.SfxVol, save.SfxVolume);
            PlayerPrefs.SetInt(PlayerPrefsKeys.ControlScheme, save.ControlScheme);
        }

        private void loadFromPP()
        {
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.Completed))
                save.CompletedLevelCount = PlayerPrefs.GetInt(PlayerPrefsKeys.Completed);
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.Checkpoint))
                save.RecordedCheckpoint = JsonUtility.FromJson<CheckpointRecording>(PlayerPrefs.GetString(PlayerPrefsKeys.Checkpoint));
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.MasterVol))
                save.MasterVolume = PlayerPrefs.GetFloat(PlayerPrefsKeys.MasterVol);
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.MusicVol))
                save.MusicVolume = PlayerPrefs.GetFloat(PlayerPrefsKeys.MusicVol);
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.SfxVol))
                save.SfxVolume = PlayerPrefs.GetFloat(PlayerPrefsKeys.SfxVol);
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.ControlScheme))
                save.ControlScheme = PlayerPrefs.GetInt(PlayerPrefsKeys.ControlScheme);
        }

        public static bool CheckpointExists()
        {
            return RecordedCheckpoint != null && !string.IsNullOrEmpty(RecordedCheckpoint.LevelName) && RecordedCheckpoint.CameraIndex > 0;
        }
        
        public static bool SaveNotEmpty()
        {
            return CompletedLevelCount > 0 || CheckpointExists();
        }
    }
}