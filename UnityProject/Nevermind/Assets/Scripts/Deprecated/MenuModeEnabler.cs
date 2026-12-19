using UnityEngine;

namespace Nevermind.UI
{
    public class MenuModeEnabler : MonoBehaviour
    {
        [SerializeField]
        private MenuModeContainerSO modeContainer;
        [Space]
        [SerializeField]
        private GameObject mainCamera;
        [SerializeField]
        private GameObject topMenuCam;
        [SerializeField]
        private GameObject sideMenuCam;
        [SerializeField]
        private GameObject topMenu;
        [SerializeField]
        private GameObject sideMenu;
        [SerializeField]
        private GameObject sideMenuBG;
        [SerializeField]
        private GameObject sideMenuGameView;

        private void Awake()
        {
            switch (modeContainer.MenuMode)
            {
                case MenuMode.H_Overlay:
                    mainCamera.SetActive(true);
                    topMenuCam.SetActive(false);
                    sideMenuCam.SetActive(false);
                    topMenu.SetActive(true);
                    sideMenu.SetActive(false);
                    sideMenuBG.SetActive(false);
                    sideMenuGameView.SetActive(false);
                    break;
                case MenuMode.H_Fixed:
                    mainCamera.SetActive(false);
                    topMenuCam.SetActive(true);
                    sideMenuCam.SetActive(false);
                    topMenu.SetActive(true);
                    sideMenu.SetActive(false);
                    sideMenuBG.SetActive(false);
                    sideMenuGameView.SetActive(false);
                    break;
                case MenuMode.V_Overlay:
                    mainCamera.SetActive(true);
                    topMenuCam.SetActive(false);
                    sideMenuCam.SetActive(false);
                    topMenu.SetActive(false);
                    sideMenu.SetActive(true);
                    sideMenuBG.SetActive(false);
                    sideMenuGameView.SetActive(false);
                    break;
                case MenuMode.V_Fixed:
                    mainCamera.SetActive(false);
                    topMenuCam.SetActive(false);
                    sideMenuCam.SetActive(true);
                    topMenu.SetActive(false);
                    sideMenu.SetActive(true);
                    sideMenuBG.SetActive(true);
                    sideMenuGameView.SetActive(true);
                    break;
            }
        }
    }
}