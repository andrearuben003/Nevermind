using UnityEngine;
using UnityEngine.Events;

namespace Nevermind.LevelSystem
{
    [SelectionBase]
    public class ANDConnector : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent OnSatisfied;
        [SerializeField]
        private UnityEvent OnUnsatisfied;
        [SerializeField, Min(1)]
        private int requiredTriggers = 1;

        private int currentTriggers = 0;

        public void TriggerUp()
        {
            currentTriggers++;
            if (currentTriggers >= requiredTriggers)
                OnSatisfied?.Invoke();
        }

        public void TriggerDown()
        {
            currentTriggers--;
            if (currentTriggers < requiredTriggers)
                OnUnsatisfied?.Invoke();
        }
    }
}