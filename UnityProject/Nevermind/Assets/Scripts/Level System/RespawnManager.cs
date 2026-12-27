using System.Linq;
using Nevermind.MemorySystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Nevermind.LevelSystem
{
    public class RespawnManager : MonoBehaviour
    {
        public static RespawnManager Instance;

        [SerializeField, Min(1)]
        private float reloadPressSeconds = 2f;
        
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKeys.Checkpoint)) return;
            
            CheckpointRecording recording = JsonUtility.FromJson<CheckpointRecording>(PlayerPrefs.GetString(PlayerPrefsKeys.Checkpoint));

            if (recording.LevelName != SceneManager.GetActiveScene().name)
            {
                Debug.LogWarning("Checkpoint recording has different level name: " + recording.LevelName);
                return;
            }
                
            RoomManager.Instance.CutToRoom(recording.CameraIndex);
            MemoryManager.Instance.transform.position = recording.Position;
            MemoryManager.Instance.SetMemories(recording.Memories);
        }

        private float holdTimer;
        public void Reload(InputAction.CallbackContext context)
        {
            if (context.started)
                holdTimer = Time.time;
            else if (context.canceled && Time.time - holdTimer > reloadPressSeconds)
                Reload();
        }
        
        public void Reload()
        {
            Debug.Log("Reloading Scene");
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void RecordPlayer(Vector3 respawnPosition)
        {
            CheckpointRecording recording = new()
            {
                LevelName = SceneManager.GetActiveScene().name,
                CameraIndex = RoomManager.Instance.CurrentRoomIndex,
                Position = respawnPosition,
                Memories = MemoryManager.Instance.GetMemories()
            };
            PlayerPrefs.SetString(PlayerPrefsKeys.Checkpoint, JsonUtility.ToJson(recording, true));
            
            Debug.Log($"Player recorded as: CamIndex: {recording.CameraIndex}, Position: {recording.Position}, Memories: " +
                      $"[{recording.Memories.Select(m => m.ToString()).Aggregate("", (m1, m2) => m1 + ", " + m2)}]");
        }
    }
    
    [System.Serializable]
    public class CheckpointRecording
    {
        public string LevelName;
        public int CameraIndex;
        public Vector3 Position;
        public Memory[] Memories;
    }
}