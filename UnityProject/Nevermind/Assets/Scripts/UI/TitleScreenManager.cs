using Nevermind.SaveSystem;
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

        private void Start()
        {
            continueButton.interactable = SaveManager.SaveNotEmpty();
        }

        public void StartNewGame()
        {
            SaveManager.CompletedLevelCount = 0;
            SaveManager.RecordedCheckpoint = null;
            
            SceneManager.LoadScene(Level0Index);
        }

        public void ContinueGame()
        {
            if (SaveManager.CheckpointExists())
                SceneManager.LoadScene(SaveManager.RecordedCheckpoint.LevelName);
            else
                SceneManager.LoadScene(LobbyIndex);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}