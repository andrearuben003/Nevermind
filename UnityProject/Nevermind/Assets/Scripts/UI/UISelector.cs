using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Nevermind.UI
{
    public class UISelector : MonoBehaviour
    {
        [SerializeField]
        private Selectable elementToSelect;
        
        private EventSystem eventSystem;

        private void Awake()
        {
            eventSystem = FindFirstObjectByType<EventSystem>();
        }

        public void JumpToElement()
        {
            eventSystem.SetSelectedGameObject(elementToSelect.gameObject);
        }
    }
}