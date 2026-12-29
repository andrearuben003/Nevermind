using Nevermind.Audio;
using Nevermind.SaveSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nevermind.LevelSystem
{
    [SelectionBase, RequireComponent(typeof(Collider2D))]
    public class LevelGoal : MonoBehaviour
    {
        private const int LobbySceneIndex = 6;
        
        private TagHandle playerTag;

        private void Awake()
        {
            playerTag = TagHandle.GetExistingTag("Player");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag)) return;

            SaveManager.CompletedLevelCount = Mathf.Max(SaveManager.CompletedLevelCount, SceneManager.GetActiveScene().buildIndex);
            SaveManager.RecordedCheckpoint = null;
            
            AudioManager.Play(SFX.FinishLevel);
            SceneManager.LoadScene(LobbySceneIndex);
        }
    }
}