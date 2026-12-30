using UnityEngine;
using UnityEngine.VFX;

namespace Nevermind.Player
{
    public class PlayerAnimations : MonoBehaviour
    {
        private static readonly int OnGround = Animator.StringToHash("onGround");
        private static readonly int YMovement = Animator.StringToHash("yMovement");
        private static readonly int XMovement = Animator.StringToHash("xMovement");

        private static readonly int Expand = Shader.PropertyToID("Expand Time");
        private static readonly int Linger = Shader.PropertyToID("Linger Time");
        private static readonly int ToTarget = Shader.PropertyToID("To Target Time");
        private static readonly int TargetPosition = Shader.PropertyToID("Target Position");
        
        [SerializeField]
        private Animator spriteAnimator;
        [SerializeField]
        private VisualEffect deathVFX;
        
        private CharacterMovement movement;
        private CharacterJump jump;
        private Collider2D coll;
        private Rigidbody2D rB;
        
        void Start()
        {
            movement = GetComponentInParent<CharacterMovement>();
            jump = GetComponentInParent<CharacterJump>();
            coll = GetComponentInParent<Collider2D>();
            rB = GetComponentInParent<Rigidbody2D>();
        }
        
        private void Update()
        {
            spriteAnimator.SetFloat(XMovement, Mathf.Abs(movement.velocity.x));
            spriteAnimator.SetFloat(YMovement, jump.velocity.y);
            spriteAnimator.SetBool(OnGround, jump.onGround);
        }

        /// Plays the player's death animation.
        /// <param name="respawnPosition">The world position the player will respawn at.</param>
        /// <returns>The total duration of the animation.</returns>
        public float PlayDeathAnimation(Vector3 respawnPosition)
        {
            coll.enabled = false;
            rB.bodyType = RigidbodyType2D.Static;
            movement.enabled = false;
            jump.enabled = false;
            
            deathVFX.SetVector3(TargetPosition, respawnPosition);
            spriteAnimator.gameObject.SetActive(false); // Can be subbed for an animation
            deathVFX.Play();
            
            float duration = deathVFX.GetFloat(Expand) + deathVFX.GetFloat(Linger) + deathVFX.GetFloat(ToTarget);
            return duration;
        }
    }
}
