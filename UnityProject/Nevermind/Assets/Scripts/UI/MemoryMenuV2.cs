using System.Collections.Generic;
using System.Linq;
using Nevermind.Audio;
using Nevermind.MemorySystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Nevermind.UI
{
    [SelectionBase]
    public class MemoryMenuV2 : MemoryListener
    {
        [SerializeField]
        private MemoryGraphicsSettingsSO settings;
        [SerializeField, Tooltip("The image components that will display the player's memories. MUST BE IN ORDER, with the central Icon at index 0.")]
        private Image[] memoryIcons;
        [SerializeField, Range(1, 4)]
        private int shownReserveSlots = 3;
        
        private List<Memory> rememberedMemories = new();
        
        protected override void onRemembered(Memory key)
        {
            rememberedMemories.Add(key);
            updateIcons();
        }

        protected override void onForgot(Memory key)
        {
            rememberedMemories.Remove(key);
            updateIcons();
        }

        private void Awake()
        {
            if (PlayerPrefs.HasKey(PlayerPrefsKeys.Completed))
                shownReserveSlots = Mathf.Max(PlayerPrefs.GetInt(PlayerPrefsKeys.Completed), shownReserveSlots);
            
            for (int i = shownReserveSlots + 1; i < memoryIcons.Length; i++)
                memoryIcons[i].transform.parent.gameObject.SetActive(false);
        }

        private void updateIcons()
        {
            for (int i = 0; i < 1 + shownReserveSlots; i++)
            {
                if (i < rememberedMemories.Count)
                {
                    memoryIcons[i].enabled = true;
                    memoryIcons[i].sprite = settings.MemoryIcons[rememberedMemories[i]];
                }
                else
                    memoryIcons[i].enabled = false;
            }
        }

        public void SelectNext(InputAction.CallbackContext context)
        {
            if (!context.started || rememberedMemories.Count == 0) return;
            
            //move the first memory to the back
            Memory mem = rememberedMemories.First();
            rememberedMemories.Remove(mem);
            rememberedMemories.Add(mem);
            updateIcons();
        }

        public void SelectPrevious(InputAction.CallbackContext context)
        {
            if (!context.started || rememberedMemories.Count == 0) return;
            
            //move the last memory to the front
            Memory mem = rememberedMemories.Last();
            rememberedMemories.Remove(mem);
            rememberedMemories.Insert(0, mem);
            updateIcons();
        }

        public void ForgetSelected(InputAction.CallbackContext context)
        {
            if (!context.started || rememberedMemories.Count == 0) return;
            
            AudioManager.Play(SFX.MemoryDrop);
            
            MemoryManager.Instance.Forget(rememberedMemories.First());
        }
    }
}