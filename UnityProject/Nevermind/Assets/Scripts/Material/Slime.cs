using System;
using Nevermind.Player.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nevermind.Material 
{
    public class Slime : MonoBehaviour
    {
        [Tooltip("Indicates of much the player get pushed on exiting the slime collider")]
        [SerializeField] private float pushOnExit = 20f;

        private TagHandle playerTag;
        private TagHandle boxTag;
        private TagHandle bubbleTag;

        private void Awake()
        {
            playerTag = TagHandle.GetExistingTag("Player");
            boxTag = TagHandle.GetExistingTag("Box");
            bubbleTag = TagHandle.GetExistingTag("Thought Bubble");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                PlayerControllersManager.Instance.ChangeControllerType(ControllerType.Omnidirectional);
                other.transform.SetParent(transform);
            }

            if (other.CompareTag(boxTag) || other.CompareTag(bubbleTag))
            {
                other.attachedRigidbody.gravityScale = 0f;
                other.attachedRigidbody.linearVelocity = Vector2.zero;
                other.attachedRigidbody.linearDamping = 5f;
                other.transform.SetParent(transform);
            }

            //Setting parenting is needed for slime+moving platform behaviour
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

                if (other.CompareTag(boxTag) || other.CompareTag(bubbleTag))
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
