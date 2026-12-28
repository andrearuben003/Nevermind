using Nevermind.LevelSystem;
using UnityEngine;

namespace Nevermind.SaveSystem
{
    [CreateAssetMenu(fileName = "SaveSO", menuName = "Scriptable Objects/SaveSO")]
    public class SaveSO : ScriptableObject
    {
        public int CompletedLevelCount;
        public CheckpointRecording RecordedCheckpoint;
        [Space]
        [Header("SETTINGS")]
        public float MasterVolume = 50; 
        public float MusicVolume = 50;
        public float SfxVolume = 50;
        public int ControlScheme;
    }
}