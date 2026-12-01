using System.Collections.Generic;
using UnityEngine;

namespace Nevermind.Gravity
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class GravityReceiver : MonoBehaviour
    {
        private readonly Dictionary<GravityField, int> contacts = new();

        private Rigidbody2D rb;
        private CharacterJump jump;
        private CharacterMovement movement;
        private IGravityAffected affected;
        private float savedGravityScale;
        private bool active;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            jump = GetComponent<CharacterJump>();
            movement = GetComponent<CharacterMovement>();
            affected = GetComponent<IGravityAffected>();
        }

        public void Enter(GravityField field)
        {
            contacts.TryGetValue(field, out int n);
            contacts[field] = n + 1;
            if (!active) Activate();
        }

        public void Exit(GravityField field)
        {
            if (!contacts.TryGetValue(field, out int n)) return;

            if (n > 1) { contacts[field] = n - 1; return; }

            contacts.Remove(field);
            if (movement) movement.ExternalInfluences.Remove(field.GetInstanceID());
            if (contacts.Count == 0) Deactivate();
        }

        private void Activate()
        {
            active = true;
            savedGravityScale = rb.gravityScale;
            rb.gravityScale = 0f;
            
            Vector2 unityDown = Physics2D.gravity.normalized;
            rb.linearVelocity -= unityDown * Vector2.Dot(rb.linearVelocity, unityDown);
            
            if (jump) jump.LockGravity = true;
            if (affected != null) affected.IsAffectedByGravity = true;
        }

        private void Deactivate()
        {
            active = false;
            if (jump) jump.LockGravity = false;      
            else rb.gravityScale = savedGravityScale; 
            if (affected != null) affected.IsAffectedByGravity = false;
        }

        private void FixedUpdate()
        {
            if (active) rb.gravityScale = 0f;
            foreach (var kv in contacts)
            {
                Vector2 g = kv.Key.GetGravityForce(rb.position); 

                if (movement)
                {
                    movement.ExternalInfluences[kv.Key.GetInstanceID()] = g.x;
                    rb.AddForce(new Vector2(0f, g.y) * rb.mass, ForceMode2D.Force);
                }
                else
                {
                    rb.AddForce(g * rb.mass, ForceMode2D.Force);
                }
            }
        }

        private void OnDisable()
        {
            if (active) Deactivate();
            contacts.Clear();
        }
    }
}