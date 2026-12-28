using System;
using Nevermind.Audio;
using UnityEngine;

namespace Nevermind.LevelSystem
{
    public class Killable : MonoBehaviour
    {
        public event Action Killed;

        /// Invoke the Killed event and destroy the gameObject.
        public virtual void Kill()
        {
            transform.parent = null;
            Killed?.Invoke();
            AudioManager.Play(SFX.BoxBreak);
            Destroy(gameObject);
        }
    }
}