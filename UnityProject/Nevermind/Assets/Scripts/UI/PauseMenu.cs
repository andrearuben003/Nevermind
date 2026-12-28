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
        private GameObject menuPanel;
        [SerializeField]
        private GameObject settingsMenuPanel;
        [SerializeField]
        private GameObject resumeButton;

        private bool gameIsPaused;
        private EventSystem eventSystem;
        private PlayerInput playerInput;
        private string actionMap;

        private void Awake()
        {
            eventSystem = FindFirstObjectByType<EventSystem>();
            playerInput = FindFirstObjectByType<PlayerInput>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void TogglePause(InputAction.CallbackContext context)
        {
            if(!context.started) return;
            
            TogglePause();
        }

        public void TogglePause()
        {
            gameIsPaused = !gameIsPaused;
            
            Cursor.lockState = gameIsPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Time.timeScale = gameIsPaused ? 0 : 1;
            timeMemoryIcon.SetActive(!gameIsPaused);
            menuPanel.SetActive(gameIsPaused);
            settingsMenuPanel.SetActive(false);
            
            if (!eventSystem)
                eventSystem = FindFirstObjectByType<EventSystem>();
            if (gameIsPaused)
                eventSystem.SetSelectedGameObject(resumeButton);
            
            if (!playerInput)
                playerInput = FindFirstObjectByType<PlayerInput>();

            if (gameIsPaused)
            {
                actionMap = playerInput.currentActionMap.name;
                playerInput.currentActionMap.Disable();
                playerInput.actions.FindActionMap("Global").Disable();
            }
            else
            {
                playerInput.actions.FindActionMap("Global").Enable();
                playerInput.actions.FindActionMap(actionMap).Enable();
            }
        }
        
        public void ShowSettingsMenu()
        {
            settingsMenuPanel.SetActive(true);
            menuPanel.SetActive(false);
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
            SceneManager.LoadScene("Main Menu"); 
        }
    }
}