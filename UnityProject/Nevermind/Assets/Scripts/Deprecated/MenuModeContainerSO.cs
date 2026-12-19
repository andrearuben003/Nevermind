using UnityEngine;

namespace Nevermind.UI
{
    [CreateAssetMenu(fileName = "MenuModeContainerSO", menuName = "UI/Menu Mode Container")]
    public class MenuModeContainerSO : ScriptableObject
    {
        public MenuMode MenuMode;
    }
}