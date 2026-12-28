using Nevermind.LevelSystem;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Nevermind.UI
{
    public class TitleScreenManager : MonoBehaviour
    {
        private const int Level0Index = 1;
        private const int LobbyIndex = 6;
        
        [SerializeField]
        private Button continueButton;

        private CheckpointRecording checkpoint;
        private int completedLevels;

        private void Start()
        {
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.Completed))
                completedLevels = PlayerPrefs.GetInt(PlayerPrefsKeys.Completed);
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.Checkpoint))
                checkpoint = JsonUtility.FromJson<CheckpointRecording>(PlayerPrefs.GetString(PlayerPrefsKeys.Checkpoint));
            
            if (completedLevels == 0 && checkpoint == null)
                continueButton.interactable = false;
        }

        public void StartNewGame()
        {
            PlayerPrefs.SetInt(PlayerPrefsKeys.Completed, 0);
            PlayerPrefs.DeleteKey(PlayerPrefsKeys.Checkpoint);
            
            SceneManager.LoadScene(Level0Index);
        }

        public void ContinueGame()
        {
            if (checkpoint != null)
                SceneManager.LoadScene(checkpoint.LevelName);
            else
                SceneManager.LoadScene(LobbyIndex);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}