using Nevermind.Audio;
using UnityEngine;
using UnityEngine.Events;

namespace Nevermind.LevelSystem
{
    public class Killable : MonoBehaviour
    {
        public UnityEvent Killed;

        [SerializeField, Min(0)]
        private float destroyDelay;
        
        /// Invoke the Killed event and destroy the gameObject.
        public virtual void Kill()
        {
            Killed?.Invoke();
            AudioManager.Play(SFX.BoxBreak);
            Destroy(gameObject, destroyDelay);
        }
    }
}