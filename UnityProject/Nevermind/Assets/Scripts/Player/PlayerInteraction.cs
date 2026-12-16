using Nevermind.Interactables;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace Nevermind.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private float radius;

        [SerializeField]
        private Vector2 offset;
        
        [SerializeField, Min(0)]
        private float checkInterval;
        
        [SerializeField]
        private LayerMask interactableLayer;

        private Vector2 offsetNorm;
        private float offsetMag;
        private Interactable selectedInteractable;
        private bool lockInteraction;

        private void Start()
        {
            offsetNorm = offset.normalized;
            offsetMag = offset.magnitude;
            InvokeRepeating(nameof(checkInteractionRange), 0f, checkInterval);
        }

        private void checkInteractionRange()
        {
            if (lockInteraction) return;
            
            Vector2 turnedOffset = new(offsetNorm.x * transform.localScale.x, offsetNorm.y);
            
            RaycastHit2D hit = Physics2D.CircleCast(transform.position, radius, turnedOffset, offsetMag, interactableLayer);
            
            Interactable interactable = hit.collider ? hit.collider.GetComponent<Interactable>() : null;
            
            if (interactable != selectedInteractable)
            {
                selectedInteractable?.Deselect();
                selectedInteractable =  interactable;
                selectedInteractable?.Select();
            }
        }
        
        public void TryInteract(InputAction.CallbackContext context)
        {
            if (!selectedInteractable) return;

            switch (context.interaction)
            {
                case TapInteraction when context.performed:
                    lockInteraction = selectedInteractable.Interact();
                    break;
                case HoldInteraction when context.performed:
                    lockInteraction = selectedInteractable.InteractHoldStart();
                    break;
                case HoldInteraction when context.canceled:
                    lockInteraction = selectedInteractable.InteractHoldEnd();
                    break;
            }
        }
    }
}
