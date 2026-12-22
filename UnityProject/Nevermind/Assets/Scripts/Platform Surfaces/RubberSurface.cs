using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nevermind.PlatformSurfaces
{
    public class RubberSurface : MonoBehaviour
    {
        [SerializeField, Min(0)] 
        private float bounceSpeed = 10;
        [SerializeField, Tooltip("If true, bounces will occur only along the surfaces vertical, instead of along the contact normal.")]
        private bool verticalBouncing = true;
        
        [Header("Player Modifiers")]
        [SerializeField, Range(4, 10)]
        private float bounceGravity = 5;
        [SerializeField, Min(0)]
        private float playerMultiplier = 2;
        [SerializeField, Min(0)]
        private float holdJumpMultiplier = 4;

        private Rigidbody2D rb;
        private CharacterJump jump;
        private TagHandle playerTag;
        
        void Awake()
        {
            rb = gameObject.GetComponentInParent<Rigidbody2D>();
            playerTag = TagHandle.GetExistingTag("Player");
        }
        
        private void OnCollisionEnter2D(Collision2D other)
        {
            Collider2D col = other.collider;
            if (col.attachedRigidbody == rb || !col.attachedRigidbody)
                return;

            Vector2 bounce;
            List<ContactPoint2D> contacts = new();
            other.GetContacts(contacts);
            Vector2 normalAvg = contacts.Aggregate(Vector2.zero, (current, contact) => current + contact.normal) /
                                contacts.Count;
            if (verticalBouncing)
            {
                const float VERT_THRESHOLD = 0.1f;
                if (Vector2.Dot(transform.up, -normalAvg) <= VERT_THRESHOLD) return;

                bounce = transform.up;
            }
            else 
                bounce = -normalAvg;
            
            bounce *= bounceSpeed;

            if(rb.bodyType == RigidbodyType2D.Dynamic)
                rb.AddForce(-bounce, ForceMode2D.Impulse);
        
            if (col.gameObject.CompareTag(playerTag))
            {
                if (!jump)
                    jump = col.GetComponent<CharacterJump>();
                
                bounce *= !jump.pressingJump ? playerMultiplier : holdJumpMultiplier;
                
                jump.LockGravityUntilGrounded = true;
                col.attachedRigidbody.gravityScale = bounceGravity;
            }
            
            if(col.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
                col.attachedRigidbody.AddForce(bounce, ForceMode2D.Impulse);
        }
    }
}