using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nevermind.Audio
{
    public class AudioManager : MonoBehaviour
    {
        
        static AudioManager audioManager;
        [SerializeField] SoundsSO soundsSO;
        [SerializeField] MusicSO musicSO;
        AudioSource audioSourceSFX;
        AudioSource audioSourceBGM;

        private String currentTrack;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Bootstrap()
        {
            var prefab = Resources.Load<AudioManager>("AudioManager");
            if (prefab != null) Instantiate(prefab).name = "AudioManager";
        }
        
        void Awake()
        {
            if (audioManager != null) { Destroy(gameObject); return; }
            audioManager = this;
            DontDestroyOnLoad(gameObject);
            audioSourceSFX = gameObject.AddComponent<AudioSource>();
            audioSourceBGM = gameObject.AddComponent<AudioSource>();
            
            audioSourceBGM.loop = true;
            audioSourceBGM.playOnAwake = false;
            audioManager.currentTrack = "";

            CheckMusicVolume();
            
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        
        public static void Play(SFX sound)
        {
            if(audioManager == null) return;
            if(audioManager.soundsSO.AudioClips.TryGetValue(sound, out AudioClip sfx))
            {
                Debug.Log($"Playing {sound}");
                audioManager.audioSourceSFX.PlayOneShot(sfx, (PlayerPrefs.GetFloat("SfxVolume")/100) * (PlayerPrefs.GetFloat("MasterVolume")/100));
            }
            else
            {
                Debug.LogWarning($"No audio clip found for {sound}");
            }
        }

        public static void PlayBGM(String music)
        {
            if(audioManager == null) return;

            if (audioManager.musicSO.BGMList.TryGetValue(music, out AudioClip clip))
            {
                if (audioManager.currentTrack == music) return;
                audioManager.currentTrack = music;
                audioManager.audioSourceBGM.clip = clip;
                audioManager.audioSourceBGM.Play();
                return;
            }
            
            Debug.LogWarning($"No audio clip found for {music}");
        }
        
        public static void CheckMusicVolume()
        {
            audioManager.audioSourceBGM.volume = PlayerPrefs.GetFloat("MusicVolume")/100 * PlayerPrefs.GetFloat("MasterVolume")/100;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"Scene loaded: {scene.name}");
            if (audioManager.musicSO.BGMList.TryGetValue(scene.name, out AudioClip clip))
            {
                if (audioManager.currentTrack == scene.name) return;
                PlayBGM(scene.name);
            }
        }
        
    }
}