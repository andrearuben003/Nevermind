using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nevermind.LevelSystem
{
    [SelectionBase, RequireComponent(typeof(Collider2D))]
    public class LevelGoal : MonoBehaviour
    {
        private const string MenuSceneName = "Main Menu";
        
        private TagHandle playerTag;

        private void Awake()
        {
            playerTag = TagHandle.GetExistingTag("Player");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag)) return;
            
            RespawnManager.Instance.DestroySelf();
            
            SceneManager.LoadScene(MenuSceneName);
        }
    }
}