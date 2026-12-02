using System.Collections.Generic;
using UnityEngine;

namespace Nevermind.Gravity
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class GravityReceiver : MonoBehaviour
    {
        [Header("Inertia")]
        [SerializeField, Min(0f), Tooltip("Velocity decay when entering a field by force (mostly in horizontal fields)")]
        private float inertiaDecayTime = 0.25f;

        [Header("Limits")]
        [SerializeField, Min(0f), Tooltip("Max velocity for gravity fields, to avoid infinite acceleration")]
        private float terminalSpeed = 20f;

        private readonly Dictionary<GravityField, int> contacts = new();

        private Rigidbody2D rb;
        private CharacterJump jump;
        private CharacterMovement movement;
        private IGravityAffected affected;

        private bool refsResolved;
        private bool active;
        private float savedGravityScale;
        private float inertiaTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }
        
        private void CheckComponents()
        {
            if (refsResolved) return;
            refsResolved = true;
            jump = GetComponent<CharacterJump>();
            movement = GetComponent<CharacterMovement>();
            affected = GetComponent<IGravityAffected>();
        }

        public void Enter(GravityField field)
        {
            CheckComponents();
            contacts.TryGetValue(field, out int n);
            contacts[field] = n + 1;
            if (!active) Activate();
        }

        public void Exit(GravityField field)
        {
            if (!contacts.TryGetValue(field, out int n)) return;

            if (n > 1) { contacts[field] = n - 1; return; }

            contacts.Remove(field);
            if (contacts.Count == 0) Deactivate();
        }

        private void Activate()
        {
            active = true;
            savedGravityScale = rb.gravityScale;
            rb.gravityScale = 0f;

            if (inertiaDecayTime <= 0f)
            {
                //Object gets captured immediately if inertia decay time is 0
                Vector2 unityDown = Physics2D.gravity.normalized;
                rb.linearVelocity -= unityDown * Vector2.Dot(rb.linearVelocity, unityDown);
            }
            inertiaTimer = inertiaDecayTime;

            if (jump) jump.LockGravity = true;
            if (affected != null) affected.IsAffectedByGravity = true;
        }

        private void Deactivate()
        {
            active = false;
            inertiaTimer = 0f;
            if (movement) movement.HorizontalGravitySign = 0f;

            if (jump) jump.LockGravity = false;
            else rb.gravityScale = savedGravityScale;
            if (affected != null) affected.IsAffectedByGravity = false;
        }

        private void FixedUpdate()
        {
            if (!active) return;
            rb.gravityScale = 0f;

            // Sum of all fields
            Vector2 g = Vector2.zero;
            foreach (var kv in contacts)
                if (kv.Key) g += kv.Key.GetGravityForce(rb.position);

            bool horizontal = Mathf.Abs(g.x) > Mathf.Abs(g.y);
            bool isCharacter = movement != null;

            // Gravity affects only its own axis, while leaving other axes free
            Vector2 force = g;
            if (isCharacter)
            {
                force = horizontal ? new Vector2(g.x, 0f) : new Vector2(0f, g.y);
                movement.HorizontalGravitySign = horizontal ? Mathf.Sign(g.x) : 0f;
            }

            bool playerOwnsFreeAxis = isCharacter && horizontal;

            Vector2 v = rb.linearVelocity;

            // Inertia when entering a field with a movement, it decays over time
            if (inertiaTimer > 0f)
            {
                inertiaTimer -= Time.fixedDeltaTime;
                if (!playerOwnsFreeAxis)
                {
                    Vector2 unityDown = Physics2D.gravity.normalized;
                    float along = Vector2.Dot(v, unityDown);
                    float decayed = along * Mathf.Exp(-5f * Time.fixedDeltaTime / inertiaDecayTime);
                    v += unityDown * (decayed - along);
                }
            }
            
            if (terminalSpeed > 0f && force.sqrMagnitude > 0f)
            {
                Vector2 dir = force.normalized;
                float along = Vector2.Dot(v, dir);
                if (along > terminalSpeed) v -= dir * (along - terminalSpeed);
            }

            rb.linearVelocity = v;
            rb.AddForce(force * rb.mass, ForceMode2D.Force);
        }

        private void OnDisable()
        {
            if (active) Deactivate();
            contacts.Clear();
        }
    }
}