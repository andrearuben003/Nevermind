using System.Collections;
using Nevermind.Audio;
using UnityEngine;

namespace Nevermind.Interactables
{
    [SelectionBase]
    public class Gate : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private float animationTime = 0.2f;
        [SerializeField]
        private Transform gatePivot;
        [SerializeField]
        private Collider2D gateCollider;
        [SerializeField] 
        private bool startOpen = false;

        private bool starting = true;

        private float initialLocalScaleY;

        private void Start()
        {
            initialLocalScaleY = gatePivot.localScale.y;

            if (startOpen)
                OpenGate();
            else
                CloseGate();
        }

        public void OpenGate()
        {
            gateCollider.enabled = false;
            
            StopAllCoroutines();
            StartCoroutine(animateGate(0));
            AudioManager.Play(SFX.GateOpened);
        }

        public void CloseGate()
        {
            gateCollider.enabled = true;
            
            StopAllCoroutines();

            if(gameObject.activeInHierarchy)
            {
                // Trying to solve a bug
                StartCoroutine(animateGate(initialLocalScaleY));
                if (starting)
                {
                    starting = false;
                    return;
                } 
                AudioManager.Play(SFX.GateClosed);
            } 
        }

        private IEnumerator animateGate(float finalScale)
        {
            Vector3 target = new(1, finalScale, 1);
            
            while (Mathf.Abs(gatePivot.localScale.y - finalScale) > 0.01f)
            {
                gatePivot.localScale = Vector3.Slerp(gatePivot.localScale, target, Time.deltaTime / animationTime);
                yield return null;
            }
            
            gatePivot.localScale = target;
        }
    }
}
