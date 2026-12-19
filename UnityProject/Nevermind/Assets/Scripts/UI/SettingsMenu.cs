using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Nevermind.UI
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField]
        private GameObject settingsMenu;
        [SerializeField]
        private Slider masterSlider;
        [SerializeField]
        private TMP_InputField masterIF;
        [SerializeField]
        private Slider musicSlider;
        [SerializeField]
        private TMP_InputField musicIF;
        [SerializeField]
        private Slider sfxSlider;
        [SerializeField]
        private TMP_InputField sfxIF;

        private void Start()
        {
            //TODO bind to actual settings
            /*
            SetMasterVolume();
            SetMusicVolume();
            SetSfxVolume();
            SetInputScheme();
            */
        }

        public void Close()
        {
            gameObject.SetActive(false);
            settingsMenu.SetActive(true);
        }
        
        public void SetMasterVolume(float volume)
        {
            masterSlider.value = volume;
            masterIF.text = volume.ToString();
            //TODO bind to actual settings
        }
        public void SetMasterVolume(string volume)
        {
            int vol = 0;
            try
            {
                vol = int.Parse(volume);
            }
            catch {}
            finally
            {
                vol = Mathf.Clamp(vol, 0, 100);
                SetMasterVolume(vol);
            }
        }

        public void SetMusicVolume(float volume)
        {
            musicSlider.value = volume;
            musicIF.text = volume.ToString();
            //TODO bind to actual settings
        }
        public void SetMusicVolume(string volume)
        {
            int vol = 0;
            try
            {
                vol = int.Parse(volume);
            }
            catch {}
            finally
            {
                vol = Mathf.Clamp(vol, 0, 100);
                SetMusicVolume(vol);
            }
        }

        public void SetSfxVolume(float volume)
        {
            sfxSlider.value = volume;
            sfxIF.text = volume.ToString();
            //TODO bind to actual settings
        }
        public void SetSfxVolume(string volume)
        {
            int vol = 0;
            try
            {
                vol = int.Parse(volume);
            }
            catch {}
            finally
            {
                vol = Mathf.Clamp(vol, 0, 100);
                SetSfxVolume(vol);
            }
        }

        public void SetInputScheme(int scheme)
        {
            //TODO bind to actual settings
        }
    }
}