using Nevermind.LevelSystem;
using UnityEngine;
using UnityEngine.EventSystems;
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

        [SerializeField]
        private GameObject resumeButton;

        private EventSystem eventSystem;
        private bool isPaused;

        private void Start()
        {
            eventSystem = FindFirstObjectByType<EventSystem>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void TogglePause(InputAction.CallbackContext context)
        {
            if(!context.started) return;
            
            TogglePause();
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            
            Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Time.timeScale = isPaused ? 0 : 1;
            timeMemoryIcon.SetActive(!isPaused);
            gameObject.SetActive(isPaused);
            settingsMenu.SetActive(false);
            
            if (!eventSystem)
                eventSystem = FindFirstObjectByType<EventSystem>();
            
            if (isPaused)
                eventSystem.SetSelectedGameObject(resumeButton);
        }
        
        public void ShowSettingsMenu()
        {
            settingsMenu.SetActive(true);
            gameObject.SetActive(false);
        }

        public void ResetRoom()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            RespawnManager.Instance.Reload();
        }

        public void ToTitleScreen()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            RespawnManager.Instance.DestroySelf();
            SceneManager.LoadScene("Main Menu"); 
        }
    }
}