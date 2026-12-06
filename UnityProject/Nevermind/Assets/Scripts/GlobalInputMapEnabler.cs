using Nevermind.LevelSystem;
using Nevermind.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Nevermind
{
    [RequireComponent(typeof(PlayerInput))]
    public class GlobalInputMapEnabler : MonoBehaviour
    {
        private PlayerInput playerInput;

        [SerializeField]
        private MenuModeContainerSO menuModeContainer;
        
        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            playerInput.actions.FindActionMap("Global").Enable();
            
            if (menuModeContainer.MenuMode is MenuMode.H_Fixed or MenuMode.V_Fixed)
            {
                playerInput.actions.FindActionMap("Global").FindAction("Open Menu").Disable();
            }
        }

        ///TEMP: this code is for the prototype
        public void OnOpenMainMenu(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                RespawnManager.Instance.DestroySelf();
                SceneManager.LoadScene("Main Menu"); 
            }
        }
    }
}
