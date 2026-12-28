using System;
using System.Collections.Generic;
using Nevermind.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Nevermind.UI
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField]
        private GameObject menuPanel;
        [SerializeField]
        private GameObject pauseMenuPanel;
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
        [SerializeField]
        private TMP_Dropdown controlSchemeDropdown;

        private PlayerInput playerInput;

        private void Awake()
        {
            playerInput = FindFirstObjectByType<PlayerInput>();
            
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.MasterVol))
                SetMasterVolume(PlayerPrefs.GetFloat(PlayerPrefsKeys.MasterVol));
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.MusicVol))
                SetMusicVolume(PlayerPrefs.GetFloat(PlayerPrefsKeys.MusicVol));
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.SfxVol))
                SetSfxVolume(PlayerPrefs.GetFloat(PlayerPrefsKeys.SfxVol));
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.ControlScheme))
                SetInputScheme(PlayerPrefs.GetInt(PlayerPrefsKeys.ControlScheme));
            
            UpdateControlOptions();
        }

        public void Close()
        {
            menuPanel.SetActive(false);
            pauseMenuPanel.SetActive(true);
        }
        
        public void SetMasterVolume(float volume)
        {
            masterSlider.value = volume;
            masterIF.text = volume.ToString();
            PlayerPrefs.SetFloat(PlayerPrefsKeys.MasterVol, volume);
            AudioManager.CheckMusicVolume();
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
            PlayerPrefs.SetFloat(PlayerPrefsKeys.MusicVol, volume);
            AudioManager.CheckMusicVolume();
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
            PlayerPrefs.SetFloat(PlayerPrefsKeys.SfxVol, volume);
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

        public void SetInputScheme(int schemeInd)
        {
            if (playerInput)
            {
                InputControlScheme scheme = playerInput.actions.controlSchemes[schemeInd];
                playerInput.SwitchCurrentControlScheme(scheme.name, schemeInd < 2 ? Keyboard.current : Gamepad.current);
                Debug.Log("Switched to scheme: " + scheme.name);
            }

            PlayerPrefs.SetInt(PlayerPrefsKeys.ControlScheme, schemeInd);
            
            controlSchemeDropdown.value = schemeInd;
        }

        public void UpdateControlOptions()
        {
            // Assume that if the player connected a gamepad they want to use it
            if (Gamepad.current != null)
                SetInputScheme(2);
        }
    }
}