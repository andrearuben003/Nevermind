using System.Collections.Generic;
using Nevermind.Audio;
using System;
using UnityEngine;

namespace Nevermind.MemorySystem
{
    [SelectionBase]
    public class MemoryScreen : MonoBehaviour
    {
        private TagHandle playerTag;

        private void Awake()
        {
            playerTag = TagHandle.GetExistingTag("Player");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag)) return;

            MemoryManager.Instance.SetMemories(Array.Empty<Memory>());
            AudioManager.Play(SFX.MemoryScreen);
        }
    }
}
