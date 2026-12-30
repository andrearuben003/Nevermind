using System;
using System.Collections;
using System.Linq;
using Nevermind.MemorySystem;
using Nevermind.Player;
using Nevermind.SaveSystem;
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

        private Transform player;
        private PlayerAnimations playerAnimations;
        private Checkpoint[] checkpoints;
        
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            
            player = GameObject.FindWithTag("Player").transform;
            playerAnimations = player.GetComponentInChildren<PlayerAnimations>();

            checkpoints = FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Checkpoint checkpoint in checkpoints)
            {
                Debug.Log(checkpoint.name);
            }
        }

        private void Start()
        {
            if (!SaveManager.CheckpointExists()) return;
            
            CheckpointRecording recording = SaveManager.RecordedCheckpoint;

            if (recording.LevelName != SceneManager.GetActiveScene().name)
            {
                Debug.LogWarning("Checkpoint recording has different level name: " + recording.LevelName);
                return;
            }
            
            Checkpoint cp = checkpoints.First(cp => cp.gameObject.name == $"Checkpoint {recording.CameraIndex}");
            if (cp == null)
            {
                Debug.LogError("Couldn't find checkpoint object");
                return;
            }
            
            RoomManager.Instance.CutToRoom(recording.CameraIndex);
            player.position = cp.GetRespawnPosition();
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

            StartCoroutine(delayedReload());
        }

        private IEnumerator delayedReload()
        {
            Vector3 respawnPosition = Vector3.zero;
            if (SaveManager.CheckpointExists())
            {
                Checkpoint cp = checkpoints.First(cp => cp.gameObject.name == $"Checkpoint {SaveManager.RecordedCheckpoint.CameraIndex}");;
                if (cp == null)
                {
                    Debug.LogError("Couldn't find checkpoint object");
                    yield break;
                }
                respawnPosition = cp.GetRespawnPosition();
            }

            Vector3 offset = Vector3.up * 1.2f;
            float delay = playerAnimations.PlayDeathAnimation(respawnPosition + offset) - 0.02f;
            
            yield return new WaitForSeconds(delay);
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void RecordPlayer()
        {
            CheckpointRecording recording = new()
            {
                LevelName = SceneManager.GetActiveScene().name,
                CameraIndex = RoomManager.Instance.CurrentRoomIndex,
                Memories = MemoryManager.Instance.GetMemories()
            };
            SaveManager.RecordedCheckpoint = recording;
            
            Debug.Log($"Player recorded as: CamIndex: {recording.CameraIndex}, Memories: " +
                      $"[{recording.Memories.Select(m => m.ToString()).Aggregate("", (m1, m2) => m1 + ", " + m2)}]");
        }
    }
    
    [Serializable]
    public class CheckpointRecording
    {
        public string LevelName;
        public int CameraIndex;
        public Memory[] Memories;
    }
}