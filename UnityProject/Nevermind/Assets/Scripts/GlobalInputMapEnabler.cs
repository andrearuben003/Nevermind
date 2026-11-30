using Nevermind.UI;
using UnityEngine;
using UnityEngine.InputSystem;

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
    }
}
