using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nevermind.Audio
{
    [CreateAssetMenu(fileName = "SoundsSO", menuName = "Scriptable Objects/SoundsSO")]
    public class SoundsSO : ScriptableObject
    {
        [SerializeField] private List<SerTuple<SFX, AudioClip>> audioClips;
        
        public readonly Dictionary<SFX, AudioClip> AudioClips = new Dictionary<SFX, AudioClip>();
        
        private void OnEnable()
        {
            AudioClips.Clear();
            foreach (var audioClip in audioClips)
                AudioClips.Add(audioClip.Item1, audioClip.Item2);
        }
        
        [Serializable]
        private class SerTuple<T1, T2>
        {
            public T1 Item1;
            public T2 Item2;
        }
    }
}
