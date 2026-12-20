using TMPro;
using UnityEngine;

namespace Nevermind.UI
{
    public class MenuModeController : MonoBehaviour
    {
        [SerializeField]
        private MenuModeContainerSO menuModeContainer;
        [SerializeField]
        private TMP_Dropdown dropdown;

        private void Awake()
        {
            // dropdown.SetValueWithoutNotify((int)menuModeContainer.MenuMode);
        }

        public void SetMenuMode(int mode)
        {
            // menuModeContainer.MenuMode = (MenuMode)mode;
        }
    }

    public enum MenuMode
    {
        H_Overlay,
        H_Fixed,
        V_Overlay,
        V_Fixed
    }
}