using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Nevermind.LevelSystem
{
    [SelectionBase]
    public class ORConnector : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent OnSatisfied;
        [SerializeField]
        private UnityEvent OnUnsatisfied;
        [SerializeField, Min(1)]

        private int count = 0;

        public void TriggerUp() => Toggle(true);

        public void TriggerDown() => Toggle(false);

        private void Toggle(bool inc)
        {
            count = Math.Clamp(count + (inc ? 1 : -1), 0, 9999);
            if (count > 0)
                OnSatisfied?.Invoke();
            else
                OnUnsatisfied?.Invoke();
        }
    }
}