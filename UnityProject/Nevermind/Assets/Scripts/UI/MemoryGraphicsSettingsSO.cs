using System;
using System.Collections.Generic;
using Nevermind.MemorySystem;
using UnityEngine;

namespace Nevermind.UI
{
    [CreateAssetMenu(fileName = "Memory Graphics Settings", menuName = "Scriptable Objects/Memory Graphics Settings")]
    public class MemoryGraphicsSettingsSO : ScriptableObject
    {
        [SerializeField]
        private List<MemoryEntry> memoryIcons = new ();
        
        public readonly Dictionary<Memory, Sprite> MemoryIcons = new Dictionary<Memory, Sprite>();
        public readonly Dictionary<Memory, string> MemoryDescriptions = new Dictionary<Memory, string>();

        private void OnEnable()
        {
            MemoryIcons.Clear();
            MemoryDescriptions.Clear();
            foreach (MemoryEntry entry in memoryIcons)
            {
                MemoryIcons.Add(entry.Memory, entry.Sprite);
                MemoryDescriptions.Add(entry.Memory, entry.Description);
            }
        }

        [Serializable]
        private class MemoryEntry
        {
            public Memory Memory;
            public Sprite Sprite;
            [TextArea]
            public string Description;
        }
    }
}