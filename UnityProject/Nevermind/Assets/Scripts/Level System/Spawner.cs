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

        protected virtual void OnEnable()
        {
            spawn();
        }

        protected virtual void spawn()
        {
            if (!enabled || transform.childCount > 0) return;
            
            GameObject gO = Instantiate(Prefab, transform);
            if (gO.TryGetComponent(out Killable killable))
                killable.Killed += spawn;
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