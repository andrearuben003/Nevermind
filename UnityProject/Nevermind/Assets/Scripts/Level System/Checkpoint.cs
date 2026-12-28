using UnityEngine;

namespace Nevermind.LevelSystem
{
    [SelectionBase, RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        private TagHandle playerTag;
        
        [SerializeField]
        private Vector2 respawnOffset = Vector2.up;
        
        private void Awake()
        {
            playerTag = TagHandle.GetExistingTag("Player");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag)) return;
            
            Debug.Log("Checkpoint reached");
            
            RespawnManager.Instance.RecordPlayer();
            gameObject.SetActive(false);
        }
        
        public Vector3 GetRespawnPosition() => transform.position + new Vector3(respawnOffset.x, respawnOffset.y);
        
        #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cornflowerBlue;
            Gizmos.DrawSphere(GetRespawnPosition(), 0.1f);
        }
        #endif
    }
}
