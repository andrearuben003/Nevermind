using Nevermind.Audio;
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

            int completion = -1;
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.Completed))
                completion = PlayerPrefs.GetInt(PlayerPrefsKeys.Completed);
            completion = Mathf.Max(completion, SceneManager.GetActiveScene().buildIndex);
            
            PlayerPrefs.SetInt(PlayerPrefsKeys.Completed, completion);
            PlayerPrefs.DeleteKey(PlayerPrefsKeys.Checkpoint);
            
            AudioManager.Play(SFX.FinishLevel);
            SceneManager.LoadScene(LobbySceneIndex);
        }
    }
}