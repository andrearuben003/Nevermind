using System.Linq;
using Nevermind.Audio;
using UnityEngine;

namespace Nevermind.Interactables
{
    [SelectionBase, RequireComponent(typeof(TargetJoint2D))]
    public class Grabbable : Interactable
    {
        private static Transform playerTransform;

        [SerializeField]
        private Vector2 carryOffset;
        [SerializeField, Min(0)]
        private float throwForce = 2f;
        [SerializeField]
        private Vector2 throwDirection = new Vector2(0.25f, 5f);
        
        private Rigidbody2D rb;
        private TargetJoint2D joint;
        private Collider2D coll;
        private bool isGrabbed;
        public bool IsGrabbed
        {
            get => isGrabbed;
            private set  
            {
                isGrabbed = value;
                
                transform.position = playerTransform.TransformPoint(carryOffset);
            
                joint.enabled = isGrabbed;
            
                coll.isTrigger = isGrabbed;
            }
        }
        
        [HideInInspector]
        public bool IsOverlapping;

        private void Awake()
        {
            if (!playerTransform)
                playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

            rb = GetComponent<Rigidbody2D>();
            joint = GetComponent<TargetJoint2D>();
            coll =  GetComponent<Collider2D>();
        }

        private void FixedUpdate()
        {
            if (!IsGrabbed) return;

            Vector2 targ = playerTransform.TransformPoint(carryOffset);
            joint.target = targ;
        }
        
        public override bool Interact()
        {
            if (IsOverlapping) return true;

            // Block the interaction if there is an object between grabbable and player (e.g. a gate)
            if (lineToPlayerIsBlocked()) return IsGrabbed;
            
            IsGrabbed = !IsGrabbed;
            
            AudioManager.Play(SFX.BoxGrab);
            
            if (IsGrabbed)
                rb.linearVelocity = Vector2.zero;
            
            return IsGrabbed;
        }

        public override bool InteractHoldStart()
        {
            // Block the interaction if there is an object between grabbable and player (e.g. a gate)
            if (lineToPlayerIsBlocked()) return IsGrabbed;
            
            if (!isGrabbed)
            {
                IsGrabbed = true;
                return true;
            }
            
            if (IsOverlapping) return true;
            
            IsGrabbed = false;
            AudioManager.Play(SFX.BoxThrow);
            rb.linearVelocity = new Vector2(throwDirection.x * playerTransform.localScale.x, throwDirection.y).normalized * throwForce;
            return false;
        }

        public override bool InteractHoldEnd() => false;

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.isTrigger) return;
            IsOverlapping = false;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.isTrigger) return;
            IsOverlapping = true;
        }

        private bool lineToPlayerIsBlocked()
        {
            Vector2 toPlayer = playerTransform.position - transform.position;
            return Physics2D.RaycastAll(transform.position, toPlayer.normalized, toPlayer.magnitude)
                .Any(hit => hit.transform != playerTransform && hit.transform != transform && !hit.collider.isTrigger);
        }
    }
}