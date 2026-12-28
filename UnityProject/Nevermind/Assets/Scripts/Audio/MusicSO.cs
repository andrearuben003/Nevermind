using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nevermind.Audio
{
    [CreateAssetMenu(fileName = "MusicSO", menuName = "Scriptable Objects/MusicSO")]
    public class MusicSO : ScriptableObject
    {
        
        [SerializeField] private List<SerTuple<SceneAsset, AudioClip>> audioClips;
        public readonly Dictionary<String, AudioClip> BGMList = new Dictionary<String, AudioClip>();
        
        private void OnEnable()
        {
            BGMList.Clear();
            foreach (var audioClip in audioClips)
                BGMList.Add(audioClip.Item1.name, audioClip.Item2);
        }
        
        [Serializable]
        private class SerTuple<T1, T2>
        {
            public T1 Item1;
            public T2 Item2;
        }
    }
}
