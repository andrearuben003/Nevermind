using UnityEngine;

namespace Nevermind.Audio
{
    public class AudioManager : MonoBehaviour
    {
        
        static AudioManager audioManager;
        [SerializeField] SoundsSO soundsSO; 
        AudioSource audioSource;
        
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
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        public static void Play(SFX sound)
        {
            if(audioManager == null) return;
            if(audioManager.soundsSO.AudioClips.TryGetValue(sound, out AudioClip sfx))
            {
                audioManager.audioSource.PlayOneShot(sfx, (PlayerPrefs.GetFloat("SfxVolume")/100) * (PlayerPrefs.GetFloat("MasterVolume")/100));
                Debug.Log(PlayerPrefs.GetFloat("SFXVolume") + " - " + PlayerPrefs.GetFloat("SfxVolume"));
            }
            else
            {
                Debug.LogWarning($"No audio clip found for {sound}");
            }
        }
        
    }
}