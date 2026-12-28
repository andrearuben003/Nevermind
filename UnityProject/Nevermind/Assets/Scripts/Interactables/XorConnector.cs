using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Nevermind.LevelSystem
{
    [SelectionBase]
    public class XORConnector : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent OnSatisfied;
        [SerializeField]
        private UnityEvent OnUnsatisfied;
        [SerializeField, Min(1)]

        private bool enabled = false;

        public void TriggerUp() => Toggle();

        public void TriggerDown() => Toggle();

        private void Toggle()
        {
            enabled = !enabled;
            if (enabled)
                OnSatisfied?.Invoke();
            else
                OnUnsatisfied?.Invoke();
        }
    }
}