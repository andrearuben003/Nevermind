using Nevermind.LevelSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Nevermind.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField]
        private GameObject timeMemoryIcon;
        [SerializeField]
        private GameObject settingsMenu;

        private bool isPaused;
        
        public void TogglePause(InputAction.CallbackContext context)
        {
            if(!context.started) return;
            
            TogglePause();
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            
            Time.timeScale = isPaused ? 0 : 1;
            timeMemoryIcon.SetActive(!isPaused);
            gameObject.SetActive(isPaused);
            settingsMenu.SetActive(false);
        }
        
        public void ShowSettingsMenu()
        {
            settingsMenu.SetActive(true);
            gameObject.SetActive(false);
        }

        public void ResetRoom()
        {
            Time.timeScale = 1;
            RespawnManager.Instance.Reload();
        }

        public void ToTitleScreen()
        {
            Time.timeScale = 1;
            RespawnManager.Instance.DestroySelf();
            SceneManager.LoadScene("Main Menu"); 
        }
    }
}