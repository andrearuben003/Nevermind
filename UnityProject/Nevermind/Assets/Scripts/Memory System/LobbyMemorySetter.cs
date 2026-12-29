using System.Linq;
using Nevermind.SaveSystem;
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
            MemoryManager.Instance.SetMemories(memoryOrder.Take(SaveManager.CompletedLevelCount + 1).ToArray());
        }
    }
}