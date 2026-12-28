using Nevermind.Player.Controller;
using UnityEngine;

namespace Nevermind.Audio
{
    public class PlayerStepSFX : MonoBehaviour
    {
        [Header("Walk")]
        [SerializeField] private float minSpeed = 0.5f;
        [SerializeField] private float stepInterval = 0.35f;
        
        [Header("Slime")]
        [SerializeField] private float slimeMinSpeed = 0.5f;
        [SerializeField] private float slimeInterval = 0.65f;
        
        private CharacterMovement movement;
        private OmnidirectionalController omniController;
        private bool wasInSlime;
        private Rigidbody2D body;
        private float timer;
        private Vector2 lastPosition;
        private float actualSpeed;
            
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            movement = GetComponent<CharacterMovement>();
            body = GetComponent<Rigidbody2D>();
            omniController = GetComponent<OmnidirectionalController>();
            lastPosition = body.position;
        }
        
        void FixedUpdate()
        {
            actualSpeed = (body.position - lastPosition).magnitude / Time.fixedDeltaTime;
            lastPosition = body.position;
        }

        // Update is called once per frame
        void Update()
        {
            bool inSlime = omniController.enabled;
            
            if (inSlime != wasInSlime)
            {
                wasInSlime = inSlime;
                timer = 0f;
            }
            
            bool moving = inSlime ? 
                            omniController.GetInputDir() != Vector2.zero && actualSpeed > slimeMinSpeed :
                            movement.onGround &&
                            movement.pressingKey &&
                            !movement.InHorizontalGravity &&
                            Mathf.Abs(body.linearVelocity.x) > minSpeed;

            timer -= Time.deltaTime;
            if (moving && timer <= 0f)
            {
                AudioManager.Play(inSlime ? SFX.SlimeStep : SFX.Step);
                timer = stepInterval;
            }
        }
    }
}
