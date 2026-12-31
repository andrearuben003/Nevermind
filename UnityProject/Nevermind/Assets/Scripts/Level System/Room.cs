using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

namespace Nevermind.LevelSystem
{
    public class Room : MonoBehaviour
    {
        public static event Action<int, string, bool> RoomActivated;

        private enum BodyCollectionMode
        {
            Manual,
            AutomaticOnce,
            AutomaticOnRoomChange
        }

        private enum ComponentCollectionMode
        {
            Manual,
            AddSpawners
        }
        
        [SerializeField]
        private string roomTitle = "Add Room Title";
        [Space]
        [SerializeField]
        private CinemachineCamera roomCamera;
        [SerializeField, Tooltip("How should bodies be added to the controlled list:\n" +
                                 "MANUAL: Insert the bodies manually\n" +
                                 "AUTOMATIC ONCE: Add all the rigidbodies in the room's children once on Awake\n" +
                                 "AUTOMATIC ON ROOM CHANGE: Add all the rigidbodies in the room's children whenever the player enters/exits the room")]
        private BodyCollectionMode bodyCollectionMode = BodyCollectionMode.AutomaticOnce;
        [SerializeField]
        private Rect controlBounds;
        [SerializeField, Tooltip("Rigidbodies that will be set to dynamic/kinematic when the player enters/exits the room.")]
        private List<Rigidbody2D> controlledBodies = new();
        [SerializeField, Tooltip("How should components be added to the controlled list:\n" +
                                 "MANUAL: Insert the components manually\n" +
                                 "ADD SPAWNERS: Add all the spawner components in the room's children automatically once on Awake")]
        private ComponentCollectionMode componentCollectionMode = ComponentCollectionMode.AddSpawners;
        [SerializeField, Tooltip("Components that will be enabled/disabled when player enters/exits the room.")]
        private List<Behaviour> controlledComponents = new();

        [SerializeField] 
        private bool isSecret = false;
        
        private bool _alreadyShownTitle;

        private void Awake()
        {
            if (bodyCollectionMode != BodyCollectionMode.Manual)
                updateBodies();
            
            if (componentCollectionMode == ComponentCollectionMode.AddSpawners)
                controlledComponents.AddRange(transform.GetComponentsInChildren<Spawner>(true));
        }

        /// Enables the room's camera and its controlled components and sets its controlled bodies to dynamic.
        public void EnableRoom()
        {
            roomCamera.enabled = true;
            
            if (bodyCollectionMode == BodyCollectionMode.AutomaticOnRoomChange)
                updateBodies();
            
            foreach (Rigidbody2D body in controlledBodies.Where(body => body != null &&
                                                                        (controlBounds.width * controlBounds.height == 0 ||controlBounds.Contains(body.position))))
                body.bodyType = RigidbodyType2D.Dynamic;
            
            foreach (Behaviour component in controlledComponents)
                component.enabled = true;

            // Do not spam title in multi-screen rooms
            if (_alreadyShownTitle) return;
            RoomActivated?.Invoke((transform.GetSiblingIndex() + 1) / 2, roomTitle, isSecret);
            _alreadyShownTitle = true;
        }

        /// Disables the room's camera and its controlled components and sets its controlled bodies to kinematic.
        public void DisableRoom()
        {
            roomCamera.enabled = false;
            
            if (bodyCollectionMode == BodyCollectionMode.AutomaticOnRoomChange)
                updateBodies();
            
            foreach (Rigidbody2D body in controlledBodies.Where(body => body != null && 
                                                                        (controlBounds.width * controlBounds.height == 0 || controlBounds.Contains(body.position))))
            {
                body.bodyType = RigidbodyType2D.Kinematic;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
            
            foreach (Behaviour component in controlledComponents)
                component.enabled = false;
        }

        private void updateBodies()
        {
            controlledBodies.Clear();
            controlledBodies.AddRange(transform.GetComponentsInChildren<Rigidbody2D>(true));
        }
        
        #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.hotPink;
            Gizmos.DrawWireCube(controlBounds.center, controlBounds.size);
            Gizmos.color = new Color(1f, 0.4117647f, 0.7058824f, 0.1f);
            Gizmos.DrawCube(controlBounds.center, controlBounds.size);
        }
        #endif
    }
}