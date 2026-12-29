#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;

namespace Nevermind.LevelSystem
{
    [SelectionBase]
    public class Spawner : MonoBehaviour
    {
        [SerializeField]
        protected GameObject Prefab;

        protected GameObject SpawnedObject;
        
        protected virtual void OnEnable()
        {
            trySpawn();
        }

        protected void trySpawn()
        {
            if (!enabled || SpawnedObject) return;
            spawn();
        }
        
        protected virtual void spawn()
        {
            SpawnedObject = Instantiate(Prefab, transform);
            if (SpawnedObject.TryGetComponent(out Killable killable))
                killable.Killed.AddListener(spawn);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            GUIStyle style = new GUIStyle
            {
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    textColor = Color.royalBlue,
                }
            };
            Handles.Label(transform.position + Vector3.down * 0.5f, new GUIContent(Prefab ? Prefab.name : "EMPTY"), style);
        }
#endif
    }

}