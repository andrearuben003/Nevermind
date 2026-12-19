using UnityEngine;
using UnityEngine.EventSystems;

namespace Nevermind.UI
{
    public class UISelectionMaintainer : MonoBehaviour
    {
        private EventSystem eventSystem;
        private GameObject lastSelected;
        
        private void Awake()
        {
            eventSystem = FindFirstObjectByType<EventSystem>();
        }

        private void Update()
        {
            if (eventSystem.currentSelectedGameObject && eventSystem.currentSelectedGameObject != lastSelected)
                lastSelected = eventSystem.currentSelectedGameObject;
            
            if (!eventSystem.currentSelectedGameObject && lastSelected)
                eventSystem.SetSelectedGameObject(lastSelected);
        }
    }
}