using UnityEngine;

namespace Nevermind.Audio
{
    public class PlayerStepSFX : MonoBehaviour
    {
        [SerializeField] private float minSpeed = 0.5f;
        [SerializeField] private float stepInterval = 0.35f;
        
        private CharacterMovement movement;
        private Rigidbody2D body;
        private float timer;
            
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            movement = GetComponent<CharacterMovement>();
            body = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
            bool walking = movement.onGround
                           && movement.pressingKey
                           && !movement.InHorizontalGravity
                           && Mathf.Abs(body.linearVelocity.x) > minSpeed;

            if (!walking)
            {
                timer = 0f; 
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                AudioManager.Play(SFX.Step);
                timer = stepInterval;
            }
        }
    }
}
