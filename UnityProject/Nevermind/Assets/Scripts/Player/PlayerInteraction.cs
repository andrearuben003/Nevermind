using System;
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
        
        [SerializeField, Range(0, 1)]
        private float checkInterval = 0.07f;
        [SerializeField, Range(0, 1)]
        private float bufferLength = 0.1f;
        
        [SerializeField]
        private LayerMask interactableLayer;

        private Vector2 offsetNorm;
        private float offsetMag;
        private Interactable selectedInteractable;
        private bool lockInteraction;
        private bool bufferedInteraction;
        private float bufferTimer;
        
        private void Start()
        {
            offsetNorm = offset.normalized;
            offsetMag = offset.magnitude;
            InvokeRepeating(nameof(checkInteractionRange), 0f, checkInterval);
        }

        private void Update()
        {
            bufferTimer += Time.deltaTime;
            if (bufferTimer >= bufferLength)
                bufferedInteraction = false;
        }

        private void checkInteractionRange()
        {
            if (lockInteraction) return;
            
            Vector2 turnedOffset = new(offsetNorm.x * transform.localScale.x, offsetNorm.y);
            
            RaycastHit2D hit = Physics2D.CircleCast((Vector2)transform.position + Vector2.up * offset.y, radius, turnedOffset, offsetMag, interactableLayer);
            
            Interactable interactable = hit.collider ? hit.collider.GetComponent<Interactable>() : null;
            
            if (interactable != selectedInteractable)
            {
                selectedInteractable?.Deselect();
                selectedInteractable = interactable;
                selectedInteractable?.Select();

                if (bufferedInteraction && selectedInteractable)
                {
                    bufferedInteraction = false;
                    lockInteraction = selectedInteractable.Interact();
                }
            }
        }
        
        public void TryInteract(InputAction.CallbackContext context)
        {
            if (!selectedInteractable)
            {
                if (context is { interaction: TapInteraction, performed: true })
                {
                    bufferedInteraction = true;
                    bufferTimer = 0;
                }
                return;
            }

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
