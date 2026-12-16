using System;
using UnityEngine;

namespace Nevermind.Interactables
{
    [SelectionBase]
    public abstract class Interactable : MonoBehaviour
    {
        public event Action Selected;
        public event Action Deselected;

        /// Interact with the object when the player taps the interact key.
        /// <returns>True if the player should stop looking for other interactables until further notice.</returns>
        public virtual bool Interact() => false;
        /// Interact with the object when the player starts holding the interact key.
        /// <remarks>By default, behaves the same as tapping the key.</remarks>
        /// <returns>True if the player should stop looking for other interactables until further notice.</returns>
        public virtual bool InteractHoldStart() => Interact();
        /// Interact with the object when the player stops holding the interact key.
        /// <returns>True if the player should stop looking for other interactables until further notice.</returns>
        public virtual bool InteractHoldEnd() => false;

        public virtual void Select() => Selected?.Invoke();
        public virtual void Deselect() => Deselected?.Invoke();
    }
}
