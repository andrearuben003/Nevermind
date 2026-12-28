using Nevermind.Player.Controller;
using UnityEngine;

namespace Nevermind.Material 
{
    public class Slime : MonoBehaviour
    {
        [Tooltip("Indicates of much the player get pushed on exiting the slime collider")]
        [SerializeField] private float pushOnExit = 20f;
        
        private TagHandle playerTag;

        private void Awake()
        {
            playerTag = TagHandle.GetExistingTag("Player");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                PlayerControllersManager.Instance.ChangeControllerType(ControllerType.Omnidirectional);
                other.transform.SetParent(transform);
            }
            else if (other.attachedRigidbody && other.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
            {
                other.attachedRigidbody.gravityScale = 0f;
                other.attachedRigidbody.linearVelocity = Vector2.zero;
                other.attachedRigidbody.linearDamping = 5f;
                other.transform.SetParent(transform);
            }

            //Setting parenting is needed for slime+moving platform behavior
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.activeInHierarchy) //This code is needed to fix a Unity bug
            {
                if (other.CompareTag(playerTag))
                {
                    if (other.gameObject.activeInHierarchy) 
                    {
                        PlayerControllersManager.Instance.ChangeControllerType(ControllerType.Default); 
                        Vector2 exitDir = PlayerControllersManager.Instance.OmnidirectionalController.GetInputDir();
                        other.attachedRigidbody.AddForce(exitDir * pushOnExit, ForceMode2D.Impulse);

                        other.transform.SetParent(null);
                    }
                }
                else if (other.attachedRigidbody && other.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
                {
                    if (other.gameObject.activeInHierarchy) 
                    {
                        other.attachedRigidbody.gravityScale = 1f;
                        other.attachedRigidbody.linearDamping = 0f;

                        other.transform.SetParent(null);
                    }
                }
            }
        }
    }
}
