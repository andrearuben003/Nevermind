using Nevermind.LevelSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Nevermind.MemorySystem
{
    public class ThoughtBubbleSpawner : Spawner
    {
        [SerializeField]
        private Memory memory;
        
        private void OnEnable()
        {
            MemoryManager.Instance.EliminatedMemory += onBubbleLost;
            ThoughtBubble.BubblePopped += onBubbleLost;
        }

        private void OnDisable()
        {
            MemoryManager.Instance.EliminatedMemory -= onBubbleLost;
            ThoughtBubble.BubblePopped -= onBubbleLost;
        }

        private void onBubbleLost(Memory bubbleMemory)
        {
            if (bubbleMemory == memory)
                spawn();
        }
        
        protected override void spawn()
        {
            if (transform.childCount > 0) return;
            
            GameObject bubble = Instantiate(Prefab, transform);
            bubble.transform.parent = transform;
            bubble.GetComponent<ThoughtBubble>().Initialize(memory, true);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            GUIStyle style = new GUIStyle
            {
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    textColor = Color.magenta
                }
            };
            Handles.Label(transform.position + Vector3.down * 0.5f, new GUIContent(memory.ToString()), style);
        }
#endif
    }
}
