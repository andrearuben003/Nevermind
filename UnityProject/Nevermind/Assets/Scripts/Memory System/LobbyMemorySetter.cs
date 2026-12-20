using System.Linq;
using UnityEngine;

namespace Nevermind.MemorySystem
{
    public class LobbyMemorySetter : MonoBehaviour
    {
        private readonly Memory[] memoryOrder =
        {
            Memory.Stone,
            Memory.Rubber,
            Memory.Slime,
            Memory.Light,
            Memory.Gravity
        };

        private void Start()
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKeys.Completed)) return;

            int completedLevels = PlayerPrefs.GetInt(PlayerPrefsKeys.Completed);
            
            Debug.Log(completedLevels);
            MemoryManager.Instance.SetMemories(memoryOrder.Take(completedLevels + 1).ToArray());
        }
    }
}