using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Nevermind.UI
{
    public class ControlSchemeToggle : MonoBehaviour
    {
        private void Start()
        {
            int itemInd = transform.GetSiblingIndex();

            Toggle toggle = GetComponent<Toggle>();

            toggle.interactable =
                (itemInd <= 2 && Keyboard.current != null) || (itemInd == 3 && Gamepad.current != null);
        }
    }
}