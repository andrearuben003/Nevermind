using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Nevermind.LevelSystem
{
    public class RoomManager : MonoBehaviour
    {
        public static RoomManager Instance;
        
        [SerializeField]
        private CinemachineBrain cinemachineBrain;
        [SerializeField]
        private List<Room> rooms;

        public int CurrentRoomIndex { get; private set; }
        private CinemachineBlendDefinition cutBlend = new(CinemachineBlendDefinition.Styles.Cut, 0);
        private CinemachineBlendDefinition regularBlend;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            regularBlend = cinemachineBrain.DefaultBlend;
            for (int i = 0; i < rooms.Count; i++)
            {
                if (i == CurrentRoomIndex)
                {
                    rooms[i].EnableRoom();
                    continue;
                }
                rooms[i].DisableRoom();
            }
        }
        
        public int GetRoomIndex(Room room) => rooms.IndexOf(room);
        
        public void SwitchRoom(int index)
        {
            if (CurrentRoomIndex == index) return;
            
            Debug.Log($"Switching cameras {CurrentRoomIndex} --> {index}");

            rooms[CurrentRoomIndex].DisableRoom();
            rooms[index].EnableRoom();
            
            CurrentRoomIndex = index;
        }

        public void CutToRoom(int index)
        {
            StartCoroutine(resetBlend(index));
        }

        private IEnumerator resetBlend(int index)
        {
            cinemachineBrain.DefaultBlend = cutBlend;
            SwitchRoom(index);
            
            yield return null;
            yield return null;
            
            cinemachineBrain.DefaultBlend = regularBlend;
        }
    }
}